using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using XNoseNext.Core.Findings;
using XNoseNext.Core.Reporters;
using Xunit;

namespace XNoseNext.Core.Test;

public class JsonFileSmellFindingsReporterTests
{
    [Fact]
    public async Task ReportAsyncCreatesDirectoryAndWritesIndentedJson()
    {
        var outputDirectory = Path.Combine(Path.GetTempPath(), "xnose-next-tests", Guid.NewGuid().ToString("N"));
        var outputPath = Path.Combine(outputDirectory, "reports", "xnose-next-report.json");
        var findings = new TestSmellAnalysisResult(
            TargetPath: @"C:\code\Sample.Tests.csproj",
            TargetKind: AnalysisTargetKind.Project,
            AnalyzedAtUtc: new DateTimeOffset(2026, 4, 23, 12, 0, 0, TimeSpan.Zero),
            Findings: new List<TestSmellFinding>
            {
                new(
                    SmellId: "empty-test",
                    SmellName: "Empty Test Smell",
                    ProjectName: "Sample.Tests",
                    ProjectPath: @"C:\code\Sample.Tests.csproj",
                    FileLocation: new SourceLocation(@"C:\code\UnitTest.cs", 5, 9),
                    TestMethod: null,
                    Message: "Found: Empty Test Smell")
            });

        try
        {
            var reporter = new JsonFileSmellFindingsReporter(outputPath);

            await reporter.ReportAsync(findings, TestContext.Current.CancellationToken);

            Assert.True(File.Exists(outputPath));
            var json = await File.ReadAllTextAsync(outputPath, TestContext.Current.CancellationToken);
            var parsed = JObject.Parse(json);
            Assert.Contains(Environment.NewLine, json);
            Assert.Equal(@"C:\code\Sample.Tests.csproj", parsed["TargetPath"]?.Value<string>());
            Assert.Equal("empty-test", parsed["Findings"]?[0]?["SmellId"]?.Value<string>());
            Assert.Null(parsed["Findings"]?[0]?["TestMethod"]);
        }
        finally
        {
            if (Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, recursive: true);
            }
        }
    }
}
