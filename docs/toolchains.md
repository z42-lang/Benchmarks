# 多版本工具链与嵌入

## 版本分离

主控 SDK、候选构建器与候选运行时是三个独立角色。默认使用最新 nightly。CI 主控和候选共享一次解析出的 SDK。所有仓库工具，包括数据生成、版本管理、调度、指标、报告、平台后端和复现程序，均使用 z42 开发。C# 和 Python 代码仅放在对应的被测工程中。

[Linux x64 锁文件](../profiles/linux-x64.lock.json) 每项记录唯一 ID、URL、SHA-256 或 SHA-512、相对入口、版本探测参数、预期输出和可选的嵌入库路径。以下为实际验证的首批版本，可按同一结构添加更多版本。

| 包 | 版本来源 | 角色 |
|---|---|---|
| z42 SDK nightly | [官方 nightly 和 GitHub 资产摘要](https://github.com/z42-lang/z42/releases/tag/nightly) | CI 主控、候选编译器、VM 与 libz42 |
| .NET SDK 11.0.101 | [微软发布清单](https://builds.dotnet.microsoft.com/dotnet/release-metadata/11.0/releases.json) | C# 构建器 |
| .NET Runtime 11.0.1 | 同一清单中的 runtime 包 | 独立启动 dotnet 与 hostfxr |
| CPython 3.13.18、3.14.11 | [Astral 预构建发行包](https://github.com/astral-sh/python-build-standalone/releases/tag/20261215) | 分别提供解释器、标准库和 libpython |

CPython 使用第三方可搬移构建，报告保留发行来源、构建标志与 ABI。默认不加入系统 PATH。添加版本时核对发布方摘要与目标架构，再审查锁文件差异。nightly 地址会滚动。，摘要变化时拒绝安装。应留存旧包，或将 URL 指向相同摘要的不可变镜像。不能用同名新包覆盖历史版本。

## 产物目录

| 仓库相对路径 | 用途 |
|---|---|
| `artifacts/toolchains/<摘要>/` | Z42 SDK、Z42 Wasm 运行时、.NET SDK 与运行时、桌面 CPython。CI 的引导和被测程序共用同一份 Z42 SDK |
| `artifacts/dependencies/` | dotnet 的 NuGet 缓存、npm 下载缓存、浏览器宿主的锁定依赖及资源清单 |
| `artifacts/build/` | CI 控制器与被测程序的 Z42 Release 字节码，C# 桌面构建与 browser-wasm 发布目录。不同目标分别存放中间文件 |
| `artifacts/runs/browser-wasm/` | 浏览器批量请求。发布报告仍写入 `artifacts/browser-wasm/` |

Node.js、Chromium 和本地引导用的 z42 由宿主提供。Pyodide 的 CPython Wasm 随 npm 依赖安装，.NET Wasm 运行时经 NuGet 还原后随 C# 工程发布。

## 已实现的准备流程

每次 `prepare-ci` 或 `fetch z42-nightly` 通过官方 nightly 的 Linux x64 资产解析 SHA-256。CI 引导步骤将本次校验值传给 z42，避免重新解析时发布物已更新。下载、解压和版本探测成功后原子写入 `artifacts/toolchains/nightly.json`。每轮按此摘要定位 SDK，版本显示在报告中，`summary.json` 记录 `z42_sha256`。本地复测可从缓存复用同一构建。缺少摘要或校验失败时停止，不回退到稳定版。

list、fetch 和 probe 在访问安装目录前统一校验锁文件，包括包名唯一性、HTTPS 地址、相对路径和摘要格式。

1. 在仓库根目录执行 `z42 run tools/bench --release -- list`，然后对所选 ID 分别执行 `z42 run tools/bench --release -- fetch <id>`。例如先后下载 cpython-3.13.18 和 cpython-3.14.11 即可并存。
2. 下载至 artifacts/toolchains/<摘要>.tar.gz.part，校验后改名为 .tar.gz。已有归档会重新校验，也可按同一命名预置离线包。解压至同级 .staging，完成后移至摘要目录，再调用指定入口核对版本并检查库路径。对同一摘要串行操作，中断后检查并移走遗留的 .staging 再重试。
3. 用 `z42 run tools/bench --release -- probe dotnet-runtime-11.0.1` 单独验证某个包，无需安装其余版本。下载全部条目后可运行 `z42 run tools/bench --release -- probe`。该命令检查入口版本和文件存在性，不重新校验安装目录内容。缓存限可信本机使用。下载与探测均不计入基准成绩。

## 桌面原生嵌入协议（待实现）

浏览器已通过 [Pyodide 嵌入 CPython](platforms.md)，与下述桌面原生接口独立。

**进程模式**先建立基线。主控用指定的绝对路径启动每个版本，隔离工作目录、环境和依赖。C# 使用锁定 SDK 构建，再用锁定运行时启动 DLL，禁止自动向其他版本滚动。Python 使用隔离模式并记录 sys.version、sys.prefix。z42 记录实际 VM 引擎。每次运行归档构建器和运行时两个 ID 及摘要。

**嵌入模式**由每个独立的 z42 工作进程只加载一个版本，使用 z42 原生互操作调用目标的宿主接口。禁止把多个版本加载到主控地址空间。每轮退出进程回收全局状态。若当前 SDK 无法表达某个 ABI，先保留最小复现并标记 unsupported。

| 目标 | 入口与验收 |
|---|---|
| z42 | 按 [C ABI](https://z42-lang.github.io/z42/reference/embedding/c-abi.html) 核对符号、创建 VM、加载包和依赖、调用并销毁。检查与宿主自身的 libz42 符号冲突 |
| C# | 加载指定 hostfxr，使用 runtimeconfig 初始化，获取加载程序集与函数指针的委托，调用固定签名的被测入口，核对实际加载的 CoreCLR 版本 |
| CPython | 加载对应小版本的 libpython，按对应 ABI 配置 PyConfig、标准库根和隔离环境。初始化后核对版本，管理 GIL、引用计数与异常，完成后清理 |

验收顺序为库文件、动态加载、符号解析、初始化、版本回读、固定向量往返、连续调用与退出。当前仅验证库文件和独立命令行版本。每次跨语言调用提交整批工作，另测空调用、编组、初始化和宿主空载。报告分开列出内核、端到端和含宿主的峰值内存。进程与嵌入模式不混排。

## 后续平台

按 OS、架构和 ABI 分锁文件。Windows、macOS 分别处理 DLL、dylib 与系统签名，Linux 区分 glibc 和 musl。嵌入式 Linux 区分构建主机和目标包。裸机及 RTOS 需要板级静态库、链接脚本和固件，主机下载交叉工具链并记录固件摘要。板上无动态加载时仅测试可链接的运行时。
