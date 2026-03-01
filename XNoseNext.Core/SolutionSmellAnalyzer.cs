using System.Threading;
using System.Threading.Tasks;
using XNoseNext.Core.Findings;

namespace XNoseNext.Core;

public interface ISolutionSmellAnalyzer
{
    Task<SolutionSmellFindings> AnalyzeAsync(string solutionPath, CancellationToken cancellationToken = default);
}
