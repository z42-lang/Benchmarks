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


class BinarySearchCase:
    def __init__(self, data):
        self.values = data["a"]
        self.queries = data["q"]
        self.size = len(self.queries)
        self.output = [0] * self.size

    def run_batch(self, count):
        values = self.values
        queries = self.queries
        size = self.size
        output = self.output
        checksum = 0
        for i in range(count):
            binary_search(values, queries, output)
            if size:
                checksum += output[i % size]
        return checksum
