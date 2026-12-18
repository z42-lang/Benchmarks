def positive_sum(values):
    total = 0
    for i in range(len(values)):
        x = values[i]
        if x > 0:
            total += x
    return total


class PositiveSumCase:
    def __init__(self, data):
        self.values = data
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        checksum = 0
        for _ in range(count):
            checksum += positive_sum(values)
        return checksum
