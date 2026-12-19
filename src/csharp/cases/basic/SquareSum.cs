using System.Text.Json;

sealed class SquareSumCase : IWorkload
{
    readonly int[] values;
    public int Size => values.Length;

    public SquareSumCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
    }

    static int SquareSum(int[] values)
    {
        int total = 0;
        for (int i = 0; i < values.Length; i++)
        {
            int x = values[i];
            total += x * x;
        }
        return total;
    }

    public long RunBatch(int count)
    {
        var data = values;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += SquareSum(data);
        }
        return checksum;
    }
}
