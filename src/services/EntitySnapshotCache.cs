using ApexPredictionOverlay.Models;

namespace ApexPredictionOverlay.Services;

public sealed class EntitySnapshotCache
{
    private EntitySnapshot _current = new();
    private int _version;

    public EntitySnapshot Current => _current;
    public int Version => _version;

    public void Swap(EntitySnapshot next)
    {
        _current = next;
        Interlocked.Increment(ref _version);
    }
}