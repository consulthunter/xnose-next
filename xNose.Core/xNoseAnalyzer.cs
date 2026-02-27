using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using F23.StringSimilarity;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using xNose.Core.Reporters;
using xNose.Core.Smells;
using xNose.Core.Visitors;
using xNose.Core.ResultAnalysis;

namespace xNose.Core
{
    public class xNoseAnalyzer
    {
        private readonly JsonFileReporter _reporter;
        private readonly string _solutionPath;

        public xNoseAnalyzer(string solutionPath)
        {
            _solutionPath = solutionPath;
            _reporter = new JsonFileReporter(_solutionPath);
        }

        /// <summary>
        /// Analyze a solution for test smells.
        /// </summary>
        public async Task AnalyzeAsync()
        {
            if (string.IsNullOrEmpty(_solutionPath))
                throw new ArgumentException("Solution path cannot be null or empty", nameof(_solutionPath));

            // Use provided MSBuild instance or pick the first system instance
            MSBuildLocator.RegisterDefaults();
            
            using var workspace = MSBuildWorkspace.Create();
            // workspace.WorkspaceFailed += (o, e) => _reporter.LogWarning(e.Diagnostic.Message);

            var solution = await workspace.OpenSolutionAsync(_solutionPath);

            var testProjects = solution.Projects
                .Where(p => p.Name.Contains("Test", StringComparison.InvariantCultureIgnoreCase))
                .ToList();

            var counter = new HashSet<string>();
            int testClassCount = 0, testMethodCount = 0;

            foreach (var project in testProjects)
            {
                if (!counter.Add(project.FilePath!))
                    continue;

                var compilation = await project.GetCompilationAsync() 
                                  ?? throw new InvalidOperationException($"Failed to compile project {project.Name}");

                var classVisitor = new ClassVirtualizationVisitor();

                foreach (var syntaxTree in compilation.SyntaxTrees)
                {
                    classVisitor.Visit(syntaxTree.GetRoot());
                }

                var testSmells = GetDefaultTestSmells();
                var otherMethodTestSmell = AnalyzeOtherMethods(classVisitor.ClassWithOtherMethods, testSmells);

                foreach (var smell in testSmells)
                {
                    smell.otherMethodTestSmell = otherMethodTestSmell;
                }

                foreach (var (classDeclaration, methodDeclarations) in classVisitor.ClassWithMethods)
                {
                    var classReporter = AnalyzeClass(classDeclaration, methodDeclarations, testSmells, ref testClassCount, ref testMethodCount);
                    _reporter.AddClassReporter(classReporter);
                }
            }

            // _reporter.LogInfo($"Total Test projects: {counter.Count}, testClassCount: {testClassCount}, testMethodCount: {testMethodCount}");
            await _reporter.SaveReportAsync();
        }

        #region Helpers

        private static Dictionary<string, Dictionary<string, bool>> AnalyzeOtherMethods(
            Dictionary<ClassDeclarationSyntax, List<MethodDeclarationSyntax>> classWithOtherMethods,
            List<ASmell> testSmells)
        {
            var result = new Dictionary<string, Dictionary<string, bool>>();
            foreach (var (classDecl, methods) in classWithOtherMethods)
            {
                foreach (var method in methods)
                {
                    if (method.Body == null) continue;

                    if (!result.ContainsKey(method.Identifier.Text))
                        result[method.Identifier.Text] = new Dictionary<string, bool>();

                    foreach (var smell in testSmells)
                    {
                        smell.Node = method;
                        result[method.Identifier.Text][smell.Name()] = smell.HasSmell();
                    }
                }
            }
            return result;
        }

        private static ClassReporter AnalyzeClass(
            Microsoft.CodeAnalysis.CSharp.Syntax.ClassDeclarationSyntax classDeclaration,
            IEnumerable<Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax> methods,
            List<ASmell> testSmells,
            ref int testClassCount,
            ref int testMethodCount)
        {
            List<string> methodBodies = new();
            var classReporter = new ClassReporter { Name = classDeclaration.Identifier.ValueText };
            testClassCount++;
            testMethodCount += methods.Count();

            foreach (var method in methods)
            {
                var methodReporter = new MethodReporter
                {
                    Name = method.Identifier.Text,
                    Body = method.Body?.NormalizeWhitespace().ToFullString() ?? $"Could not load body for {method.Identifier.Text}"
                };

                methodBodies.Add(methodReporter.Body);

                foreach (var smell in testSmells)
                {
                    smell.Node = method;
                    var message = new MethodReporterMessage
                    {
                        Name = smell.Name(),
                        Status = smell.HasSmell() ? "Found" : "Not Found"
                    };
                    methodReporter.AddMessage(message);
                }

                classReporter.AddMethodReport(methodReporter);
            }

            if (HasLackOfCohesion(methodBodies))
            {
                classReporter.Message = "This class has Lack of Cohesion of Test Cases";
            }

            return classReporter;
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