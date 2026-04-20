using System.Collections.Generic;

namespace XNoseNext.Core.Findings;

public sealed record TestSmellFinding(
    string SmellId,
    string SmellName,
    string ProjectName,
    string? ProjectPath,
    SourceLocation FileLocation,
    TestMethodLocation? TestMethod,
    string Message,
    string? Severity = null,
    IReadOnlyDictionary<string, object>? Properties = null
);
