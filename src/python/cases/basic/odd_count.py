def odd_count(values):
    total = 0
    for i in range(len(values)):
        total += values[i] & 1
    return total


class OddCountCase:
    def __init__(self, data):
        self.values = data
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        checksum = 0
        for _ in range(count):
            checksum += odd_count(values)
        return checksum
