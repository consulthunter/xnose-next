namespace Xunit
{
    public sealed class FactAttribute : Attribute
    {
        public string? Skip { get; set; }
    }

    public sealed class TheoryAttribute : Attribute
    {
        public string? Skip { get; set; }
    }

    public static class Assert
    {
        public static void Equal<T>(T expected, T actual)
        {
        }

        public static void True(bool condition)
        {
        }

        public static void False(bool condition)
        {
        }
    }
}

namespace NUnit.Framework
{
    public sealed class TestAttribute : Attribute
    {
    }

    public sealed class TestCaseAttribute : Attribute
    {
        public TestCaseAttribute(params object[] arguments)
        {
        }
    }

    public sealed class TestCaseSourceAttribute : Attribute
    {
        public TestCaseSourceAttribute(string sourceName)
        {
        }
    }

    public sealed class IgnoreAttribute : Attribute
    {
        public IgnoreAttribute()
        {
        }

        public IgnoreAttribute(string reason)
        {
        }
    }

    public sealed class ExplicitAttribute : Attribute
    {
    }

    public static class Assert
    {
        public static void That(bool condition)
        {
        }

        public static void AreEqual<T>(T expected, T actual)
        {
        }
    }
}

namespace Microsoft.VisualStudio.TestTools.UnitTesting
{
    public sealed class TestMethodAttribute : Attribute
    {
    }

    public sealed class DataTestMethodAttribute : Attribute
    {
    }

    public sealed class IgnoreAttribute : Attribute
    {
    }

    public sealed class ExpectedExceptionAttribute : Attribute
    {
        public ExpectedExceptionAttribute(Type exceptionType)
        {
        }
    }

    public static class Assert
    {
        public static void AreEqual<T>(T expected, T actual)
        {
        }

        public static void IsTrue(bool condition)
        {
        }
    }
}
