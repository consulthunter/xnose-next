namespace XNoseNext.Core.Findings;

public sealed record SourceLocation(
    string FilePath,
    int? Line,
    int? Column
);
