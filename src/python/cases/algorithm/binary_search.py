def binary_search(values, queries, output):
    for i in range(len(queries)):
        x = queries[i]
        lo, hi = 0, len(values)
        while lo < hi:
            mid = lo + (hi - lo) // 2
            if values[mid] < x:
                lo = mid + 1
            else:
                hi = mid
        output[i] = lo
