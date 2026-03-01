using Microsoft.CodeAnalysis.CSharp.Syntax;
using XNoseNext.Core.Smells;


namespace XNoseNext.Core.Smells
{
    public class EmptyTestSmell : ASmell
    {
        public override string Name()
        {
            return nameof(EmptyTestSmell);
        }

        public override bool HasSmell()
        {
            return Node is not null && Node.Body?.Statements.Count == 0;
        }

    }
}
