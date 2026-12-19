# 多平台报告与发布

[平台首页](https://z42-lang.github.io/benchmarks/)汇总同一 Git 提交的 Linux x64 和 Browser WebAssembly 报告。CI 串行运行两个平台，全部校验通过才部署一次。任一平台失败都保留上次发布。各平台分别比较，不合并样本或计算跨平台排名。

## 平台与产物

[目标注册表](../profiles/targets.json)记录稳定 ID、运行方式、计量口径和报告类型。每个目标的文件位于 `platforms/<id>/`。站点根目录的 `index.html` 和 `platforms.json` 是平台索引，原 Linux 报告直链继续有效。

| 目标 | 运行时 | 指标与产物 |
|---|---|---|
| linux-x64 | Z42 解释与 JIT、.NET、CPython 独立进程 | CPU、墙钟、峰值 RSS，提供 HTML、JSON、Markdown、Z42 历史和稳定性 |
| browser-wasm | Chromium 内的 Z42 解释器、.NET Wasm、Pyodide 嵌入 CPython | 墙钟 ns/操作，提供 report.html 和含各轮原值的 summary.json |

浏览器无法可靠分离进程 CPU 和峰值内存。Wasm 线性内存容量也不能当作 RSS。两个平台共用概览、基准切换、用例卡片和原始读数。浏览器概览并排列出三种语言的墙钟时间比值，展开卡片可查每轮总耗时。浏览器暂不提供历史和稳定性页。

## 本地复现

准备与 nightly 同一发布的 Linux x64 SDK、Node.js 22 或更新版本、npm、Chromium、jq 和 curl。所有命令从仓库根目录执行。CI 从一次发布查询中锁定 SDK、Wasm 归档摘要及 Z42 提交。手动运行时也请保持这三个值一致。

```sh
z42 run tools/bench --release -- prepare-ci
export CHROME_BIN=$(command -v chromium)
release=$(curl -fsSL https://api.github.com/repos/z42-lang/z42/releases/tags/nightly)
export Z42_COMMIT=$(echo "$release" | jq -er '.body | capture("commit `(?<rev>[0-9a-f]{7,40})`").rev')
export Z42_WASM_SHA256=$(echo "$release" | jq -er '.assets[] | select(.name=="z42-runtime-nightly-browser-wasm.tar.gz") | .digest | sub("^sha256:";"")')
z42 run tools/bench --release --no-build -- browser
z42 run tools/bench --release --no-build -- ci
z42 run tools/bench --release --no-build -- site commit browser-wasm
```

执行 `browser` 时，Z42 自动在 `artifacts/dependencies/browser/` 下按锁文件安装 Pyodide 和 Playwright。仅验证浏览器时，运行到 `browser` 即可。浏览器报告写入 `artifacts/browser-wasm/`。合并站点输出到全新的 `artifacts/site-<完整 SHA>/`，离线查看请保留目录层次。只发布 Linux 时可运行 `site commit`。

## 执行与计量

- [共享用例清单](../profiles/cases.json)定义用例、元素数、预热和基准迭代数。[CasePlan](../tools/bench/src/CasePlan.z42)统一构造向量、正式输入、摘要与答案。[浏览器配置](../profiles/browser-wasm.json)按比例缩短正式批次，三种语言共用同一工作量。二分查找与字典查表使用更长批次以降低时钟量化误差。
- [Z42 控制器](../tools/bench/src/browser/)负责构建、顺序调度、校验和报告。先通过全部正确性向量，再轮换三次，每轮轮换起始语言。每种语言每轮启动独立无头 Chromium，仅允许从内存路由加载本地文件。启动、加载、解析、预热和输出序列化均在计时外。
- [浏览器宿主](../tools/bench/platforms/browser/)通过 Playwright 加载各语言适配器。Z42 使用官方 Release Wasm 和 Release 字节码。由于部分 Wasm 客户端时钟无法测得真实耗时，宿主在同步起止标记处读取 performance.now，包含两次标记间的少量调用开销。.NET 11 使用 Release 发布与 Stopwatch，未启用 AOT。Pyodide 加载共享 Python 注册表及用例，在嵌入的非调试 CPython 内使用 perf_counter_ns。
- [Bundle](../tools/bench/src/Bundle.z42)按报告类型校验和发布文件。[Site](../tools/bench/src/Site.z42)核对 HEAD、平台和轮次，生成首页与返回链接。只接受本项目可信任务生成的报告。

## 接入后续平台

1. 增加目标配置、工具链锁和运行后端，先验证正确性、计时边界和采集精度。构建主机与被测设备分别记录。注册新 ID，同时让被测端探测的系统、架构与目标一致。
2. 将 CI 扩展为按目标运行的矩阵。每个任务只上传自己的 `benchmarks-<SHA>-<id>`，按 ID 下载到独立目录。单独的汇总任务从同一工作流运行按计划获取报告，调用一次 `site`，最后只部署一次。禁止各平台分别覆盖 Pages。
3. 汇总前核对计划矩阵。必测目标失败时保留上次成功站点，检查页说明失败原因。可选设备离线或缺少语言时记录 unavailable 或 unsupported，不能拿旧提交补位，也不能按零计算。当前两个目标在同一任务内串行运行。
4. 远程设备未来只回传受校验的结构化样本，使用可信 z42 工具重建公开页面。排除设备序列号、主机路径、凭据和原始日志。每次发布保存脱敏配置摘要、采样器版本、运行时摘要及样本来源供复核。

## 可比性与指标

| 目标 | 时间 | 内存 | 限制 |
|---|---|---|---|
| Linux 桌面、嵌入式 Linux | CPU 刻度与墙钟时间 | 进程 VmHWM | 独立进程和宿主内嵌分组，注明是否含运行时 |
| Windows、macOS、移动端 | 目标进程 CPU 时间与单调时钟 | 对应系统原生峰值或采样值 | 明确 API、单位和采样周期，峰值工作集、RSS 与 footprint 独立标识 |
| RTOS、裸机 | cycles/op，注明频率与计数器回绕 | 栈高水位、堆峰值、静态 RAM 和 Flash 单列 | 区分板型、固件、时钟和缓存配置，禁止换算成桌面 RSS |

跨提交趋势还需匹配目标、设备环境、执行模式、计量版本、用例版本、数据摘要、工作量及采样阶段。共享 CI 的波动仅提示复测。缺少 C# 或 CPython 的板卡可展示 z42 自身历史，MicroPython 单列。新增不同指标或轮数前先扩展报告格式和渲染器，保留旧格式读取测试。详见[计量与统计设计](architecture.md)和[执行管线](pipeline.md)。
