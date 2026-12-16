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
