using System.Diagnostics;
using System.Text.Json;

static long CpuTicks()
{
    var stat = File.ReadAllText("/proc/self/stat");
    var fields = stat[(stat.LastIndexOf(')') + 2)..].Split(' ');
    return long.Parse(fields[11]) + long.Parse(fields[12]);
}

var input = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(args[0]));
int loops = int.Parse(args[1]), warmup = int.Parse(args[2]);
var id = args[3];
bool search = id == "algorithm.binary_search";
var values = (search ? input.GetProperty("a") : input).Deserialize<int[]>()!;
var queries = search ? input.GetProperty("q").Deserialize<int[]>()! : Array.Empty<int>();
var output = new int[queries.Length];
var receivers = id == "language.virtual_call" ? VirtualCall.Receivers(values) : Array.Empty<Stepper>();
var items = new List<int>();
int size = search ? queries.Length : values.Length;
long checksum = 0, start = 0, before = 0;
for (int batch = 0; batch < 2; batch++)
{
    int count = batch == 0 ? warmup : loops;
    if (batch == 1)
    {
        before = CpuTicks();
        start = Stopwatch.GetTimestamp();
    }
    switch (id)
    {
        case "basic.int_sum":
            for (int i = 0; i < count; i++) checksum += Basic.IntSum(values);
            break;
        case "language.virtual_call":
            for (int i = 0; i < count; i++) checksum += VirtualCall.Run(receivers);
            break;
        case "algorithm.binary_search":
            for (int i = 0; i < count; i++)
            {
                BinarySearch.Run(values, queries, output);
                if (size > 0) checksum += output[i % size];
            }
            break;
        case "stdlib.list_append":
            for (int i = 0; i < count; i++)
            {
                items = ListAppend.Run(values);
                if (size > 0) checksum += items[i % size];
            }
            break;
        default: throw new ArgumentException(id);
    }
}
long elapsed = (long)Stopwatch.GetElapsedTime(start).TotalNanoseconds;
long cpu = CpuTicks() - before;
var peak = File.ReadLines("/proc/self/status").First(line => line.StartsWith("VmHWM:"));
object? answer = search ? output : id == "stdlib.list_append" ? items : null;
Console.WriteLine(JsonSerializer.Serialize(new {
    checksum, output = answer, ops = size * loops, wall_ns = elapsed, cpu_ticks = cpu,
    peak_rss_bytes = long.Parse(peak.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)[1]) * 1024
}));
