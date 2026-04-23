using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using XNoseNext.Core;
using Xunit;

namespace XNoseNext.Core.Test;

public class XNoseNextAnalyzerFrameworkTests
{
    [Fact]
    public async Task AnalyzeAsyncAnalyzesNonTestNamedProjectWithSupportedTestAttribute()
    {
        using var workspace = new AdhocWorkspace();
        var projectId = ProjectId.CreateNewId();
        var solution = workspace.CurrentSolution
            .AddProject(ProjectInfo.Create(
                projectId,
                VersionStamp.Create(),
                name: "Specs",
                assemblyName: "Specs",
                language: LanguageNames.CSharp,
                filePath: @"C:\code\Specs.csproj",
                parseOptions: CSharpParseOptions.Default,
                compilationOptions: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)))
            .AddMetadataReference(projectId, MetadataReference.CreateFromFile(typeof(object).Assembly.Location));

        var documentId = DocumentId.CreateNewId(projectId);
        solution = solution.AddDocument(documentId, "CalculatorSpecs.cs", @"
using NUnit.Framework;

public class CalculatorSpecs
{
    [Test]
    public void EmptyNUnitTest()
    {
    }
}");

        var project = solution.GetProject(projectId);
        var analyzer = new XNoseNextAnalyzer();

        var result = await analyzer.AnalyzeAsync(
            project,
            @"C:\code\Specs.csproj",
            TestContext.Current.CancellationToken);

        Assert.Contains(result.Findings, finding =>
            finding.SmellId == "empty-test"
            && finding.ProjectName == "Specs"
            && finding.TestMethod?.MethodName == "EmptyNUnitTest"
            && finding.Properties?["TestFramework"].Equals(TestFrameworkKind.NUnit.ToString()) == true
            && finding.Properties?["TestAttribute"].Equals("Test") == true);
    }
}
