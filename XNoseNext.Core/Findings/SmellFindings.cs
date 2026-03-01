using System.Collections.Generic;

namespace XNoseNext.Core.Findings;

public sealed record SmellFinding(
    string SmellId,
    string SmellName,
    string ProjectName,
    string DocumentPath,
    string? ContainingTypeName,
    string? MethodName,
    int? Line,
    int? Column,
    string Message,
    string? Severity = null,
    IReadOnlyDictionary<string, object>? Properties = null
);