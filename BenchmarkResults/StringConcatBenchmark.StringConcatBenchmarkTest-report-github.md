```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6456/22H2/2022Update)
12th Gen Intel Core i5-12450H 2.50GHz, 1 CPU, 12 logical and 8 physical cores
.NET SDK 9.0.200
  [Host]     : .NET 8.0.20 (8.0.20, 8.0.2025.41914), X64 RyuJIT x86-64-v3
  Job-JYXUWV : .NET 8.0.20 (8.0.20, 8.0.2025.41914), X64 RyuJIT x86-64-v3

Runtime=.NET 8.0  IterationCount=15  LaunchCount=1  
WarmupCount=5  

```
| Method         | Mean         | Error      | StdDev     | Ratio | RatioSD | Gen0       | Gen1       | Allocated    | Alloc Ratio |
|--------------- |-------------:|-----------:|-----------:|------:|--------:|-----------:|-----------:|-------------:|------------:|
| StringAddition | 18,950.73 μs | 539.496 μs | 504.645 μs | 1.001 |    0.04 | 60187.5000 | 10812.5000 | 370543.41 KB |       1.000 |
| StringBuilder  |     35.28 μs |   0.711 μs |   0.665 μs | 0.002 |    0.00 |    25.2686 |     6.2866 |    155.69 KB |       0.000 |
