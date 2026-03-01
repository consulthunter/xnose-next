using System.Threading;
using System.Threading.Tasks;
using xNose.Core.Findings;

namespace xNose.Core.Reporters;

public interface ISmellFindingsReporter
{
    Task ReportAsync(SolutionSmellFindings findings, CancellationToken cancellationToken = default);
}
