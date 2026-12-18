using System.Text.Json;

sealed class PositiveSumCase : IWorkload
{
    readonly int[] values;
    public int Size => values.Length;

    public PositiveSumCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
    }

    static int PositiveSum(int[] values)
    {
        int total = 0;
        for (int i = 0; i < values.Length; i++)
        {
            int x = values[i];
            if (x > 0) total += x;
        }
        return total;
    }

    public long RunBatch(int count)
    {
        var data = values;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += PositiveSum(data);
        }
        return checksum;
    }
}
