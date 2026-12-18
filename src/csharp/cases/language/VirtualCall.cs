using System.Text.Json;

abstract class Stepper
{
    public abstract int Step(int x);
}

class Increment : Stepper
{
    public override int Step(int x) => x + 1;
}

class Decrement : Stepper
{
    public override int Step(int x) => x - 1;
}

static class VirtualCall
{
    public static Stepper[] Receivers(int[] tags)
    {
        Stepper up = new Increment(), down = new Decrement();
        var receivers = new Stepper[tags.Length];
        for (int i = 0; i < tags.Length; i++) receivers[i] = tags[i] == 0 ? up : down;
        return receivers;
    }

    public static int Run(Stepper[] receivers)
    {
        int x = 0;
        for (int i = 0; i < receivers.Length; i++) x = receivers[i].Step(x);
        return x;
    }
}

sealed class VirtualCallCase(JsonElement input) : IWorkload
{
    readonly Stepper[] objects = VirtualCall.Receivers(input.Deserialize<int[]>()!);
    public int Size => objects.Length;

    public long RunBatch(int count)
    {
        var data = objects;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += VirtualCall.Run(data);
        }
        return checksum;
    }
}
