using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace XNoseNext.Example;

public class MSTestExamples
{
    [TestMethod]
    public void BoolInAssertEqualTest()
    {
        var actual = Converter.IsCycleExist(5);
        Assert.AreEqual(true, actual);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ExpectedExceptionTest()
    {
        throw new InvalidOperationException();
    }

    [DataTestMethod]
    [Ignore]
    public void IgnoredDataTest()
    {
        Assert.IsTrue(true);
    }
}
