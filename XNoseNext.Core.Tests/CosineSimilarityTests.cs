using XNoseNext.Core;
using Xunit;

namespace XNoseNext.Core.Tests;

public class CosineSimilarityTests
{
    [Fact]
    public void CalculateReturnsOneForIdenticalText()
    {
        var similarity = CosineSimilarity.Calculate("alpha beta beta", "alpha beta beta");

        Assert.Equal(1.0, similarity, precision: 10);
    }

    [Fact]
    public void CalculateReturnsZeroForDisjointText()
    {
        var similarity = CosineSimilarity.Calculate("alpha beta", "gamma delta");

        Assert.Equal(0.0, similarity, precision: 10);
    }

    [Fact]
    public void CalculateUsesTermFrequencyForPartialOverlap()
    {
        var similarity = CosineSimilarity.Calculate("alpha beta beta", "alpha beta gamma");

        Assert.Equal(0.7745966692, similarity, precision: 10);
    }

    [Fact]
    public void CalculateIsCaseInsensitiveAndSplitsOnPunctuation()
    {
        var similarity = CosineSimilarity.Calculate("Assert.Equal(value)", "assert equal value");

        Assert.Equal(1.0, similarity, precision: 10);
    }

    [Theory]
    [InlineData("", "", 1.0)]
    [InlineData("", "alpha", 0.0)]
    [InlineData("alpha", "", 0.0)]
    public void CalculateHandlesEmptyText(string left, string right, double expected)
    {
        var similarity = CosineSimilarity.Calculate(left, right);

        Assert.Equal(expected, similarity, precision: 10);
    }
}
