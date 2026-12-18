# z42 Benchmarks

在相同工作量下，分别回答两个问题：z42 相对 C# 和 Python 消耗多少 CPU 时间？需要多少内存？首期目标为桌面端 z42 SDK、.NET 11（C#）与 CPython，后续扩展到移动端、嵌入式 Linux、RTOS 和裸机。

Linux x64 已支持三种语言、十个用例的冒烟测试和离线报告重建。默认分别测量 z42 解释执行、z42 JIT、C# 和 Python，提交检查使用四轮中位数，正式统计检验和排名仍在规划中。

## 按提交查看结果

[平台首页](https://z42-lang.github.io/benchmarks/) · [多平台设计与接入](docs/platforms.md)

[当前对比](https://z42-lang.github.io/benchmarks/report.html) · [Z42 版本趋势](https://z42-lang.github.io/benchmarks/history.html) · [运行稳定性](https://z42-lang.github.io/benchmarks/stability.html)

版本趋势每个 SDK 保留一组中位数，只展示解释执行和可用的 JIT。按测试时间排列，每个点可查看日期、摘要与 CPU。不同机型之间断线，不能据此判断优化收益。运行稳定性单独展示当前 SDK 的各轮波动。

[打开 Benchmarks 工作流](https://github.com/z42-lang/benchmarks/actions/workflows/benchmarks.yml) · [查看 main 提交记录](https://github.com/z42-lang/benchmarks/actions/workflows/benchmarks.yml?query=branch%3Amain)

1. 在提交或 PR 的 Checks 里打开 **Benchmarks → benchmark**，进入该次运行的 **Summary**，直接查看全部用例的对比表。报告顶部列出 Z42 构建、C# 使用的 .NET 运行时与 SDK、CPython 版本，以及 benchmarks 提交号。
2. 在 **Artifacts** 下载对应的 `benchmarks-<SHA>`，解压后打开 `report.html`，点击“Z42 版本趋势”或“运行稳定性”。下载需要登录 GitHub，报告包保留 30 天。
3. 在本地复现，可用 [z42 最新 nightly Linux x64](https://github.com/z42-lang/z42/releases/tag/nightly) 执行以下命令。输出位于 `artifacts/commit/`。

```sh
z42 run tools/bench -- prepare-ci
z42 run tools/bench -- ci
```

报告默认以 Python 为基准。各配置的实测值和相对值并列显示，切换到 C# 后会同步更新。无 JIT 的目标只测 z42 解释执行与两种对照语言。CI 按配置数量轮换执行顺序，分别取 CPU、墙钟时间和峰值内存的中位数。共享主机可能不同，跨提交波动需在固定机器复测。GitHub 仓库文件页显示 HTML 源码，启用 [自动发布](tools/bench/README.md#提交报告与自动发布) 后，main 测试通过即可在线查看 [最新交互报告](https://z42-lang.github.io/benchmarks/report.html)。

## 查看对比结果

打开运行目录下的 `report.html`。报告可离线使用，支持切换 CPU 时间与墙钟时间、选择 C# 或 Python 作为基准。展开每项的“原始读数”即可核对操作数、时钟刻度和输入摘要。

![Linux x64 单轮冒烟测试示例，左侧是每次操作的 CPU 时间，右侧是进程峰值内存](docs/report-preview.png)

图中整数求和的 CPU 时间以 Python 为 1。z42 解释执行为 2.67，表示消耗了 Python 的 2.67 倍 CPU 时间。z42 JIT 为 0.19，表示约为 Python 的 19%。基准实测为 0 时，其他行保留实测值并标记“原值”。各指标单独缩放，单轮数据仅供验证。

| 文件 | 适用场景 |
|---|---|
| `report.html` | 本地交互查看、单文件分享 |
| `report.md` | 在 PR 中粘贴双基线对比表和原始读数 |
| `summary.json` | CI 或后续趋势分析读取数值，CPU 精度不足时保留原始刻度和空值 |

## 本地同机复测

按开始时间从早到晚传入至少两个运行目录名，第一项为基线。下例中的占位符替换为 `smoke` 输出的目录名，省略 `artifacts/` 和结尾斜线。

```sh
z42 run tools/bench -- history smoke-<首次UUID> smoke-<第二次UUID> smoke-<最近UUID>
```

打开命令输出的 `artifacts/history-<摘要>/history.html`。切换语言可查看每个用例的 CPU、墙钟耗时和峰值内存。展开基线可查看各次读数，页尾可核对时间、版本和运行 ID。同目录还有 `history.md` 与 `history.json`。

![同一台 Linux x64 主机的五次同版本复测](docs/history-preview.png)

上图使用相同版本的五次实测。二分查找的第三次 CPU 读数升至 61.99 ns/次，随后回落。仅比较首尾不能说明版本回归。比较新版时，保持用例、工作量和环境不变，只切换待评估的工具链，再分别采样。[可比条件和缺测处理](tools/bench/README.md#历史对比)适用于新增环境记录后的归档。

## 从这里开始

- [端到端运行流程](docs/pipeline.md) 说明 z42 主控如何准备版本、构建打包、执行测试并上传结构化结果。
- [架构与测量协议](docs/architecture.md) 说明如何判断两份实现可比、如何采集及解读结果。
- [覆盖计划](docs/coverage.md) 列出基础操作、语法机制、标准库和算法的拆分方式。
- [示例规格](src/assets/spec/cases/algorithm/binary_search.json) 规定输入、执行步骤、计量单位和预期输出。

仓库工具统一使用 z42。在仓库根目录使用 最新 z42 nightly SDK 运行以下命令。

```sh
z42 run tools/bench -- check
z42 run tools/bench -- check --gaps
```

第二条命令逐项列出尚未关联规格的参考页。关联页数只表示设计进度。

使用 `z42 run tools/bench -- list` 列出版本，使用 `z42 run tools/bench -- fetch cpython-3.14.11` 下载并校验指定版本。当前下载清单适用于 Linux x64。详见[版本管理与嵌入设计](docs/toolchains.md)和[工具使用与 SDK 反馈](tools/bench/README.md)。

## 运行桌面冒烟测试

在 Linux x64 仓库根目录准备 [smoke 配置](profiles/linux-x64.smoke.json) 指定的四个包。需有 z42 SDK、tar、uname、getconf 和可读的 procfs。下载还需 curl。已准备好的包可以跳过 fetch。

```sh
z42 run tools/bench -- fetch z42-nightly
z42 run tools/bench -- fetch dotnet-sdk-11.0.101
z42 run tools/bench -- fetch dotnet-runtime-11.0.1
z42 run tools/bench -- fetch cpython-3.14.11
z42 run tools/bench -- smoke
```

默认一次构建，运行下表全部用例。也可用 `z42 run tools/bench -- smoke algorithm.binary_search` 只运行指定 ID。

| 用例 ID | 测试行为 | 逻辑操作单位 |
|---|---|---|
| `basic.int_sum` | 顺序整数求和 | 元素 |
| `language.virtual_call` | 两个子类实例的虚方法分派 | 调用 |
| `stdlib.list_append` | 从空列表逐项追加，包含扩容 | 追加 |
| `algorithm.binary_search` | 手写二分查找第一个不小于目标的位置 | 查询 |
| `basic.positive_sum` | 正数分支求和 | 元素 |
| `basic.field_sum` | 对象字段求和 | 元素 |
| `basic.prefix_sum` | 前缀和写入 | 元素 |
| `language.direct_call` | 普通函数调用 | 调用 |
| `stdlib.list_index` | 列表索引求和 | 元素 |
| `algorithm.insertion_sort` | 插入排序 | 元素 |

每次 `prepare-ci` 或 `fetch z42-nightly` 解析最新发布并校验摘要。后续 `smoke` 和 `ci` 复用本次准备的版本，详见[工具链说明](docs/toolchains.md)。

运行成功后查看 `artifacts/smoke-<UUID>/report.html`。用 `z42 run tools/bench -- report smoke-<UUID>` 从原始记录重建报告，参数为运行目录名。详见[采样范围与精度](tools/bench/README.md)。

## 目录约定

```text
src/                         基准用例与语言工程
  assets/
    spec/                    用例定义、校验向量和参考清单
    datasets/                跨语言共享输入、预期输出和数据集清单
  z42/                       z42 工程
  csharp/                    .NET 工程
  python/                    CPython 包
docs/                        架构、测量口径与实施顺序
profiles/                    目标配置、采样策略和工具链版本锁文件
tools/
  bench/                     z42 命令行工具、规格检查、版本管理和测试调度
  repros/                    SDK 问题的最小复现
artifacts/                   本地生成，忽略提交
  toolchains/                SDK 和运行时的下载包及解压目录
  datasets/                  本地下载或生成的大型测试数据
  <run-id>/                  测试环境、原始样本与报告
```

共享输入和预期输出按[数据集约定](src/assets/datasets/README.md)维护，各语言读取同一份数据。

新增用例时先冻结规格和答案，再按相同相对路径补齐三种实现。新增语言只增加工程和适配器，新增设备只增加目标后端和配置。用例 ID 不含语言、执行引擎或平台名。
