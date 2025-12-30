using BenchmarkDotNet.Running;
using StringConcatBenchmark;

namespace BenchmarkRunnerApp;

public class Program
{
    public static void Main(string[] args)
    {
        var summary = BenchmarkRunner.Run<StringConcatBenchmarkTest>();
    }
}