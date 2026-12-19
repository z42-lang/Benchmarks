using System.Text.Json;

sealed class ListForeachCase : IWorkload
{
    readonly List<int> values;
    public int Size => values.Count;

    public ListForeachCase(JsonElement input)
    {
        var raw = input.Deserialize<int[]>()!;
        values = new List<int>();
        for (int i = 0; i < raw.Length; i++) values.Add(raw[i]);
    }

    static int ListForeach(List<int> values)
    {
        int total = 0;
        foreach (var value in values) total += value;
        return total;
    }

    public long RunBatch(int count)
    {
        var data = values;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += ListForeach(data);
        }
        return checksum;
    }
}
