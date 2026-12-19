def foreach_sum(values):
    total = 0
    for value in values:
        total += value
    return total


class ForeachSumCase:
    def __init__(self, data):
        self.values = data
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        checksum = 0
        for _ in range(count):
            checksum += foreach_sum(values)
        return checksum
