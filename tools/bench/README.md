# bench · z42 仓库工具

在仓库根目录执行。首次需要可用的 [z42 SDK](https://github.com/z42-lang/z42#quick-start)，本次验证使用 Linux x64 的 0.9.0 nightly（2026-12-16）。首次引导由外部 SDK 完成，后续工具代码统一用 z42。运行时包留在本地，不提交二进制。

| 命令（前缀为 `z42 run tools/bench --`） | 作用 |
|---|---|
| check | 离线检查规格、参考页、答案 |
| check --gaps | 同时输出未关联页面 |
| list | 列出 Linux x64 锁定包 |
| fetch 包名 | 按锁文件下载、校验、解压并探测一个版本 |
| probe [包名] | 只探测指定包的版本和库路径。省略包名时检查全部锁定包，首个缺失项会终止检查 |
| smoke | 在 Linux x64 构建并运行三语言整数求和，归档并生成报告 |
| report 运行目录名 | 离线重建 smoke 报告 |

有 HTTPS_PROXY 或 https_proxy 时由 z42 通过 Std.IO.Process 调用系统 curl，否则走 Std.Net.Http。解包调用系统 tar。仓库没有 Python、Shell 或 C# 编写的辅助脚本。当前云环境只实测了代理下载路径。摘要使用 Std.Crypto，整包读入内存，较大 SDK 会占用较多主机内存。下载与校验只在准备阶段执行。

## SDK 使用反馈

在仓库根目录分别运行下列最小复现。它们独立于正常构建。现象仅针对上述 SDK，需结合语言规范判断预期行为。

| 复现命令 | 实测现象 | 工具中的处理 |
|---|---|---|
| `z42 run tools/repros/args.z42 -- check` | 带 string[] 参数的 Main 报 arg-count-mismatch，期望 1 个参数，收到 0 个 | 无参 Main 读取 Environment.GetCommandLineArgs() |
| `z42 run tools/repros/foreach.z42` | 遍历非空 ASCII 字符串，调用循环变量的 ToString() 抛出 NullReferenceException | 对十六进制摘要按索引调用 Substring |

本环境下 HttpClient 直连 GitHub 被拒绝，curl 经代理成功。尚不能据此断定 SDK 网络栈有缺陷。后续用可控代理测试重定向、证书及超时。每次升级主控 SDK 时重跑复现，记录版本、系统、预期、实际、规避方法以及上游问题链接。修复确认后将最小复现转为正常回归测试。

## 语言适配器接口（设计）

- probe(target) 返回工具链版本、引擎、特性、可用计量接口与限制。
- build(revision, variant, target) 在计时外构建，返回产物、摘要和完整命令。解释器返回锁定的环境和源码摘要。
- launchSpec(artifact, case) 返回参数数组与环境变量，由目标后端启动。构建失败要保留诊断，不能降级为另一种执行模式。

主控及所有适配器统一在 tools/bench 中使用 z42 实现。主控 SDK 与被测 SDK 独立锁定。包括 z42 自身在内的每个候选都使用独立进程。

## 目标后端接口（设计）

- discover() 返回设备身份、系统、CPU、时钟、内存预算和可测指标。
- deploy(artifact) 部署并校验摘要。桌面直接使用本地产物。
- execute(launchSpec, request, timeout) 隔离执行，返回原始结果、资源计数和诊断。
- cleanup() 释放进程或复位设备，失败时也要执行。

桌面使用子进程，嵌入式 Linux 可使用远程代理，RTOS 和裸机使用板级计时器与串口。主机端统一归档，传输时间不计入内核。

## Linux x64 冒烟测试

用[仓库根目录的命令](../../README.md)准备锁定版本。主控用候选 SDK 构建 z42 Release 包和 .NET 11 Release DLL，显式指定 CoreCLR 框架版本，CPython 以隔离模式运行源码。三个子进程入口都接收同一 JSON 文件路径、迭代数和预热次数。此最小协议仅用于 basic.int_sum。

1. 三种实现分别执行规格中的全部向量，包括空数组、int32 边界和共享样例。错误答案写入 samples.jsonl 并终止本次运行。
2. 主控生成确定性整数数组，保存输入、SHA-256 和期望值。每个语言分别启动独立进程执行一次计时轮和一次内存轮。两个阶段使用相同工作量。累计校验值包括预热，计时和操作数只包括正式迭代。
3. 计时轮在工作循环前后读取 /proc/self/stat 的用户态和内核态 CPU 刻度，频率由 getconf CLK_TCK 获取。读数包含计时器调用及少量统计开销。少于 10 刻度时只显示原始刻度。墙钟使用各运行时的单调计时器。
4. 内存轮读取 /proc/self/status 的 VmHWM，按 KiB 换算字节。它包含运行时、输入、预热和测量期间的驻留峰值，采样点在结果序列化之前，未覆盖进程退出阶段。
5. 每次运行保存构建日志、输入、manifest.json、samples.jsonl 和 report.md。重建时检查输入摘要、请求 ID、状态、操作数与校验值。只需要 z42 主控和归档，不启动候选。

本轮不做自适应预热、多轮配对或排名。各语言原生数据布局和 JIT 策略可能不同。正式测量仍按[架构草案](../../docs/architecture.md)实施。
