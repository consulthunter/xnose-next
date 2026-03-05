
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CommandLine;
using XNoseNext.Core;
using XNoseNext.Core.Reporters;
using XNoseNext.Tool.CLIOptions;

namespace XNoseNext.Tool
{
    public static class Program
    {
        /// <summary>
        ///     Main
        /// </summary>
        /// <param name="args">Arguments passed from the CLI</param>
        public static async Task Main(string[] args)
        {
            var types = LoadVerbs();

            await Parser.Default.ParseArguments(args, types)
                .WithParsedAsync(Run);
        }

        /// <summary>
        ///     Gets the commandline verbs defined for the program.
        /// </summary>
        /// <returns>Array of commandline objects</returns>
        private static Type[] LoadVerbs()
        {
            return Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.GetCustomAttribute<VerbAttribute>() != null).ToArray();
        }


        private static async Task Run(object obj)
        {
            switch (obj)
            {
                case DetectTestSmellsOptions dts:
                    await RunXNose(dts);
                    break;
            }
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="dts">CLI options parsed by CommandLine</param>
        private static async Task RunXNose(DetectTestSmellsOptions dts)
        {
            var analyzer = new XNoseNextAnalyzer();
            var service = new SmellFindingsService(analyzer);
            
            var solutionParentDir = Path.GetDirectoryName(dts.SolutionFilePath) ?? "";
            var filePath = Path.Combine(solutionParentDir, "xnose-next-report.json");

            var reporter = new JsonFileSmellFindingsReporter(filePath);
            await service.CollectAndReportAsync(dts.SolutionFilePath, reporter);
        }
    }
}
