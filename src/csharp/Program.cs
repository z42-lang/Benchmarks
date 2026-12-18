using System.Text.Json;

var input = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(args[0]));
var workload = Registry.Prepare(args[3], input);
var result = Runner.Measure(workload, int.Parse(args[1]), int.Parse(args[2]));
Console.WriteLine(JsonSerializer.Serialize(result));
