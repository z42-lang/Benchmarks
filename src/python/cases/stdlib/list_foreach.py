def list_foreach(values):
    total = 0
    for value in values:
        total += value
    return total


class ListForeachCase:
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
            checksum += list_foreach(values)
        return checksum
