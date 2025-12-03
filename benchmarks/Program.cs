using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using DapperIdentity.Benchmarks;

// Run benchmarks
var config = DefaultConfig.Instance
    .WithOptions(ConfigOptions.DisableOptimizationsValidator);

BenchmarkRunner.Run<IdentityBenchmarks>(config);
