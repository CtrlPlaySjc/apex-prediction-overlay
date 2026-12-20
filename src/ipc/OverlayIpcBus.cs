using System.Collections.Concurrent;

namespace ApexPredictionOverlay.Ipc;

public sealed class OverlayIpcBus
{
    private readonly ConcurrentDictionary<string, Action<object>> _handlers = new();

    public void Subscribe(string channel, Action<object> handler)
    {
        _handlers[channel] = handler;
    }

    public void Publish(string channel, object payload)
    {
        if (_handlers.TryGetValue(channel, out var h)) h(payload);
    }
}