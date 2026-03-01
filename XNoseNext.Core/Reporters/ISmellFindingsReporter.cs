using System.Threading;
using System.Threading.Tasks;
using XNoseNext.Core.Findings;

namespace XNoseNext.Core.Reporters;

public interface ISmellFindingsReporter
{
    Task ReportAsync(SolutionSmellFindings findings, CancellationToken cancellationToken = default);
}
