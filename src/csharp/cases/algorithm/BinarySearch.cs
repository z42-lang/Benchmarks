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
