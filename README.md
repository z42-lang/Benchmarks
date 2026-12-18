# z42 Benchmarks

在相同输入和工作量下，对比 Z42 解释执行、Z42 JIT、C# 和 Python 的耗时与峰值内存。

**[查看最新对比](https://z42-lang.github.io/benchmarks/report.html)** · [Z42 版本趋势](https://z42-lang.github.io/benchmarks/history.html) · [运行稳定性](https://z42-lang.github.io/benchmarks/stability.html) · [CI 记录](https://github.com/z42-lang/benchmarks/actions/workflows/benchmarks.yml)

报告默认以 Python 为 1，数值越小越好。可切换到 C#，按领域筛选，点击用例名查看实测值。比较不同版本时请注意 CPU 型号。

## 本地运行

在 Linux x64 安装 [Z42 nightly SDK](https://github.com/z42-lang/z42/releases/tag/nightly)，然后在仓库根目录运行以下命令。

```sh
z42 run tools/bench -- cases
z42 run tools/bench -- prepare-ci
z42 run tools/bench -- smoke language.virtual_call
```

打开输出目录中的 `report.html`。省略用例 ID 可跑全部用例。要复现 CI 的多轮测试，运行 `z42 run tools/bench -- ci`。

## 开发

[新增用例](src/README.md#新增用例) · [工具与复测](tools/bench/README.md) · [测量协议](docs/architecture.md) · [覆盖计划](docs/coverage.md) · [平台接入](docs/platforms.md)
