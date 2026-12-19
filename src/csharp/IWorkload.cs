interface IWorkload
{
    int Size { get; }
    long RunBatch(int count);
    object? Output => null;
}
