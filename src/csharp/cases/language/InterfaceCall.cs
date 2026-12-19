using System.Text.Json;

interface IStepper
{
    int Step(int x);
}

class InterfaceIncrement : IStepper
{
    public int Step(int x) => x + 1;
}

class InterfaceDecrement : IStepper
{
    public int Step(int x) => x - 1;
}

static class InterfaceCall
{
    public static IStepper[] Receivers(int[] tags)
    {
        IStepper up = new InterfaceIncrement(), down = new InterfaceDecrement();
        var receivers = new IStepper[tags.Length];
        for (int i = 0; i < tags.Length; i++) receivers[i] = tags[i] == 0 ? up : down;
        return receivers;
    }

    public static int Run(IStepper[] receivers)
    {
        int x = 0;
        for (int i = 0; i < receivers.Length; i++) x = receivers[i].Step(x);
        return x;
    }
}

sealed class InterfaceCallCase(JsonElement input) : IWorkload
{
    readonly IStepper[] objects = InterfaceCall.Receivers(input.Deserialize<int[]>()!);
    public int Size => objects.Length;

    public long RunBatch(int count)
    {
        var data = objects;
        long checksum = 0;
        for (int i = 0; i < count; i++)
        {
            checksum += InterfaceCall.Run(data);
        }
        return checksum;
    }
}
