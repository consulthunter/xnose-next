using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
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
    public async Task<TestSmellAnalysisResult> CollectAsync(string solutionOrProjectPath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(solutionOrProjectPath))
            throw new ArgumentException("Solution or project path must be provided.", nameof(solutionOrProjectPath));

        var findings = await _analyzer.AnalyzeAsync(solutionOrProjectPath, cancellationToken);
        

        return findings;
    }

    public Task<TestSmellAnalysisResult> CollectAsync(
        Solution solution,
        string targetPath,
        CancellationToken cancellationToken = default)
    {
        if (solution is null) throw new ArgumentNullException(nameof(solution));
        if (string.IsNullOrWhiteSpace(targetPath))
            throw new ArgumentException("Target path must be provided.", nameof(targetPath));

        return _analyzer.AnalyzeAsync(solution, targetPath, cancellationToken);
    }

    public Task<TestSmellAnalysisResult> CollectAsync(
        Project project,
        string targetPath,
        CancellationToken cancellationToken = default)
    {
        if (project is null) throw new ArgumentNullException(nameof(project));
        if (string.IsNullOrWhiteSpace(targetPath))
            throw new ArgumentException("Target path must be provided.", nameof(targetPath));

        return _analyzer.AnalyzeAsync(project, targetPath, cancellationToken);
    }

    /// <summary>
    /// Convenience method: collects + emits JSON (or any reporter). Returns nothing.
    /// </summary>
    public async Task CollectAndReportAsync(
        string solutionOrProjectPath,
        ISmellFindingsReporter reporter,
        CancellationToken cancellationToken = default)
    {
        if (reporter is null) throw new ArgumentNullException(nameof(reporter));

        var findings = await CollectAsync(solutionOrProjectPath, cancellationToken);
        await reporter.ReportAsync(findings, cancellationToken);
    }
}
