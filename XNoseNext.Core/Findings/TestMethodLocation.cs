namespace XNoseNext.Core.Findings;

public sealed record TestMethodLocation(
    string ContainingTypeName,
    string MethodName,
    SourceLocation Location
);
