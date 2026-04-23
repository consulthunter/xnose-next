using System.Linq;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using XNoseNext.Core.Smells;

namespace XNoseNext.Core.Test.Smells;

internal static class SmellTestHelpers
{
    public static bool HasSmell<TSmell>(string methodSource)
        where TSmell : ASmell, new()
    {
        var smell = new TSmell
        {
            Node = ParseMethod(methodSource)
        };

        return smell.HasSmell();
    }

    public static MethodDeclarationSyntax ParseMethod(string methodSource)
    {
        var source = @"
using System;
using System.Threading;
using Xunit;

public class SampleTests
{
" + methodSource + @"
}";

        var root = CSharpSyntaxTree.ParseText(source).GetCompilationUnitRoot();
        return root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();
    }
}
