namespace XNoseNext.Core.Smells
{
    public class IgnoreTestSmell : ASmell
    {
        public override bool HasSmell()
        {
            return TestFrameworkDetector.GetTestMethodInfo(Node).IsSkipped;
        }

        public override string Name()
        {
            return nameof(IgnoreTestSmell);
        }
    }
}
