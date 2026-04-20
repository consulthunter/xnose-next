using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using XNoseNext.Core.Findings;

namespace XNoseNext.Core;

public sealed class TestSmellDetector
{
    private readonly SmellFindingsService _service;

    public TestSmellDetector()
        : this(new XNoseNextAnalyzer())
    {
    }

    public TestSmellDetector(ISolutionSmellAnalyzer analyzer)
    {
        _service = new SmellFindingsService(analyzer);
    }

    public Task<TestSmellAnalysisResult> AnalyzeAsync(
        string solutionOrProjectPath,
        CancellationToken cancellationToken = default)
    {
        return _service.CollectAsync(solutionOrProjectPath, cancellationToken);
    }

    public Task<TestSmellAnalysisResult> AnalyzeAsync(
        Solution solution,
        string targetPath,
        CancellationToken cancellationToken = default)
    {
        return _service.CollectAsync(solution, targetPath, cancellationToken);
    }

    public Task<TestSmellAnalysisResult> AnalyzeAsync(
        Project project,
        string targetPath,
        CancellationToken cancellationToken = default)
    {
        return _service.CollectAsync(project, targetPath, cancellationToken);
    }
}
