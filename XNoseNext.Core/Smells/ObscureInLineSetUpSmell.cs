using System;
using XNoseNext.Core.Smells;
using XNoseNext.Core.Walkers;

namespace XNoseNext.Core.Smells
{
	public class ObscureInLineSetUpSmell : ASmell
	{

        public override bool HasSmell()
        {
            var root = GetRoot();
            var methodWalker = new MethodBodyWalker();
            methodWalker.Visit(root);
            return methodWalker.LocalDeclarations.Count > 10;
        }

        public override string Name()
        {
            return nameof(ObscureInLineSetUpSmell);
        }
    }
}

