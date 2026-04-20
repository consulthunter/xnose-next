using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace XNoseNext.Core.Smells
{
    public abstract class ASmell
    {
        public MethodDeclarationSyntax Node { get; set; }
        public Dictionary<string, Dictionary<string, bool>> otherMethodTestSmell { get; set; }
        public abstract string Name();

        public abstract bool HasSmell();

        public virtual SyntaxNode GetRoot()
        {
            var methodText = Node?.Body?.ToFullString()
                             ?? Node?.ExpressionBody?.Expression.ToFullString()
                             ?? string.Empty;

            return CSharpSyntaxTree.ParseText(methodText).GetRoot();
        }
    }
}
