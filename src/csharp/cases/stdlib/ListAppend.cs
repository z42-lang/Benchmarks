using System.Text.Json;

static class ListAppend
{
    public static List<int> Run(int[] values)
    {
        var items = new List<int>();
        for (int i = 0; i < values.Length; i++) items.Add(values[i]);
        return items;
    }
}

sealed class ListAppendCase(JsonElement input) : IWorkload
{
    readonly int[] values = input.Deserialize<int[]>()!;
    List<int> items = new();
    public object Output => items;
    public int Size => values.Length;

    public long RunBatch(int count)
    {
        var data = values;
        var buffer = items;
        int size = Size;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            buffer = ListAppend.Run(data);
            if (size > 0) checksum += buffer[i % size];
        }
        items = buffer;
        return checksum;
    }
}
