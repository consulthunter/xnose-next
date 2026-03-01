using System.Collections.Generic;

namespace xNose.Core.Findings;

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