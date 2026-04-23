using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using XNoseNext.Core;
using XNoseNext.Core.Findings;
using XNoseNext.Core.Reporters;
using Xunit;

namespace XNoseNext.Core.Test;

public class SmellFindingsServiceTests
{
    [Fact]
    public async Task CollectAsyncRejectsMissingPath()
    {
        var service = new SmellFindingsService(new StubAnalyzer(CreateResult()));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CollectAsync(" ", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task CollectAsyncReturnsAnalyzerResult()
    {
        var expected = CreateResult();
        var analyzer = new StubAnalyzer(expected);
        var service = new SmellFindingsService(analyzer);

        var actual = await service.CollectAsync(expected.TargetPath, TestContext.Current.CancellationToken);

        Assert.Same(expected, actual);
        Assert.Equal(expected.TargetPath, analyzer.LastPath);
    }

    [Fact]
    public async Task CollectAndReportAsyncReportsCollectedResult()
    {
        var expected = CreateResult();
        var reporter = new CapturingReporter();
        var service = new SmellFindingsService(new StubAnalyzer(expected));

        await service.CollectAndReportAsync(expected.TargetPath, reporter, TestContext.Current.CancellationToken);

        Assert.Same(expected, reporter.ReportedResult);
    }

    [Fact]
    public async Task CollectAndReportAsyncRejectsMissingReporter()
    {
        var service = new SmellFindingsService(new StubAnalyzer(CreateResult()));

        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            service.CollectAndReportAsync("sample.csproj", null, TestContext.Current.CancellationToken));
    }

    private static TestSmellAnalysisResult CreateResult()
    {
        return new TestSmellAnalysisResult(
            TargetPath: @"C:\code\Sample.Tests.csproj",
            TargetKind: AnalysisTargetKind.Project,
            AnalyzedAtUtc: DateTimeOffset.UtcNow,
            Findings: new List<TestSmellFinding>());
    }

    private sealed class StubAnalyzer : ISolutionSmellAnalyzer
    {
        private readonly TestSmellAnalysisResult _result;

        public StubAnalyzer(TestSmellAnalysisResult result)
        {
            _result = result;
        }

        public string LastPath { get; private set; }

        public Task<TestSmellAnalysisResult> AnalyzeAsync(
            string solutionOrProjectPath,
            CancellationToken cancellationToken = default)
        {
            LastPath = solutionOrProjectPath;
            return Task.FromResult(_result);
        }
    }

    private sealed class CapturingReporter : ISmellFindingsReporter
    {
        public TestSmellAnalysisResult ReportedResult { get; private set; }

        public Task ReportAsync(TestSmellAnalysisResult findings, CancellationToken cancellationToken = default)
        {
            ReportedResult = findings;
            return Task.CompletedTask;
        }
    }
}
