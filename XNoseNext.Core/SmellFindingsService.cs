using System;
using System.Threading;
using System.Threading.Tasks;
using XNoseNext.Core.Findings;
using XNoseNext.Core.Reporters;

namespace XNoseNext.Core;

public sealed class SmellFindingsService
{
    private readonly ISolutionSmellAnalyzer _analyzer;

    public SmellFindingsService(ISolutionSmellAnalyzer analyzer)
    {
        _analyzer = analyzer;
    }

    /// <summary>
    /// Core method: returns findings for other usage (UI, thresholds, CI gates, etc.).
    /// </summary>
    public async Task<SolutionSmellFindings> CollectAsync(string solutionPath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(solutionPath))
            throw new ArgumentException("Solution path must be provided.", nameof(solutionPath));

        var findings = await _analyzer.AnalyzeAsync(solutionPath, cancellationToken);
        

        return findings;
    }

    /// <summary>
    /// Convenience method: collects + emits JSON (or any reporter). Returns nothing.
    /// </summary>
    public async Task CollectAndReportAsync(
        string solutionPath,
        ISmellFindingsReporter reporter,
        CancellationToken cancellationToken = default)
    {
        if (reporter is null) throw new ArgumentNullException(nameof(reporter));

        var findings = await CollectAsync(solutionPath, cancellationToken);
        await reporter.ReportAsync(findings, cancellationToken);
    }
}
