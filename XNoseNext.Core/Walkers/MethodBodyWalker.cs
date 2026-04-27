using System.Collections.Generic;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace XNoseNext.Core.Walkers;

public class MethodBodyWalker : CSharpSyntaxWalker
{
    public List<string> Expressions { get; set; } = new();
    public List<InvocationExpressionSyntax> Invocations { get; set; } = new();
    public List<string> LocalDeclarations { get; set; } = new();

    public override void VisitLocalDeclarationStatement(LocalDeclarationStatementSyntax node)
    {
        LocalDeclarations.Add(node.ToString().Trim());
    }

    public override void VisitExpressionStatement(ExpressionStatementSyntax node)
    {
        Expressions.Add(node.ToString().Trim());
        var invocation = node.Expression as InvocationExpressionSyntax;
        if (invocation is not null) Invocations.Add(invocation);
    }
}