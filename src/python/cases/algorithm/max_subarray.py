def max_subarray(values):
    total = 0
    current = 0
    for i in range(len(values)):
        current += values[i]
        if current < 0:
            current = 0
        if current > total:
            total = current
    return total


class MaxSubarrayCase:
    def __init__(self, data):
        self.values = data
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        checksum = 0
        for _ in range(count):
            checksum += max_subarray(values)
        return checksum
