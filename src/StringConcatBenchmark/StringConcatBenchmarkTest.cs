using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace StringConcatBenchmark;

[MemoryDiagnoser]
[SimpleJob(
    RuntimeMoniker.Net80,
    warmupCount: 5,
    iterationCount: 15,
    launchCount: 1,
    baseline: true)]
[HtmlExporter]
public class StringConcatBenchmarkTest
{
    private const int Iterations = 10_000;

    [Benchmark(Baseline = true)]
    public string StringAddition()
    {
        var s = "";
        for (var i = 0; i < Iterations; i++)
        {
            s += i;
        }

        return s;
    }

    [Benchmark]
    public string StringBuilder()
    {
        var sb = new StringBuilder();
        for (var i = 0; i < Iterations; i++)
        {
            sb.Append(i);
        }

        return sb.ToString();
    }
}