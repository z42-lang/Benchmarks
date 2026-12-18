using System.Text.Json;

static class BinarySearch
{
    public static void Run(int[] values, int[] queries, int[] output)
    {
        for (int i = 0; i < queries.Length; i++)
        {
            int x = queries[i], lo = 0, hi = values.Length;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (values[mid] < x) lo = mid + 1;
                else hi = mid;
            }
            output[i] = lo;
        }
    }
}

sealed class BinarySearchCase(JsonElement input) : IWorkload
{
    readonly int[] values = input.GetProperty("a").Deserialize<int[]>()!;
    readonly int[] queries = input.GetProperty("q").Deserialize<int[]>()!;
    readonly int[] output = new int[input.GetProperty("q").GetArrayLength()];
    public object Output => output;
    public int Size => queries.Length;

    public long RunBatch(int count)
    {
        var data = values;
        var keys = queries;
        var buffer = output;
        int size = Size;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            BinarySearch.Run(data, keys, buffer);
            if (size > 0) checksum += buffer[i % size];
        }
        return checksum;
    }
}
