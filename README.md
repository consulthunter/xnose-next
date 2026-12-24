# xnose-next: xNose (Updated)

xNose is a Test Smell Detector for C#.

This is a private clone of the original [xNose](https://github.com/tonoy30/xNose/tree/main) project.

This project is intended to be an extension of the original work and to be actively maintained.

This is a __WIP__.

Current Updates:
- Added support for C# 10.0
- Updated dependencies

Planned Updates:
- Make tool publishable as a dotnet tool
- Make tool available as a nuget package
- Research on other test smells
- Add support for other test frameworks
- More testing

__Citation__:
>P. P. Paul et al., "xNose: A Test Smell Detector for C#," in 2024 IEEE/ACM 46th International Conference on Software Engineering: Companion Proceedings (ICSE-Companion), Lisbon, Portugal, 2024, pp. 370-371, doi: 10.1145/3639478.3643116.
url: https://doi.ieeecomputersociety.org/10.1145/3639478.3643116


This tool can detect test smells written with xUnit package in C# projects.
Currently, we support the following test smells:
1. Assertion Roulette Test Smell
2. Conditional Test Smell
3. Constructor Initialization Test Smell
4. Duplicate Assert Test Smell
5. Empty Test Smell
6. Eager Test Smell
7. Ignored Test Smell
8. Lack of Cohesion Smell
9. Magic Number Test Smell
10. Obscure In-Line Setup Test Smell
11. Redundant Assertion Test Smell
12. Redundant Print Smell
13. Sleepy Test Smell
14. Sensitive Equality Test Smell
15. Unknown Test Smell
16. Equal in Assert Test Smell (C# specific)
17. Bool in Assert Equal Test Smell (C# specific)
18. Cyclomatic Complexity Test Smell (C# specific)

## Setup
To run this tool you have to download this repository in your local device.
Then follow the steps to run it with command line(CMD).
> ** Prerequisite: You have already installed C# environment in your pc and it's already associated with your command line. **

1. Go to the xNose directory
2. Open terminal and type the following command

> ``dotnet run --project xNose.Tool/xNose.Tool.csproj detect-test-smells -s "<solution_path>"``

Here the `solution_path` is the path to your C# project solution file.

This will generate a `JSON` file of the given project to the root path of that project. This `JSON` file will have the info about test smells of the given project.

Otherwise, you can run the `XNoseNext.slnx` file with your visual studio. You have to provide the solution path of the desired project in the argument section.

## Library Usage

Reference `XNoseNext.Core` and call the public detector with either a solution path or a project path:

```csharp
using XNoseNext.Core;

var detector = new TestSmellDetector();
var result = await detector.AnalyzeAsync(@"C:\repo\Sample.sln");

foreach (var finding in result.Findings)
{
    Console.WriteLine($"{finding.SmellId}: {finding.FileLocation.FilePath}:{finding.FileLocation.Line}");
    Console.WriteLine(finding.TestMethod?.MethodName);
}
```

The returned `TestSmellAnalysisResult` is the stable domain model. Each `TestSmellFinding` includes:

- `SmellId`, a stable machine-readable smell identifier.
- `SmellName`, a display name.
- `ProjectName` and `ProjectPath`.
- `FileLocation`, with file path, line, and column.
- `TestMethod`, with containing type, method name, and method location when the smell belongs to a test method.
 
## JSON File Format

```
[
    {
        "Class_Name": ***,
        "Message": <if Lack of Cohesion present for this class>,
        "Methods": [
            {
                "Name":***,
                "Body":***,
                "Smells":[]
            },
            ...
        ]
    },
    ...
]
```
