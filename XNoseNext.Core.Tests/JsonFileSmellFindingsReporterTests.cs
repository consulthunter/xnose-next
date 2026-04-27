using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using XNoseNext.Core.Findings;
using XNoseNext.Core.Reporters;
using Xunit;

namespace XNoseNext.Core.Tests;

public class JsonFileSmellFindingsReporterTests
{
    [Fact]
    public async Task ReportAsyncCreatesDirectoryAndWritesIndentedJson()
    {
        var outputDirectory = Path.Combine(Path.GetTempPath(), "xnose-next-tests", Guid.NewGuid().ToString("N"));
        var outputPath = Path.Combine(outputDirectory, "reports", "xnose-next-report.json");
        var findings = new TestSmellAnalysisResult(
            @"C:\code\Sample.Tests.csproj",
            AnalysisTargetKind.Project,
            new DateTimeOffset(2026, 4, 23, 12, 0, 0, TimeSpan.Zero),
            new List<TestSmellFinding>
            {
                new(
                    "empty-test",
                    "Empty Test Smell",
                    "Sample.Tests",
                    @"C:\code\Sample.Tests.csproj",
                    new SourceLocation(@"C:\code\UnitTest.cs", 5, 9),
                    null,
                    "Found: Empty Test Smell")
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
            if (Directory.Exists(outputDirectory)) Directory.Delete(outputDirectory, true);
        }
    }
}