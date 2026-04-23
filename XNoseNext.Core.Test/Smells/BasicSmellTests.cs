using XNoseNext.Core.Smells;
using Xunit;

namespace XNoseNext.Core.Test.Smells;

public class BasicSmellTests
{
    [Fact]
    public void EmptyTestSmellDetectsMethodWithNoStatements()
    {
        var hasSmell = SmellTestHelpers.HasSmell<EmptyTestSmell>(@"
    [Fact]
    public void EmptyTest()
    {
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void EmptyTestSmellIgnoresMethodWithStatements()
    {
        var hasSmell = SmellTestHelpers.HasSmell<EmptyTestSmell>(@"
    [Fact]
    public void NonEmptyTest()
    {
        Assert.True(true);
    }");

        Assert.False(hasSmell);
    }

    [Fact]
    public void ConditionalTestSmellDetectsBranching()
    {
        var hasSmell = SmellTestHelpers.HasSmell<ConditionalTestSmell>(@"
    [Fact]
    public void ConditionalTest()
    {
        if (DateTime.UtcNow.Year > 2000)
        {
            Assert.True(true);
        }
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void SleepyTestSmellDetectsThreadSleep()
    {
        var hasSmell = SmellTestHelpers.HasSmell<SleepyTestSmell>(@"
    [Fact]
    public void SleepyTest()
    {
        Thread.Sleep(100);
        Assert.True(true);
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void RedundantPrintTestSmellDetectsConsoleWrite()
    {
        var hasSmell = SmellTestHelpers.HasSmell<RedundantPrintTestSmell>(@"
    [Fact]
    public void PrintTest()
    {
        Console.WriteLine(""debug"");
        Assert.True(true);
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void IgnoreTestSmellDetectsSkippedFact()
    {
        var hasSmell = SmellTestHelpers.HasSmell<IgnoreTestSmell>(@"
    [Fact(Skip = ""not now"")]
    public void SkippedTest()
    {
        Assert.True(true);
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void IgnoreTestSmellDetectsNUnitIgnore()
    {
        var hasSmell = SmellTestHelpers.HasSmell<IgnoreTestSmell>(@"
    [Test, Ignore(""not now"")]
    public void SkippedTest()
    {
        Assert.True(true);
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void IgnoreTestSmellDetectsMSTestIgnore()
    {
        var hasSmell = SmellTestHelpers.HasSmell<IgnoreTestSmell>(@"
    [TestMethod, Ignore]
    public void SkippedTest()
    {
        Assert.True(true);
    }");

        Assert.True(hasSmell);
    }
}
