using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace XNoseNext.Core;

public static class TestFrameworkDetector
{
    private static readonly HashSet<string> XUnitTestAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "Fact",
        "Theory"
    };

    private static readonly HashSet<string> NUnitTestAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "Test",
        "TestCase",
        "TestCaseSource"
    };

    private static readonly HashSet<string> MSTestTestAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "TestMethod",
        "DataTestMethod"
    };

    public static TestMethodInfo GetTestMethodInfo(MethodDeclarationSyntax method)
    {
        var attributes = GetAttributes(method).ToList();
        var isSkipped = IsSkipped(attributes);

        foreach (var attribute in attributes)
        {
            var attributeName = NormalizeAttributeName(attribute.Name.ToString());
            var framework = GetFramework(attributeName);
            if (framework != TestFrameworkKind.Unknown)
            {
                return new TestMethodInfo(
                    IsTestMethod: true,
                    Framework: framework,
                    AttributeName: attributeName,
                    IsSkipped: isSkipped);
            }
        }

        return new TestMethodInfo(
            IsTestMethod: false,
            Framework: TestFrameworkKind.Unknown,
            AttributeName: string.Empty,
            IsSkipped: isSkipped);
    }

    public static bool HasAttribute(MethodDeclarationSyntax method, string attributeName)
    {
        return GetAttributes(method)
            .Select(attribute => NormalizeAttributeName(attribute.Name.ToString()))
            .Any(name => name.Equals(attributeName, StringComparison.OrdinalIgnoreCase));
    }

    public static string NormalizeAttributeName(string attributeName)
    {
        const string attributeSuffix = "Attribute";

        var normalized = attributeName.Replace("global::", string.Empty, StringComparison.Ordinal);
        var genericMarkerIndex = normalized.IndexOf('<');
        if (genericMarkerIndex >= 0)
        {
            normalized = normalized[..genericMarkerIndex];
        }

        var lastDotIndex = normalized.LastIndexOf('.');
        if (lastDotIndex >= 0)
        {
            normalized = normalized[(lastDotIndex + 1)..];
        }

        if (normalized.EndsWith(attributeSuffix, StringComparison.OrdinalIgnoreCase))
        {
            normalized = normalized[..^attributeSuffix.Length];
        }

        return normalized;
    }

    private static IEnumerable<AttributeSyntax> GetAttributes(MethodDeclarationSyntax method)
    {
        return method.AttributeLists.SelectMany(attributeList => attributeList.Attributes);
    }

    private static TestFrameworkKind GetFramework(string attributeName)
    {
        if (XUnitTestAttributes.Contains(attributeName))
        {
            return TestFrameworkKind.XUnit;
        }

        if (NUnitTestAttributes.Contains(attributeName))
        {
            return TestFrameworkKind.NUnit;
        }

        if (MSTestTestAttributes.Contains(attributeName))
        {
            return TestFrameworkKind.MSTest;
        }

        return TestFrameworkKind.Unknown;
    }

    private static bool IsSkipped(IEnumerable<AttributeSyntax> attributes)
    {
        foreach (var attribute in attributes)
        {
            var attributeName = NormalizeAttributeName(attribute.Name.ToString());
            if (attributeName.Equals("Ignore", StringComparison.OrdinalIgnoreCase)
                || attributeName.Equals("Explicit", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (HasNamedArgument(attribute, "Skip"))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasNamedArgument(AttributeSyntax attribute, string argumentName)
    {
        return attribute.ArgumentList?.Arguments.Any(argument =>
            argument.NameEquals?.Name.Identifier.ValueText.Equals(argumentName, StringComparison.OrdinalIgnoreCase) == true) == true;
    }
}
