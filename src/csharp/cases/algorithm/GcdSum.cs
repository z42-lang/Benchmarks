using System.Text.Json;

sealed class GcdSumCase : IWorkload
{
    readonly int[] values;
    public int Size => values.Length;

    public GcdSumCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
    }

    static int GcdSum(int[] values)
    {
        int total = 0;
        for (int i = 0; i < values.Length; i++)
        {
            int a = 60;
            int b = values[i];
            if (b < 0) b = -b;
            while (b != 0)
            {
                int remainder = a % b;
                a = b;
                b = remainder;
            }
            total += a;
        }
        return total;
    }

    public long RunBatch(int count)
    {
        var data = values;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += GcdSum(data);
        }
        return checksum;
    }
}
