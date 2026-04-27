using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using XNoseNext.Core;
using XNoseNext.Core.Findings;
using Xunit;

namespace XNoseNext.Core.Tests;

public class XNoseNextUnitTests
{
    public XNoseNextUnitTests()
    {
    }

    [Fact]
    public void TestDomainModel()
    {
        Assert.True(true);
    }

    [Fact]
    public async Task TestSmellDetectorReturnsStableDomainModel()
    {
        var expected = new TestSmellAnalysisResult(
            @"C:\code\Sample.Tests.csproj",
            AnalysisTargetKind.Project,
            DateTimeOffset.UtcNow,
            new List<TestSmellFinding>
            {
                new(
                    "empty-test",
                    "Empty Test Smell",
                    "Sample.Tests",
                    @"C:\code\Sample.Tests.csproj",
                    new SourceLocation(@"C:\code\UnitTest.cs", 12, 9),
                    new TestMethodLocation(
                        "UnitTest",
                        "DoesNothing",
                        new SourceLocation(@"C:\code\UnitTest.cs", 12, 9)),
                    "Found: Empty Test Smell")
            });
        var detector = new TestSmellDetector(new StubAnalyzer(expected));

        var actual = await detector.AnalyzeAsync(expected.TargetPath, TestContext.Current.CancellationToken);

        Assert.Same(expected, actual);
        Assert.Equal("empty-test", actual.Findings[0].SmellId);
        Assert.Equal(@"C:\code\UnitTest.cs", actual.Findings[0].FileLocation.FilePath);
        Assert.Equal("DoesNothing", actual.Findings[0].TestMethod?.MethodName);
    }

    private sealed class StubAnalyzer : ISolutionSmellAnalyzer
    {
        private readonly TestSmellAnalysisResult _result;

        public StubAnalyzer(TestSmellAnalysisResult result)
        {
            _result = result;
        }

        public Task<TestSmellAnalysisResult> AnalyzeAsync(
            string solutionOrProjectPath,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_result);
        }
    }
}