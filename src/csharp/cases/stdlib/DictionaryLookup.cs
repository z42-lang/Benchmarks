using System.Text.Json;

sealed class DictionaryLookupCase : IWorkload
{
    readonly int[] values;
    readonly Dictionary<int, int> squares;
    public int Size => values.Length;

    public DictionaryLookupCase(JsonElement input)
    {
        values = input.Deserialize<int[]>()!;
        squares = new Dictionary<int, int>();
        foreach (var x in values) squares[x] = x * x;
    }

    static int DictionaryLookup(int[] values, Dictionary<int, int> squares)
    {
        int total = 0;
        for (int i = 0; i < values.Length; i++) total += squares[values[i]];
        return total;
    }

    public long RunBatch(int count)
    {
        var data = values;
        var lookup = squares;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += DictionaryLookup(data, lookup);
        }
        return checksum;
    }
}
