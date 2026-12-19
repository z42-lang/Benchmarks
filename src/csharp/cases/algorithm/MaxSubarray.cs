using System.Text.Json;

sealed class MaxSubarrayCase : IWorkload
{
    readonly int[] values;
    public int Size => values.Length;

    public MaxSubarrayCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
    }

    static int MaxSubarray(int[] values)
    {
        int total = 0;
        int current = 0;
        for (int i = 0; i < values.Length; i++)
        {
            current += values[i];
            if (current < 0) current = 0;
            if (current > total) total = current;
        }
        return total;
    }

    public long RunBatch(int count)
    {
        var data = values;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += MaxSubarray(data);
        }
        return checksum;
    }
}
