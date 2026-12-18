using System.Text.Json;

sealed class InsertionSortCase : IWorkload
{
    readonly int[] values;
    readonly int[] output;
    public object Output => output;
    public int Size => values.Length;

    public InsertionSortCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
        output = new int[values.Length];
    }

    static void InsertionSort(int[] values, int[] output)
    {
        for (int i = 0; i < values.Length; i++)
        {
            int x = values[i];
            int j = i;
            while (j > 0 && output[j - 1] > x)
            {
                output[j] = output[j - 1];
                j--;
            }
            output[j] = x;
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
            InsertionSort(data, buffer);
            if (size > 0) checksum += buffer[i % size];
        }
        return checksum;
    }
}
