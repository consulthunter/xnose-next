using CommandLine;

namespace XNoseNext.Tool.CLIOptions;

[Verb("detect-test-smells", HelpText = "Detects test smells.")]
public class DetectTestSmellsOptions
{
    [Option('s', "solution-path", SetName = "detect-test-smells", Required = true, HelpText = "Solution or project file path.")]
    public string SolutionFilePath { get; set; }
    [Option('c', "config", SetName = "detect-test-smells", Required = false, HelpText = "Config File path.")]
    public string ConfigFilePath { get; set; }
}
