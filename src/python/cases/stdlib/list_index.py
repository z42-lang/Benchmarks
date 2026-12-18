def list_index(values):
    total = 0
    for i in range(len(values)):
        total += values[i]
    return total


class ListIndexCase:
    def __init__(self, data):
        self.values = []
        for value in data:
            self.values.append(value)
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        checksum = 0
        for _ in range(count):
            checksum += list_index(values)
        return checksum
