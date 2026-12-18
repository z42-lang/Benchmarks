using System.Text.Json;

static class Basic
{
    public static int IntSum(int[] values)
    {
        int total = 0;
        for (int i = 0; i < values.Length; i++) total += values[i];
        return total;
    }
}

sealed class IntSumCase(JsonElement input) : IWorkload
{
    readonly int[] values = input.Deserialize<int[]>()!;
    public int Size => values.Length;

    public long RunBatch(int count)
    {
        var data = values;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += Basic.IntSum(data);
        }
        return checksum;
    }
}
