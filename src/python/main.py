import json
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from cases.basic.int_sum import int_sum


def cpu_ticks():
    fields = Path("/proc/self/stat").read_text().rsplit(")", 1)[1].split()
    return int(fields[11]) + int(fields[12])


def main():
    values = json.loads(Path(sys.argv[1]).read_bytes())
    loops, warmup = map(int, sys.argv[2:])
    checksum = 0
    for _ in range(warmup):
        checksum += int_sum(values)
    before = cpu_ticks()
    start = time.perf_counter_ns()
    for _ in range(loops):
        checksum += int_sum(values)
    elapsed = time.perf_counter_ns() - start
    cpu = cpu_ticks() - before
    status = Path("/proc/self/status").read_text().splitlines()
    peak = next(line for line in status if line.startswith("VmHWM:"))
    print(json.dumps(dict(checksum=checksum, ops=len(values) * loops,
                          wall_ns=elapsed, cpu_ticks=cpu, peak_rss_bytes=int(peak.split()[1]) * 1024)))


if __name__ == "__main__":
    main()
