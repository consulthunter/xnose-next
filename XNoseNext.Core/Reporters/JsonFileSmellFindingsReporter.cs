using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using XNoseNext.Core.Findings;

namespace XNoseNext.Core.Reporters;

public sealed class JsonFileSmellFindingsReporter : ISmellFindingsReporter
{
    private readonly string _outputPath;
    private readonly JsonSerializerSettings _settings;

    public JsonFileSmellFindingsReporter(string outputPath, JsonSerializerSettings? settings = null)
    {
        _outputPath = outputPath;
        _settings = settings ?? new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore
        };
    }

    public async Task ReportAsync(TestSmellAnalysisResult findings, CancellationToken cancellationToken = default)
    {
        var json = JsonConvert.SerializeObject(findings, _settings);

        var dir = Path.GetDirectoryName(_outputPath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        await File.WriteAllTextAsync(_outputPath, json, Encoding.UTF8, cancellationToken);
    }
}
