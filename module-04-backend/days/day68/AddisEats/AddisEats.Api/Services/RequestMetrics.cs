namespace AddisEats.Api.Services;

public class RequestMetrics
{
    private int _count;

    public int CurrentCount => Volatile.Read(ref _count);

    public int Increment() => Interlocked.Increment(ref _count);

    public void Reset() => Interlocked.Exchange(ref _count, 0);
}