using System.Collections.Generic;
using System.Threading.Channels;

namespace Box.Async.Concurrency;

public class DotChannel<T> : IAsyncEnumerable<T>
{
    private readonly Channel<T> _channel;

    private DotChannel(Channel<T> channel)
    {
        _channel = channel;
    }

    public static DotChannel<T> Create(bool bounded = false, int capacity = 0)
    {
        return bounded
            ? new DotChannel<T>(Channel.CreateBounded<T>(capacity))
            : new DotChannel<T>(Channel.CreateUnbounded<T>());
    }

    public void Send(T item)
    {
        _ = _channel.Writer.WriteAsync(item);
    }

    public void Close() => _channel.Writer.Complete();

    public async IAsyncEnumerator<T> GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken = default)
    {
        await foreach (var item in _channel.Reader.ReadAllAsync(cancellationToken))
        {
            yield return item;
        }
    }
}
