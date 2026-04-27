using System;
using System.Collections.Generic;

namespace XNoseNext.Core.Findings;

public sealed record SolutionSmellFindings(
    string SolutionPath,
    DateTimeOffset AnalyzedAtUtc,
    IReadOnlyList<SmellFinding> Findings
)
{
    public int TotalCount => Findings.Count;

    public IReadOnlyDictionary<string, int> CountBySmellId()
    {
        var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in Findings)
        {
            dict.TryGetValue(f.SmellId, out var count);
            dict[f.SmellId] = count + 1;
        }

        return dict;
    }
}