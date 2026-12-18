using System.Diagnostics;

interface IWorkload
{
    int Size { get; }
    long RunBatch(int count);
    object? Output => null;
}

static class Runner
{
    static long CpuTicks()
    {
        var stat = File.ReadAllText("/proc/self/stat");
        var fields = stat[(stat.LastIndexOf(')') + 2)..].Split(' ');
        return long.Parse(fields[11]) + long.Parse(fields[12]);
    }

    public static object Measure(IWorkload workload, int loops, int warmup)
    {
        long checksum = workload.RunBatch(warmup);
        long before = CpuTicks();
        long start = Stopwatch.GetTimestamp();
        checksum += workload.RunBatch(loops);
        long elapsed = (long)Stopwatch.GetElapsedTime(start).TotalNanoseconds;
        long cpu = CpuTicks() - before;
        var peak = File.ReadLines("/proc/self/status").First(line => line.StartsWith("VmHWM:"));
        return new {
            checksum, output = workload.Output, ops = workload.Size * loops,
            wall_ns = elapsed, cpu_ticks = cpu,
            peak_rss_bytes = long.Parse(peak.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)[1]) * 1024
        };
    }
}
