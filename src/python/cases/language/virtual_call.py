class Stepper:
    def step(self, x):
        raise NotImplementedError


class Increment(Stepper):
    def step(self, x):
        return x + 1


class Decrement(Stepper):
    def step(self, x):
        return x - 1


def receivers(tags):
    up, down = Increment(), Decrement()
    return [up if tag == 0 else down for tag in tags]


def virtual_call(objects):
    x = 0
    for i in range(len(objects)):
        x = objects[i].step(x)
    return x


class VirtualCallCase:
    def __init__(self, data):
        self.objects = receivers(data)
        self.size = len(self.objects)
        self.output = None

    def run_batch(self, count):
        objects = self.objects
        checksum = 0
        for _ in range(count):
            checksum += virtual_call(objects)
        return checksum
