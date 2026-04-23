namespace XNoseNext.Core.Smells
{
    public class ExpectedExceptionTestSmell : ASmell
    {
        public override bool HasSmell()
        {
            return TestFrameworkDetector.HasAttribute(Node, "ExpectedException");
        }

        public override string Name()
        {
            return nameof(ExpectedExceptionTestSmell);
        }
    }
}
