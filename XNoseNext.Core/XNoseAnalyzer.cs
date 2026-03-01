using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis.MSBuild;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using F23.StringSimilarity;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using XNoseNext.Core.Findings;
using XNoseNext.Core.Smells;
using XNoseNext.Core.Visitors;

namespace XNoseNext.Core
{
    public class XNoseNextAnalyzer : ISolutionSmellAnalyzer
    {
        private readonly string? _solutionPath;

        // Optional: keep this constructor for existing callers.
        public XNoseNextAnalyzer(string solutionPath)
        {
            _solutionPath = solutionPath;
        }

        // New: allow parameterless construction if desired.
        public XNoseNextAnalyzer()
        {
        }

        /// <summary>
        /// Analyze a solution and return smell findings (no reporting/persistence here).
        /// </summary>
        public Task<SolutionSmellFindings> AnalyzeAsync(string solutionPath, CancellationToken cancellationToken = default)
            => AnalyzeInternalAsync(solutionPath, cancellationToken);

        // Back-compat convenience for existing code calling AnalyzeAsync() with ctor path.
        public Task<SolutionSmellFindings> AnalyzeAsync(CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_solutionPath))
                throw new ArgumentException("Solution path cannot be null or empty", nameof(_solutionPath));

            return AnalyzeInternalAsync(_solutionPath, cancellationToken);
        }

        private static async Task<SolutionSmellFindings> AnalyzeInternalAsync(string solutionPath, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(solutionPath))
                throw new ArgumentException("Solution path cannot be null or empty", nameof(solutionPath));

            // Note: RegisterDefaults should be called once per process.
            if (!MSBuildLocator.IsRegistered)
                MSBuildLocator.RegisterDefaults();

            using var workspace = MSBuildWorkspace.Create();
            var solution = await workspace.OpenSolutionAsync(solutionPath);

            var testProjects = solution.Projects
                .Where(p => p.Name.Contains("Test", StringComparison.InvariantCultureIgnoreCase))
                .ToList();

            var findings = new List<SmellFinding>();

            var counter = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var project in testProjects)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (string.IsNullOrWhiteSpace(project.FilePath))
                    continue;

                if (!counter.Add(project.FilePath))
                    continue;

                var compilation = await project.GetCompilationAsync(cancellationToken)
                                  ?? throw new InvalidOperationException($"Failed to compile project {project.Name}");

                var classVisitor = new ClassVirtualizationVisitor();
                foreach (var syntaxTree in compilation.SyntaxTrees)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    classVisitor.Visit(syntaxTree.GetRoot(cancellationToken));
                }

                var testSmells = GetDefaultTestSmells();
                var otherMethodTestSmell = AnalyzeOtherMethods(classVisitor.ClassWithOtherMethods, testSmells);

                foreach (var smell in testSmells)
                    smell.otherMethodTestSmell = otherMethodTestSmell;

                foreach (var (classDeclaration, methodDeclarations) in classVisitor.ClassWithMethods)
                {
                    AnalyzeClassIntoFindings(
                        projectName: project.Name,
                        classDeclaration: classDeclaration,
                        methods: methodDeclarations,
                        testSmells: testSmells,
                        findings: findings,
                        cancellationToken: cancellationToken);
                }
            }

            return new SolutionSmellFindings(
                SolutionPath: solutionPath,
                AnalyzedAtUtc: DateTimeOffset.UtcNow,
                Findings: findings
            );
        }

        #region Helpers

        private static Dictionary<string, Dictionary<string, bool>> AnalyzeOtherMethods(
            Dictionary<ClassDeclarationSyntax, List<MethodDeclarationSyntax>> classWithOtherMethods,
            List<ASmell> testSmells)
        {
            var result = new Dictionary<string, Dictionary<string, bool>>(StringComparer.OrdinalIgnoreCase);
            foreach (var (classDecl, methods) in classWithOtherMethods)
            {
                foreach (var method in methods)
                {
                    if (method.Body == null) continue;

                    if (!result.ContainsKey(method.Identifier.Text))
                        result[method.Identifier.Text] = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

                    foreach (var smell in testSmells)
                    {
                        smell.Node = method;
                        result[method.Identifier.Text][smell.Name()] = smell.HasSmell();
                    }
                }
            }
            return result;
        }

        private static void AnalyzeClassIntoFindings(
            string projectName,
            ClassDeclarationSyntax classDeclaration,
            IEnumerable<MethodDeclarationSyntax> methods,
            List<ASmell> testSmells,
            List<SmellFinding> findings,
            CancellationToken cancellationToken)
        {
            var methodBodies = new List<string>();

            foreach (var method in methods)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var bodyText = method.Body?.NormalizeWhitespace().ToFullString()
                               ?? $"Could not load body for {method.Identifier.Text}";

                methodBodies.Add(bodyText);

                foreach (var smell in testSmells)
                {
                    smell.Node = method;

                    if (!smell.HasSmell())
                        continue;
                    
                    var tree = method.SyntaxTree;
                    var filePath = tree?.FilePath ?? "<unknown>";
                    var lineSpan = tree?.GetLineSpan(method.Span);
                    var start = lineSpan?.StartLinePosition;

                    findings.Add(new SmellFinding(
                        SmellId: smell.Name(),           // recommendation: later change to a stable ID, not display name
                        SmellName: smell.Name(),
                        ProjectName: projectName,
                        DocumentPath: filePath,
                        ContainingTypeName: classDeclaration.Identifier.ValueText,
                        MethodName: method.Identifier.Text,
                        Line: start is null ? null : start.Value.Line + 1,
                        Column: start is null ? null : start.Value.Character + 1,
                        Message: $"Found: {smell.Name()}"
                    ));
                }
            }

            if (HasLackOfCohesion(methodBodies))
            {
                findings.Add(new SmellFinding(
                    SmellId: "LackOfCohesionOfTestCases",
                    SmellName: "Lack of Cohesion of Test Cases",
                    ProjectName: projectName,
                    DocumentPath: classDeclaration.SyntaxTree?.FilePath ?? "<unknown>",
                    ContainingTypeName: classDeclaration.Identifier.ValueText,
                    MethodName: null,
                    Line: null,
                    Column: null,
                    Message: "This class has Lack of Cohesion of Test Cases"
                ));
            }
        }

        private static List<ASmell> GetDefaultTestSmells() => new()
        {
            new EmptyTestSmell(),
            new ConditionalTestSmell(),
            new CyclomaticComplexityTestSmell(),
            new ExpectedExceptionTestSmell(),
            new AssertionRouletteTestSmell(),
            new UnknownTestSmell(),
            new RedundantPrintTestSmell(),
            new SleepyTestSmell(),
            new IgnoreTestSmell(),
            new RedundantAssertionTestSmell(),
            new DuplicateAssertionTestSmell(),
            new MagicNumberTestSmell(),
            new EagerTestSmell(),
            new BoolInAssertEqualSmell(),
            new EqualInAssertSmell(),
            new SensitiveEqualitySmell(),
            new ConstructorInitializationTestSmell(),
            new ObscureInLineSetUpSmell()
        };

        private static bool HasLackOfCohesion(List<string> methodBodies)
        {
            if (methodBodies.Count < 2) return false;
            var cosine = new Cosine();
            double sum = 0;
            int pairs = 0;

            for (int i = 0; i < methodBodies.Count; i++)
            {
                for (int j = i + 1; j < methodBodies.Count; j++)
                {
                    sum += cosine.Similarity(methodBodies[i], methodBodies[j]);
                    pairs++;
                }
            }

            var score = sum / pairs;
            return (1.0 - score) >= 0.6;
        }

        #endregion
    }
}