using System.Text.Json;

sealed class ForeachSumCase : IWorkload
{
    readonly int[] values;
    public int Size => values.Length;

    public ForeachSumCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
    }

    static int ForeachSum(int[] values)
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
            checksum += ForeachSum(data);
        }
        return checksum;
    }
}
