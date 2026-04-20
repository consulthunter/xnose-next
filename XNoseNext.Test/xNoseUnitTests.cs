using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using XNoseNext.Core;
using XNoseNext.Core.Findings;
using Xunit;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace XNoseNext.Test
{
    public class XNoseUnitTests
    {
        public XNoseUnitTests()
        {
        }

        [Fact]
        public void TestDomainModel()
        {
            Assert.IsTrue(true);
        }

        [Fact]
        public async Task TestSmellDetectorReturnsStableDomainModel()
        {
            var expected = new TestSmellAnalysisResult(
                TargetPath: @"C:\code\Sample.Tests.csproj",
                TargetKind: AnalysisTargetKind.Project,
                AnalyzedAtUtc: DateTimeOffset.UtcNow,
                Findings: new List<TestSmellFinding>
                {
                    new(
                        SmellId: "empty-test",
                        SmellName: "Empty Test Smell",
                        ProjectName: "Sample.Tests",
                        ProjectPath: @"C:\code\Sample.Tests.csproj",
                        FileLocation: new SourceLocation(@"C:\code\UnitTest.cs", 12, 9),
                        TestMethod: new TestMethodLocation(
                            "UnitTest",
                            "DoesNothing",
                            new SourceLocation(@"C:\code\UnitTest.cs", 12, 9)),
                        Message: "Found: Empty Test Smell")
                });
            var detector = new TestSmellDetector(new StubAnalyzer(expected));

            var actual = await detector.AnalyzeAsync(expected.TargetPath, Xunit.TestContext.Current.CancellationToken);

            Assert.AreSame(expected, actual);
            Assert.AreEqual("empty-test", actual.Findings[0].SmellId);
            Assert.AreEqual(@"C:\code\UnitTest.cs", actual.Findings[0].FileLocation.FilePath);
            Assert.AreEqual("DoesNothing", actual.Findings[0].TestMethod?.MethodName);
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
}
