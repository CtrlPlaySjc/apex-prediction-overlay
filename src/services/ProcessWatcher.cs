using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ApexPredictionOverlay.Services;

public sealed class ProcessWatcher
{
    private readonly ILogger<ProcessWatcher> _log;
    private readonly string _processName;

    public bool IsAttached { get; private set; }
    public int Pid { get; private set; }
    public string ProcessName => _processName;

    public ProcessWatcher(ILogger<ProcessWatcher> log)
    {
        _log = log;
        _processName = "r5apex";
    }

    public void Attach()
    {
        var proc = Process.GetProcessesByName(_processName).FirstOrDefault();
        if (proc is null)
        {
            IsAttached = false;
            _log.LogWarning("apex process {Name} not found", _processName);
            return;
        }
        Pid = proc.Id;
        IsAttached = true;
        _log.LogInformation("attached to apex pid={Pid}", Pid);
    }

    public void Detach()
    {
        IsAttached = false;
        Pid = 0;
    }
}