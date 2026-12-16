# 目标后端接口（设计）

- discover() 返回设备身份、系统、CPU、时钟、内存预算和可测指标。
- deploy(artifact) 部署并校验摘要。桌面直接使用本地产物。
- execute(launchSpec, request, timeout) 隔离执行，返回原始结果、资源计数和诊断。
- cleanup() 释放进程或复位设备，失败时也要执行。

桌面使用子进程，嵌入式 Linux 可使用远程代理，RTOS 和裸机使用板级计时器与串口。主机端统一归档，传输时间不计入内核。
