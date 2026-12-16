using System.Diagnostics;
using System.Text.Json;

static long CpuTicks()
{
    var stat = File.ReadAllText("/proc/self/stat");
    var fields = stat[(stat.LastIndexOf(')') + 2)..].Split(' ');
    return long.Parse(fields[11]) + long.Parse(fields[12]);
}

var values = JsonSerializer.Deserialize<int[]>(File.ReadAllText(args[0]))!;
int loops = int.Parse(args[1]), warmup = int.Parse(args[2]);
long checksum = 0;
for (int i = 0; i < warmup; i++) checksum += Basic.IntSum(values);
long before = CpuTicks();
long start = Stopwatch.GetTimestamp();
for (int i = 0; i < loops; i++) checksum += Basic.IntSum(values);
long elapsed = (long)Stopwatch.GetElapsedTime(start).TotalNanoseconds;
long cpu = CpuTicks() - before;
var peak = File.ReadLines("/proc/self/status").First(line => line.StartsWith("VmHWM:"));
Console.WriteLine(JsonSerializer.Serialize(new {
    checksum, ops = values.Length * loops, wall_ns = elapsed, cpu_ticks = cpu,
    peak_rss_bytes = long.Parse(peak.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)[1]) * 1024
}));
