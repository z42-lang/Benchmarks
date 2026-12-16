import json
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from cases.basic.int_sum import int_sum
from cases.algorithm.binary_search import binary_search
from cases.language.virtual_call import receivers, virtual_call
from cases.stdlib.list_append import list_append


def cpu_ticks():
    fields = Path("/proc/self/stat").read_text().rsplit(")", 1)[1].split()
    return int(fields[11]) + int(fields[12])


def main():
    data = json.loads(Path(sys.argv[1]).read_bytes())
    loops, warmup = map(int, sys.argv[2:4])
    case = sys.argv[4]
    search = case == "algorithm.binary_search"
    values = data["a"] if search else data
    queries = data["q"] if search else []
    size = len(queries) if search else len(values)
    output = [0] * size if search else None
    objects = receivers(values) if case == "language.virtual_call" else []
    checksum = 0
    for batch, count in enumerate((warmup, loops)):
        if batch == 1:
            before = cpu_ticks()
            start = time.perf_counter_ns()
        if case == "basic.int_sum":
            for _ in range(count):
                checksum += int_sum(values)
        elif case == "language.virtual_call":
            for _ in range(count):
                checksum += virtual_call(objects)
        elif search:
            for i in range(count):
                binary_search(values, queries, output)
                if size:
                    checksum += output[i % size]
        elif case == "stdlib.list_append":
            for i in range(count):
                output = list_append(values)
                if size:
                    checksum += output[i % size]
        else:
            raise ValueError(case)
    elapsed = time.perf_counter_ns() - start
    cpu = cpu_ticks() - before
    status = Path("/proc/self/status").read_text().splitlines()
    peak = next(line for line in status if line.startswith("VmHWM:"))
    print(json.dumps(dict(checksum=checksum, output=output, ops=size * loops,
                          wall_ns=elapsed, cpu_ticks=cpu, peak_rss_bytes=int(peak.split()[1]) * 1024)))


if __name__ == "__main__":
    main()
