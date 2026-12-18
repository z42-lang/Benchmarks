using System.Text.Json;

sealed class DirectCallCase : IWorkload
{
    readonly int[] values;
    public int Size => values.Length;

    public DirectCallCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
        for (int i = 0; i < values.Length; i++) values[i] = values[i] == 0 ? 1 : -1;
    }

    static int AddDelta(int x, int delta) => x + delta;

    static int DirectCall(int[] values)
    {
        int total = 0;
        for (int i = 0; i < values.Length; i++)
        {
            total = AddDelta(total, values[i]);
        }
        return total;
    }

    public long RunBatch(int count)
    {
        var data = values;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += DirectCall(data);
        }
        return checksum;
    }
}
