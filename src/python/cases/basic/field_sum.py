class NumberBox:
    def __init__(self, value):
        self.value = value


def field_sum(values):
    total = 0
    for i in range(len(values)):
        total += values[i].value
    return total


class FieldSumCase:
    def __init__(self, data):
        self.values = [NumberBox(value) for value in data]
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        checksum = 0
        for _ in range(count):
            checksum += field_sum(values)
        return checksum
