def add_delta(x, delta):
    return x + delta


def direct_call(values):
    total = 0
    for i in range(len(values)):
        total = add_delta(total, values[i])
    return total


class DirectCallCase:
    def __init__(self, data):
        self.values = [1 if tag == 0 else -1 for tag in data]
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        checksum = 0
        for _ in range(count):
            checksum += direct_call(values)
        return checksum
