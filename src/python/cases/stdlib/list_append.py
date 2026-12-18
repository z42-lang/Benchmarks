def list_append(values):
    items = []
    for i in range(len(values)):
        items.append(values[i])
    return items


class ListAppendCase:
    def __init__(self, data):
        self.values = data
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        size = self.size
        output = self.output
        checksum = 0
        for i in range(count):
            output = list_append(values)
            if size:
                checksum += output[i % size]
        self.output = output
        return checksum
