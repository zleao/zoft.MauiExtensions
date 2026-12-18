namespace Zoft.MauiExtensions.Core.WeakSubscription;

/// <summary>
/// Forwards events to a target held through a weak reference.
/// </summary>
/// <typeparam name="TSource">The type of the event source.</typeparam>
/// <typeparam name="TTarget">The type of the event recipient.</typeparam>
/// <typeparam name="TDelegate">The source event's delegate type.</typeparam>
/// <typeparam name="TArgs">The type of the event arguments.</typeparam>
/// <remarks>
/// The subscription holds the source strongly. Avoid capturing the target in callbacks
/// so it can be collected. Call <see cref="Dispose"/> to unsubscribe explicitly.
/// Otherwise, the next event after the target is collected triggers cleanup.
/// </remarks>
public sealed class WeakEventSubscription<TSource, TTarget, TDelegate, TArgs> : IDisposable
    where TSource : class
    where TTarget : class
    where TDelegate : Delegate
{
    private readonly TSource _source;
    private readonly WeakReference<TTarget> _targetRef;
    private readonly Action<TSource, TDelegate> _remove;
    private readonly Action<TSource, TTarget, TArgs> _forward; // how to call the target
    private TDelegate? _proxy;  // the actual event handler
    private int _disposed; // 0 = not disposed, 1 = disposed

    /// <summary>
    /// Creates a handler and subscribes it to the source event.
    /// </summary>
    /// <param name="source">The object that publishes the event.</param>
    /// <param name="target">The object that receives forwarded events.</param>
    /// <param name="add">Attaches the handler to the source.</param>
    /// <param name="remove">Detaches the handler from the source.</param>
    /// <param name="makeProxy">Adapts the subscription's callback to the event's delegate type.</param>
    /// <param name="forward">Receives the event sender, the live target, and the event arguments.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public WeakEventSubscription(
        TSource source,
        TTarget target,
        Action<TSource, TDelegate> add,
        Action<TSource, TDelegate> remove,
        Func<Action<object?, TArgs>, TDelegate> makeProxy,       // adapter to event's delegate
        Action<TSource, TTarget, TArgs> forward)
    {
        if (source is null) throw new ArgumentNullException(nameof(source));
        if (target is null) throw new ArgumentNullException(nameof(target));
        if (add is null) throw new ArgumentNullException(nameof(add));
        if (remove is null) throw new ArgumentNullException(nameof(remove));
        if (makeProxy is null) throw new ArgumentNullException(nameof(makeProxy));
        if (forward is null) throw new ArgumentNullException(nameof(forward));

        _source = source;
        _targetRef = new(target);
        _remove = remove;
        _forward = forward;

        _proxy = makeProxy(OnEvent);  // build the correct delegate type
        add(source, _proxy);
    }

    private void OnEvent(object? sender, TArgs args)
    {
        if (Volatile.Read(ref _disposed) == 1) return;

        if (sender is TSource source && _targetRef.TryGetTarget(out var target))
            _forward(source, target, args);
        else
            Dispose(); // auto-detach when target is GC'd
    }

    /// <summary>
    /// Stops forwarding events and attempts to detach the handler from the source.
    /// Subsequent calls have no effect.
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1) return;

        var proxy = Interlocked.Exchange(ref _proxy, null);
        if (proxy is null) return;

        try { _remove(_source, proxy); } catch { /* best effort */ }
        GC.SuppressFinalize(this);
    }
}

