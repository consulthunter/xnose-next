using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace XNoseNext.Tool.Test;

public class ProgramTests
{
    [Fact]
    public async Task MainReturnsZeroAndPrintsHelpForHelpOption()
    {
        var result = await RunProgramAsync("--help");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Usage:", result.StandardOutput);
        Assert.Contains("--solution-path", result.StandardOutput);
        Assert.Equal(string.Empty, result.StandardError);
    }

    [Fact]
    public async Task MainReturnsNonZeroAndPrintsHelpWhenCommandIsMissing()
    {
        var result = await RunProgramAsync();

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Missing command.", result.StandardError);
        Assert.Contains("Usage:", result.StandardOutput);
    }

    [Fact]
    public async Task MainReturnsNonZeroAndPrintsErrorForUnknownOption()
    {
        var result = await RunProgramAsync("--unknown", "value");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Unknown option '--unknown'.", result.StandardError);
        Assert.Contains("Usage:", result.StandardOutput);
    }

    [Fact]
    public async Task MainAcceptsVerbButRequiresSolutionPath()
    {
        var result = await RunProgramAsync("detect-test-smells");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Missing required option '-s|--solution-path'.", result.StandardError);
        Assert.Contains("Usage:", result.StandardOutput);
    }

    private static async Task<ProgramResult> RunProgramAsync(params string[] args)
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        using var standardOutput = new StringWriter();
        using var standardError = new StringWriter();

        try
        {
            Console.SetOut(standardOutput);
            Console.SetError(standardError);

            var exitCode = await XNoseNext.Tool.Program.Main(args);

            return new ProgramResult(
                exitCode,
                standardOutput.ToString(),
                standardError.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    private sealed record ProgramResult(
        int ExitCode,
        string StandardOutput,
        string StandardError);
}
