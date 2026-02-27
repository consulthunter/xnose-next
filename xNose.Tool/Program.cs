
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CommandLine;
using xNose.Tool.CLIOptions;
using xNose.Core;

namespace xNose.Tool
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
        /// <param name="testOptions">CLI options parsed by CommandLine</param>
        private static async Task RunXNose(DetectTestSmellsOptions dts)
        {
            var xnose = new xNoseAnalyzer(dts.SolutionFilePath);
            await xnose.AnalyzeAsync();
        }
    }
}
