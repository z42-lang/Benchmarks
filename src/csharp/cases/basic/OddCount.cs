using System.Text.Json;

sealed class OddCountCase : IWorkload
{
    readonly int[] values;
    public int Size => values.Length;

    public OddCountCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
    }

    static int OddCount(int[] values)
    {
        int total = 0;
        for (int i = 0; i < values.Length; i++) total += values[i] & 1;
        return total;
    }

    public long RunBatch(int count)
    {
        var data = values;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += OddCount(data);
        }
        return checksum;
    }
}
