using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using XNoseNext.Core.Findings;

namespace XNoseNext.Core;

public interface ISolutionSmellAnalyzer
{
    Task<TestSmellAnalysisResult> AnalyzeAsync(string solutionOrProjectPath,
        CancellationToken cancellationToken = default);

    Task<TestSmellAnalysisResult> AnalyzeAsync(
        Solution solution,
        string targetPath,
        CancellationToken cancellationToken = default)
    {
        return AnalyzeAsync(targetPath, cancellationToken);
    }

    Task<TestSmellAnalysisResult> AnalyzeAsync(
        Project project,
        string targetPath,
        CancellationToken cancellationToken = default)
    {
        return AnalyzeAsync(targetPath, cancellationToken);
    }
}