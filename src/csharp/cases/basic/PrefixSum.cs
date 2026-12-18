using System.Text.Json;

sealed class PrefixSumCase : IWorkload
{
    readonly int[] values;
    readonly int[] output;
    public object Output => output;
    public int Size => values.Length;

    public PrefixSumCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
        output = new int[values.Length];
    }

    static void PrefixSum(int[] values, int[] output)
    {
        int total = 0;
        for (int i = 0; i < values.Length; i++)
        {
            total += values[i];
            output[i] = total;
        }
    }

    public long RunBatch(int count)
    {
        var data = values;
        var buffer = output;
        int size = buffer.Length;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            PrefixSum(data, buffer);
            if (size > 0) checksum += buffer[i % size];
        }
        return checksum;
    }
}
