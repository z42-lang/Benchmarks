using System.Text.Json;

static class Registry
{
    public static IWorkload Prepare(string id, JsonElement input) => id switch
    {
        "basic.int_sum" => new IntSumCase(input),
        "language.virtual_call" => new VirtualCallCase(input),
        "algorithm.binary_search" => new BinarySearchCase(input),
        "stdlib.list_append" => new ListAppendCase(input),
        "basic.positive_sum" => new PositiveSumCase(input),
        "basic.field_sum" => new FieldSumCase(input),
        "basic.prefix_sum" => new PrefixSumCase(input),
        "language.direct_call" => new DirectCallCase(input),
        "stdlib.list_index" => new ListIndexCase(input),
        "algorithm.insertion_sort" => new InsertionSortCase(input),
        _ => throw new ArgumentException(id)
    };
}
