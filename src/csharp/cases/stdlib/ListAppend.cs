static class ListAppend
{
    public static List<int> Run(int[] values)
    {
        var items = new List<int>();
        for (int i = 0; i < values.Length; i++) items.Add(values[i]);
        return items;
    }
}
