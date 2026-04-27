using XNoseNext.Core;
using XNoseNext.Core.Tests.Smells;
using Xunit;

namespace XNoseNext.Core.Tests;

public class TestFrameworkDetectorTests
{
    [Theory]
    [InlineData("[Fact]", TestFrameworkKind.XUnit, "Fact")]
    [InlineData("[Theory]", TestFrameworkKind.XUnit, "Theory")]
    [InlineData("[Xunit.FactAttribute]", TestFrameworkKind.XUnit, "Fact")]
    [InlineData("[Test]", TestFrameworkKind.NUnit, "Test")]
    [InlineData("[TestCase(1)]", TestFrameworkKind.NUnit, "TestCase")]
    [InlineData("[TestCaseSource(nameof(Cases))]", TestFrameworkKind.NUnit, "TestCaseSource")]
    [InlineData("[NUnit.Framework.TestAttribute]", TestFrameworkKind.NUnit, "Test")]
    [InlineData("[TestMethod]", TestFrameworkKind.MSTest, "TestMethod")]
    [InlineData("[DataTestMethod]", TestFrameworkKind.MSTest, "DataTestMethod")]
    [InlineData("[Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute]", TestFrameworkKind.MSTest,
        "TestMethod")]
    public void GetTestMethodInfoRecognizesSupportedFrameworkAttributes(
        string attributeSource,
        TestFrameworkKind expectedFramework,
        string expectedAttributeName)
    {
        var method = SmellTestHelpers.ParseMethod(@"
    " + attributeSource + @"
    public void Sample()
    {
        Assert.True(true);
    }");

        var info = TestFrameworkDetector.GetTestMethodInfo(method);

        Assert.True(info.IsTestMethod);
        Assert.Equal(expectedFramework, info.Framework);
        Assert.Equal(expectedAttributeName, info.AttributeName);
        Assert.False(info.IsSkipped);
    }

    [Theory]
    [InlineData("[Fact(Skip = \"reason\")]", TestFrameworkKind.XUnit)]
    [InlineData("[Theory(Skip = \"reason\")]", TestFrameworkKind.XUnit)]
    [InlineData("[Test, Ignore(\"reason\")]", TestFrameworkKind.NUnit)]
    [InlineData("[Test, Explicit]", TestFrameworkKind.NUnit)]
    [InlineData("[TestMethod, Ignore]", TestFrameworkKind.MSTest)]
    public void GetTestMethodInfoDetectsSkippedTests(string attributeSource, TestFrameworkKind expectedFramework)
    {
        var method = SmellTestHelpers.ParseMethod(@"
    " + attributeSource + @"
    public void Sample()
    {
        Assert.True(true);
    }");

        var info = TestFrameworkDetector.GetTestMethodInfo(method);

        Assert.True(info.IsTestMethod);
        Assert.Equal(expectedFramework, info.Framework);
        Assert.True(info.IsSkipped);
    }

    [Fact]
    public void GetTestMethodInfoIgnoresNonTestMethods()
    {
        var method = SmellTestHelpers.ParseMethod(@"
    public void Helper()
    {
        Assert.True(true);
    }");

        var info = TestFrameworkDetector.GetTestMethodInfo(method);

        Assert.False(info.IsTestMethod);
        Assert.Equal(TestFrameworkKind.Unknown, info.Framework);
        Assert.Equal(string.Empty, info.AttributeName);
    }
}