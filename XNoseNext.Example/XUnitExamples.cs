using System.Threading;
using Xunit;

namespace XNoseNext.Example;

public class XUnitExamples
{
    [Fact]
    public void EmptyTest()
    {
    }

    [Fact]
    public void AssertionRouletteTest()
    {
        Assert.Equal(2, 1 + 1);
        Assert.Equal(3, 1 + 2);
        Assert.Equal(4, 2 + 2);
    }

    [Fact(Skip = "Skip this for now")]
    public void SkippedTest()
    {
        Assert.Equal(2, 1 + 1);
    }

    [Theory]
    public void SleepyTheory()
    {
        Thread.Sleep(1000);
        Assert.Equal(true, true);
    }
}
