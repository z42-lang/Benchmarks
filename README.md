# z42 Benchmarks

在相同工作量下，分别回答两个问题：z42 相对 C# 和 Python 消耗多少 CPU 时间？需要多少内存？首期目标为桌面端 z42 SDK、.NET 11（C#）与 CPython，后续扩展到移动端、嵌入式 Linux、RTOS 和裸机。

当前是架构与规格阶段。仓库提供覆盖清单、四个示范用例、平台配置和离线检查工具。尚无可运行的语言实现、性能采样或排名。

## 从这里开始

- [端到端运行流程](docs/pipeline.md) 说明 z42 主控如何准备版本、构建打包、执行测试并上传结构化结果。
- [架构与测量协议](docs/architecture.md) 说明如何判断两份实现可比、如何采集及解读结果。
- [覆盖计划](docs/coverage.md) 列出基础操作、语法机制、标准库和算法的拆分方式。
- [示例规格](assets/spec/cases/algorithm/binary_search.json) 规定输入、执行步骤、计量单位和预期输出。

仓库工具统一使用 z42。在仓库根目录使用 z42 SDK 0.9.0 运行以下命令。

```sh
z42 run tools/bench -- check
z42 run tools/bench -- check --gaps
```

第二条命令逐项列出尚未关联规格的参考页。关联页数只表示设计进度。

使用 `z42 run tools/bench -- list` 列出版本，使用 `z42 run tools/bench -- fetch cpython-3.14.11` 下载并校验指定版本。当前下载清单适用于 Linux x64。详见[版本管理与嵌入设计](docs/toolchains.md)和[工具使用与 SDK 反馈](tools/bench/README.md)。

## 目录约定

```text
assets/                      各语言共享的测试资源
  spec/                      检查器读取的测试规格
    reference.txt            z42 语言和标准库文档索引快照
    cases/<领域>/<名称>.json 跨语言用例定义与校验向量
  datasets/                  可复用的输入数据、预期输出和数据集清单
docs/                        架构、测量口径与实施顺序
implementations/
  z42/                       z42 工程
  csharp/                    .NET 工程
  python/                    CPython 包
profiles/                    目标配置、采样策略和工具链版本锁文件
tools/
  bench/                     z42 命令行工具、规格检查、版本管理和测试调度设计
  repros/                    SDK 问题的最小复现
artifacts/                   本地生成，忽略提交
  toolchains/                SDK 和运行时的下载包及解压目录
  datasets/                  本地下载或生成的大型测试数据
  <run-id>/                  测试环境、原始样本与报告
```

共享输入和预期输出按[数据集约定](assets/datasets/README.md)维护，各语言读取同一份数据。

新增用例时先冻结规格和答案，再按相同相对路径补齐三种实现。新增语言只增加工程和适配器，新增设备只增加目标后端和配置。用例 ID 不含语言、执行引擎或平台名。
