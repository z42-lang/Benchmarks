import json
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from registry import CASES
from runner import measure


def main():
    data = json.loads(Path(sys.argv[1]).read_bytes())
    loops, warmup = map(int, sys.argv[2:4])
    workload = CASES[sys.argv[4]](data)
    print(json.dumps(measure(workload, loops, warmup)))


if __name__ == "__main__":
    main()
