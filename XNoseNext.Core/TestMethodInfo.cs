namespace XNoseNext.Core;

public sealed record TestMethodInfo(
    bool IsTestMethod,
    TestFrameworkKind Framework,
    string AttributeName,
    bool IsSkipped
);
