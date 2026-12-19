def gcd_sum(values):
    total = 0
    for i in range(len(values)):
        a = 60
        b = values[i]
        if b < 0:
            b = -b
        while b != 0:
            remainder = a % b
            a = b
            b = remainder
        total += a
    return total


class GcdSumCase:
    def __init__(self, data):
        self.values = data
        self.size = len(self.values)
        self.output = None

    def run_batch(self, count):
        values = self.values
        checksum = 0
        for _ in range(count):
            checksum += gcd_sum(values)
        return checksum
