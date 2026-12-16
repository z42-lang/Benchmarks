# 语言适配器接口（设计）

- probe(target) 返回工具链版本、引擎、特性、可用计量接口与限制。
- build(revision, variant, target) 在计时外构建，返回产物、摘要和完整命令。解释器返回锁定的环境和源码摘要。
- launchSpec(artifact, case) 返回参数数组与环境变量，由目标后端启动。构建失败要保留诊断，不能降级为另一种执行模式。

主控及所有适配器统一在 tools/bench 中使用 z42 实现。主控 SDK 与被测 SDK 独立锁定。包括 z42 自身在内的每个候选都使用独立进程。
