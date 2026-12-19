def square_sum(values):
    total = 0
    for i in range(len(values)):
        x = values[i]
        total += x * x
    return total


class SquareSumCase:
    def __init__(self, data):
        self.values = data
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        checksum = 0
        for _ in range(count):
            checksum += square_sum(values)
        return checksum
