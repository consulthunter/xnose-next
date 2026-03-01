using System.Threading;
using System.Threading.Tasks;
using xNose.Core.Findings;

namespace xNose.Core;

public interface ISolutionSmellAnalyzer
{
    Task<SolutionSmellFindings> AnalyzeAsync(string solutionPath, CancellationToken cancellationToken = default);
}
