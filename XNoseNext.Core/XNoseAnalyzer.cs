using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis.MSBuild;
using System;
using System.Collections.Generic;
using System.IO;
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
        public Task<TestSmellAnalysisResult> AnalyzeAsync(string solutionOrProjectPath, CancellationToken cancellationToken = default)
            => AnalyzeInternalAsync(solutionOrProjectPath, cancellationToken);

        public Task<TestSmellAnalysisResult> AnalyzeAsync(
            Solution solution,
            string targetPath,
            CancellationToken cancellationToken = default)
            => AnalyzeSolutionAsync(solution, targetPath, AnalysisTargetKind.Solution, cancellationToken);

        public Task<TestSmellAnalysisResult> AnalyzeAsync(
            Project project,
            string targetPath,
            CancellationToken cancellationToken = default)
            => AnalyzeProjectsAsync(
                new[] { project },
                targetPath,
                AnalysisTargetKind.Project,
                cancellationToken);

        // Back-compat convenience for existing code calling AnalyzeAsync() with ctor path.
        public Task<TestSmellAnalysisResult> AnalyzeAsync(CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_solutionPath))
                throw new ArgumentException("Solution path cannot be null or empty", nameof(_solutionPath));

            return AnalyzeInternalAsync(_solutionPath, cancellationToken);
        }

        private static async Task<TestSmellAnalysisResult> AnalyzeInternalAsync(string solutionOrProjectPath, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(solutionOrProjectPath))
                throw new ArgumentException("Solution or project path cannot be null or empty", nameof(solutionOrProjectPath));

            // Note: RegisterDefaults should be called once per process.
            if (!MSBuildLocator.IsRegistered)
                MSBuildLocator.RegisterDefaults();

            var targetKind = GetTargetKind(solutionOrProjectPath);

            using var workspace = MSBuildWorkspace.Create();
            if (targetKind == AnalysisTargetKind.Solution)
            {
                var solution = await workspace.OpenSolutionAsync(solutionOrProjectPath, cancellationToken: cancellationToken);
                return await AnalyzeSolutionAsync(solution, solutionOrProjectPath, targetKind, cancellationToken);
            }

            var project = await workspace.OpenProjectAsync(solutionOrProjectPath, cancellationToken: cancellationToken);
            return await AnalyzeProjectsAsync(
                new[] { project },
                solutionOrProjectPath,
                targetKind,
                cancellationToken);
        }

        private static Task<TestSmellAnalysisResult> AnalyzeSolutionAsync(
            Solution solution,
            string targetPath,
            AnalysisTargetKind targetKind,
            CancellationToken cancellationToken)
        {
            var testProjects = solution.Projects
                .Where(p => p.Name.Contains("Test", StringComparison.InvariantCultureIgnoreCase))
                .ToList();

            return AnalyzeProjectsAsync(testProjects, targetPath, targetKind, cancellationToken);
        }

        private static async Task<TestSmellAnalysisResult> AnalyzeProjectsAsync(
            IEnumerable<Project> projects,
            string targetPath,
            AnalysisTargetKind targetKind,
            CancellationToken cancellationToken)
        {
            var testProjects = projects
                .Where(p => p.Name.Contains("Test", StringComparison.InvariantCultureIgnoreCase))
                .ToList();

            var findings = new List<TestSmellFinding>();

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

                foreach (var syntaxTree in compilation.SyntaxTrees)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var root = syntaxTree.GetRoot(cancellationToken);
                    var classMethods = CollectClassMethods(root);

                    if (classMethods.Count == 0)
                    {
                        continue;
                    }

                    var testSmells = GetDefaultTestSmells();
                    var otherMethodTestSmell = AnalyzeOtherMethods(
                        classMethods.ToDictionary(
                            pair => pair.Key,
                            pair => pair.Value.OtherMethods),
                        testSmells);

                    foreach (var smell in testSmells)
                        smell.otherMethodTestSmell = otherMethodTestSmell;

                    foreach (var (classDeclaration, methods) in classMethods)
                    {
                        AnalyzeClassIntoFindings(
                            projectName: project.Name,
                            projectPath: project.FilePath,
                            classDeclaration: classDeclaration,
                            methods: methods.TestMethods,
                            testSmells: testSmells,
                            findings: findings,
                            cancellationToken: cancellationToken);
                    }
                }
            }

            return new TestSmellAnalysisResult(
                TargetPath: targetPath,
                TargetKind: targetKind,
                AnalyzedAtUtc: DateTimeOffset.UtcNow,
                Findings: findings
            );
        }

        #region Helpers

        private sealed record ClassMethodGroups(
            List<MethodDeclarationSyntax> TestMethods,
            List<MethodDeclarationSyntax> OtherMethods);

        private static Dictionary<ClassDeclarationSyntax, ClassMethodGroups> CollectClassMethods(SyntaxNode root)
        {
            var result = new Dictionary<ClassDeclarationSyntax, ClassMethodGroups>();

            foreach (var classDeclaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                var methods = classDeclaration.Members.OfType<MethodDeclarationSyntax>().ToList();
                var testMethods = methods.Where(IsTestMethod).ToList();
                if (testMethods.Count == 0)
                {
                    continue;
                }

                result[classDeclaration] = new ClassMethodGroups(
                    testMethods,
                    methods.Except(testMethods).ToList());
            }

            return result;
        }

        private static bool IsTestMethod(MethodDeclarationSyntax method)
        {
            return method.AttributeLists
                .SelectMany(attributeList => attributeList.Attributes)
                .Select(attribute => attribute.Name.ToString())
                .Any(name => name.Equals("Fact", StringComparison.InvariantCultureIgnoreCase));
        }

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
            string? projectPath,
            ClassDeclarationSyntax classDeclaration,
            IEnumerable<MethodDeclarationSyntax> methods,
            List<ASmell> testSmells,
            List<TestSmellFinding> findings,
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
                    var fileLocation = new SourceLocation(
                        FilePath: filePath,
                        Line: start is null ? null : start.Value.Line + 1,
                        Column: start is null ? null : start.Value.Character + 1);
                    var methodLocation = new TestMethodLocation(
                        ContainingTypeName: classDeclaration.Identifier.ValueText,
                        MethodName: method.Identifier.ValueText,
                        Location: fileLocation);
                    var smellId = GetStableSmellId(smell);
                    var smellName = GetDisplaySmellName(smell);

                    findings.Add(new TestSmellFinding(
                        SmellId: smellId,
                        SmellName: smellName,
                        ProjectName: projectName,
                        ProjectPath: projectPath,
                        FileLocation: fileLocation,
                        TestMethod: methodLocation,
                        Message: $"Found: {smellName}"
                    ));
                }
            }

            if (HasLackOfCohesion(methodBodies))
            {
                var tree = classDeclaration.SyntaxTree;
                var lineSpan = tree?.GetLineSpan(classDeclaration.Span);
                var start = lineSpan?.StartLinePosition;
                var fileLocation = new SourceLocation(
                    FilePath: tree?.FilePath ?? "<unknown>",
                    Line: start is null ? null : start.Value.Line + 1,
                    Column: start is null ? null : start.Value.Character + 1);

                findings.Add(new TestSmellFinding(
                    SmellId: "lack-of-cohesion",
                    SmellName: "Lack of Cohesion of Test Cases",
                    ProjectName: projectName,
                    ProjectPath: projectPath,
                    FileLocation: fileLocation,
                    TestMethod: null,
                    Message: "This class has Lack of Cohesion of Test Cases"
                ));
            }
        }

        private static AnalysisTargetKind GetTargetKind(string solutionOrProjectPath)
        {
            var extension = Path.GetExtension(solutionOrProjectPath);
            if (extension.Equals(".sln", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".slnx", StringComparison.OrdinalIgnoreCase))
                return AnalysisTargetKind.Solution;

            if (extension.Equals(".csproj", StringComparison.OrdinalIgnoreCase))
                return AnalysisTargetKind.Project;

            throw new ArgumentException("Path must point to a .sln, .slnx, or .csproj file.", nameof(solutionOrProjectPath));
        }

        private static string GetStableSmellId(ASmell smell) => smell switch
        {
            AssertionRouletteTestSmell => "assertion-roulette",
            BoolInAssertEqualSmell => "bool-in-assert-equal",
            ConditionalTestSmell => "conditional-test",
            ConstructorInitializationTestSmell => "constructor-initialization",
            CyclomaticComplexityTestSmell => "cyclomatic-complexity",
            DuplicateAssertionTestSmell => "duplicate-assertion",
            EagerTestSmell => "eager-test",
            EmptyTestSmell => "empty-test",
            EqualInAssertSmell => "equal-in-assert",
            ExpectedExceptionTestSmell => "expected-exception",
            IgnoreTestSmell => "ignored-test",
            MagicNumberTestSmell => "magic-number",
            ObscureInLineSetUpSmell => "obscure-inline-setup",
            RedundantAssertionTestSmell => "redundant-assertion",
            RedundantPrintTestSmell => "redundant-print",
            SensitiveEqualitySmell => "sensitive-equality",
            SleepyTestSmell => "sleepy-test",
            UnknownTestSmell => "unknown-test",
            _ => smell.GetType().Name
        };

        private static string GetDisplaySmellName(ASmell smell) => smell switch
        {
            AssertionRouletteTestSmell => "Assertion Roulette Test Smell",
            BoolInAssertEqualSmell => "Bool In Assert Equal Test Smell",
            ConditionalTestSmell => "Conditional Test Smell",
            ConstructorInitializationTestSmell => "Constructor Initialization Test Smell",
            CyclomaticComplexityTestSmell => "Cyclomatic Complexity Test Smell",
            DuplicateAssertionTestSmell => "Duplicate Assertion Test Smell",
            EagerTestSmell => "Eager Test Smell",
            EmptyTestSmell => "Empty Test Smell",
            EqualInAssertSmell => "Equal In Assert Test Smell",
            ExpectedExceptionTestSmell => "Expected Exception Test Smell",
            IgnoreTestSmell => "Ignored Test Smell",
            MagicNumberTestSmell => "Magic Number Test Smell",
            ObscureInLineSetUpSmell => "Obscure Inline Setup Test Smell",
            RedundantAssertionTestSmell => "Redundant Assertion Test Smell",
            RedundantPrintTestSmell => "Redundant Print Test Smell",
            SensitiveEqualitySmell => "Sensitive Equality Test Smell",
            SleepyTestSmell => "Sleepy Test Smell",
            UnknownTestSmell => "Unknown Test Smell",
            _ => smell.Name()
        };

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
