namespace ItemChanger.Silksong.Util;

/// <summary>
/// A ref-counting helper for a simple disposable, when a Module would be too heavy.
/// </summary>
/// <param name="generator">Invoked when a new disposable is needed. The result is disposed when the last ref is disposed.</param>
public class RefCountedDisposable(Func<IDisposable> generator)
{
    private int refs = 0;
    private IDisposable? src;

    public IDisposable Ref()
    {
        if (++refs == 1)
            src = generator();

        return new Handle(this);
    }

    private class Handle(RefCountedDisposable parent) : IDisposable
    {
        public void Dispose()
        {
            if (--parent.refs == 0)
            {
                parent.src?.Dispose();
                parent.src = null;
            }
        }
    }
}
