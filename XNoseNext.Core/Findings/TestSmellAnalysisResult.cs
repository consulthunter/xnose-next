using System;
using System.Collections.Generic;

namespace XNoseNext.Core.Findings;

public sealed record TestSmellAnalysisResult(
    string TargetPath,
    AnalysisTargetKind TargetKind,
    DateTimeOffset AnalyzedAtUtc,
    IReadOnlyList<TestSmellFinding> Findings
)
{
    public int TotalCount => Findings.Count;

    public IReadOnlyDictionary<string, int> CountBySmellId()
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var finding in Findings)
        {
            counts.TryGetValue(finding.SmellId, out var count);
            counts[finding.SmellId] = count + 1;
        }

        return counts;
    }
}
