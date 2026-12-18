using System.Text.Json;

sealed class ListIndexCase : IWorkload
{
    readonly List<int> values;
    public int Size => values.Count;

    public ListIndexCase(JsonElement input)
    {
        var raw = input.Deserialize<int[]>()!;
        values = new List<int>();
        for (int i = 0; i < raw.Length; i++) values.Add(raw[i]);
    }

    static int ListIndex(List<int> values)
    {
        int total = 0;
        int length = values.Count;
        for (int i = 0; i < length; i++)
        {
            total += values[i];
        }
        return total;
    }

    public long RunBatch(int count)
    {
        var data = values;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += ListIndex(data);
        }
        return checksum;
    }
}
