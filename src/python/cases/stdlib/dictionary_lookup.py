def dictionary_lookup(values, squares):
    total = 0
    for i in range(len(values)):
        total += squares[values[i]]
    return total


class DictionaryLookupCase:
    def __init__(self, data):
        self.values = data
        self.squares = {}
        for x in data:
            self.squares[x] = x * x
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        squares = self.squares
        checksum = 0
        for _ in range(count):
            checksum += dictionary_lookup(values, squares)
        return checksum
