
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using XNoseNext.Core;
using XNoseNext.Core.Reporters;
using XNoseNext.Tool.CLIOptions;

namespace XNoseNext.Tool
{
    public static class Program
    {
        private const string DetectTestSmellsCommand = "detect-test-smells";

        /// <summary>
        ///     Main
        /// </summary>
        /// <param name="args">Arguments passed from the CLI</param>
        public static async Task<int> Main(string[] args)
        {
            var parseResult = ParseArguments(args);
            if (parseResult.ShowHelp)
            {
                PrintHelp();
                return 0;
            }

            if (parseResult.ErrorMessage is not null)
            {
                Console.Error.WriteLine(parseResult.ErrorMessage);
                Console.Error.WriteLine();
                PrintHelp();
                return 1;
            }

            await RunXNose(parseResult.Options);
            return 0;
        }

        private static CliParseResult ParseArguments(IReadOnlyList<string> args)
        {
            if (args.Count == 0)
            {
                return CliParseResult.Error("Missing command.");
            }

            var index = 0;
            if (IsHelp(args[index]))
            {
                return CliParseResult.Help();
            }

            if (string.Equals(args[index], DetectTestSmellsCommand, StringComparison.OrdinalIgnoreCase))
            {
                index++;
            }
            else if (!IsOption(args[index]))
            {
                return CliParseResult.Error($"Unknown command '{args[index]}'.");
            }

            var options = new DetectTestSmellsOptions();

            while (index < args.Count)
            {
                var arg = args[index];
                if (IsHelp(arg))
                {
                    return CliParseResult.Help();
                }

                var optionName = arg;
                string optionValue = null;
                var equalsIndex = arg.IndexOf('=');
                if (equalsIndex >= 0)
                {
                    optionName = arg[..equalsIndex];
                    optionValue = arg[(equalsIndex + 1)..];
                }

                if (!IsOption(optionName))
                {
                    return CliParseResult.Error($"Unexpected argument '{arg}'.");
                }

                optionValue ??= GetOptionValue(args, ref index);
                if (optionValue is null)
                {
                    return CliParseResult.Error($"Missing value for option '{optionName}'.");
                }

                switch (optionName)
                {
                    case "-s":
                    case "--solution-path":
                        options.SolutionFilePath = optionValue;
                        break;
                    case "-c":
                    case "--config":
                        options.ConfigFilePath = optionValue;
                        break;
                    default:
                        return CliParseResult.Error($"Unknown option '{optionName}'.");
                }

                index++;
            }

            return string.IsNullOrWhiteSpace(options.SolutionFilePath)
                ? CliParseResult.Error("Missing required option '-s|--solution-path'.")
                : CliParseResult.Success(options);
        }

        private static string GetOptionValue(IReadOnlyList<string> args, ref int index)
        {
            if (index + 1 >= args.Count || IsOption(args[index + 1]))
            {
                return null;
            }

            index++;
            return args[index];
        }

        private static bool IsHelp(string arg)
        {
            return string.Equals(arg, "-h", StringComparison.OrdinalIgnoreCase)
                || string.Equals(arg, "--help", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsOption(string arg)
        {
            return arg.StartsWith("-", StringComparison.Ordinal);
        }

        private static void PrintHelp()
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("  detect-test-smells -s <solution-or-project-path> [-c <config-path>]");
            Console.WriteLine("  detect-test-smells detect-test-smells -s <solution-or-project-path> [-c <config-path>]");
            Console.WriteLine();
            Console.WriteLine("Options:");
            Console.WriteLine("  -s, --solution-path <path>  Solution or project file path. Required.");
            Console.WriteLine("  -c, --config <path>         Config file path.");
            Console.WriteLine("  -h, --help                  Show help.");
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="dts">CLI options parsed from the command line</param>
        private static async Task RunXNose(DetectTestSmellsOptions dts)
        {
            var analyzer = new XNoseNextAnalyzer();
            var service = new SmellFindingsService(analyzer);
            
            var solutionParentDir = Path.GetDirectoryName(dts.SolutionFilePath) ?? "";
            var filePath = Path.Combine(solutionParentDir, "xnose-next-report.json");

            var reporter = new JsonFileSmellFindingsReporter(filePath);
            await service.CollectAndReportAsync(dts.SolutionFilePath, reporter);
        }

        private sealed class CliParseResult
        {
            private CliParseResult(DetectTestSmellsOptions options, string errorMessage, bool showHelp)
            {
                Options = options;
                ErrorMessage = errorMessage;
                ShowHelp = showHelp;
            }

            public DetectTestSmellsOptions Options { get; }

            public string ErrorMessage { get; }

            public bool ShowHelp { get; }

            public static CliParseResult Success(DetectTestSmellsOptions options)
            {
                return new CliParseResult(options, null, false);
            }

            public static CliParseResult Error(string errorMessage)
            {
                return new CliParseResult(new DetectTestSmellsOptions(), errorMessage, false);
            }

            public static CliParseResult Help()
            {
                return new CliParseResult(new DetectTestSmellsOptions(), null, true);
            }
        }
    }
}
