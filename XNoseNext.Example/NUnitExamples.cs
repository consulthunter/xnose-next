using System;
using NUnit.Framework;

namespace XNoseNext.Example;

public class NUnitExamples
{
    [Test]
    public void ConditionalTest()
    {
        if (DateTime.UtcNow.Year > 2000)
        {
            Assert.That(true);
        }
    }

    [TestCase(32)]
    public void MagicNumberTest(int fahrenheit)
    {
        var celsius = Converter.ConvertToCelsius(fahrenheit);
        Assert.AreEqual(0, celsius);
    }

    [Test, Ignore("Skip this for now")]
    public void IgnoredTest()
    {
        Assert.That(true);
    }
}
