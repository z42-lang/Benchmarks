"""CPython entry point embedded by Pyodide. Use the desktop case registry."""
import json
import sys
import sysconfig
import time

if sysconfig.get_config_var("Py_DEBUG"):
    raise RuntimeError("Debug CPython is not a benchmark runtime")

sys.path.insert(0, "/bench")
from registry import CASES


def measure(case, data, loops, warmup):
    workload = CASES[case](json.loads(data))
    checksum = workload.run_batch(warmup)
    start = time.perf_counter_ns()
    checksum += workload.run_batch(loops)
    elapsed = time.perf_counter_ns() - start
    return json.dumps(dict(checksum=checksum, output=workload.output,
                           ops=workload.size * loops, wall_ns=elapsed))
