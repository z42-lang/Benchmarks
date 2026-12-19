using System.Diagnostics;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;

[System.Runtime.Versioning.SupportedOSPlatform("browser")]
public static partial class Program
{
    public static void Main() { }
    [JSExport]
    public static string Version() => ".NET " + Environment.Version;

    [JSExport]
    public static string Measure(string id, string json, int loops, int warmup)
    {
        using var input = JsonDocument.Parse(json);
        var workload = Registry.Prepare(id, input.RootElement);
        long checksum = workload.RunBatch(warmup);
        long start = Stopwatch.GetTimestamp();
        checksum += workload.RunBatch(loops);
        long elapsed = (long)Stopwatch.GetElapsedTime(start).TotalNanoseconds;
        return JsonSerializer.Serialize(new {
            checksum, output = workload.Output, ops = workload.Size * loops, wall_ns = elapsed
        });
    }
}
