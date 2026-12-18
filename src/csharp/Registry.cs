using System.Text.Json;

static class Registry
{
    public static IWorkload Prepare(string id, JsonElement input) => id switch
    {
        "basic.int_sum" => new IntSumCase(input),
        "language.virtual_call" => new VirtualCallCase(input),
        "algorithm.binary_search" => new BinarySearchCase(input),
        "stdlib.list_append" => new ListAppendCase(input),
        _ => throw new ArgumentException(id)
    };
}
