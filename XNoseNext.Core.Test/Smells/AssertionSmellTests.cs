using XNoseNext.Core.Smells;
using Xunit;

namespace XNoseNext.Core.Test.Smells;

public class AssertionSmellTests
{
    [Fact]
    public void AssertionRouletteTestSmellDetectsMoreThanTwoAssertions()
    {
        var hasSmell = SmellTestHelpers.HasSmell<AssertionRouletteTestSmell>(@"
    [Fact]
    public void RouletteTest()
    {
        Assert.Equal(1, 1);
        Assert.Equal(2, 2);
        Assert.Equal(3, 3);
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void BoolInAssertEqualSmellDetectsBooleanLiteral()
    {
        var hasSmell = SmellTestHelpers.HasSmell<BoolInAssertEqualSmell>(@"
    [Fact]
    public void BoolAssertTest()
    {
        var actual = true;
        Assert.Equal(true, actual);
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void EqualInAssertSmellDetectsEqualityInsideAssertTrue()
    {
        var hasSmell = SmellTestHelpers.HasSmell<EqualInAssertSmell>(@"
    [Fact]
    public void EqualInAssertTest()
    {
        var actual = 1;
        Assert.True(actual == 1);
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void RedundantAssertionTestSmellDetectsSameExpectedAndActual()
    {
        var hasSmell = SmellTestHelpers.HasSmell<RedundantAssertionTestSmell>(@"
    [Fact]
    public void RedundantAssertTest()
    {
        var actual = 1;
        Assert.Equal(actual, actual);
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void MagicNumberTestSmellDetectsNumericLiteralComparedToVariable()
    {
        var hasSmell = SmellTestHelpers.HasSmell<MagicNumberTestSmell>(@"
    [Fact]
    public void MagicNumberTest()
    {
        var actual = 42;
        Assert.Equal(42, actual);
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void SensitiveEqualitySmellDetectsToStringAssertion()
    {
        var hasSmell = SmellTestHelpers.HasSmell<SensitiveEqualitySmell>(@"
    [Fact]
    public void SensitiveEqualityTest()
    {
        var actual = 42;
        Assert.Equal(""42"", actual.ToString());
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void ExpectedExceptionTestSmellDetectsMSTestExpectedException()
    {
        var hasSmell = SmellTestHelpers.HasSmell<ExpectedExceptionTestSmell>(@"
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ExpectedExceptionTest()
    {
        throw new InvalidOperationException();
    }");

        Assert.True(hasSmell);
    }

    [Fact]
    public void ExpectedExceptionTestSmellDetectsQualifiedExpectedExceptionAttribute()
    {
        var hasSmell = SmellTestHelpers.HasSmell<ExpectedExceptionTestSmell>(@"
    [Test]
    [Microsoft.VisualStudio.TestTools.UnitTesting.ExpectedExceptionAttribute(typeof(InvalidOperationException))]
    public void ExpectedExceptionTest()
    {
        throw new InvalidOperationException();
    }");

        Assert.True(hasSmell);
    }
}
