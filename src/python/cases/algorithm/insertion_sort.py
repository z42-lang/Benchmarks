def insertion_sort(values, output):
    for i in range(len(values)):
        x = values[i]
        j = i
        while j > 0 and output[j - 1] > x:
            output[j] = output[j - 1]
            j -= 1
        output[j] = x


class InsertionSortCase:
    def __init__(self, data):
        self.values = data
        self.size = len(self.values)
        self.output = [0] * self.size

    def run_batch(self, count):
        values = self.values
        output = self.output
        size = self.size
        checksum = 0
        for i in range(count):
            insertion_sort(values, output)
            if size:
                checksum += output[i % size]
        return checksum
