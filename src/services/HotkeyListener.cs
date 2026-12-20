using ApexPredictionOverlay.Core;

namespace ApexPredictionOverlay.Services;

public sealed class HotkeyListener
{
    public event Action? OnAimbotToggle;
    public event Action? OnEspToggle;

    private bool _aimbotWasDown;
    private bool _espWasDown;

    public void Poll()
    {
        var aim = IsDown(0x06); // XBUTTON1
        if (aim && !_aimbotWasDown) OnAimbotToggle?.Invoke();
        _aimbotWasDown = aim;

        var esp = IsDown(0x78); // F9
        if (esp && !_espWasDown) OnEspToggle?.Invoke();
        _espWasDown = esp;
    }

    private static bool IsDown(int vk) =>
        (NativeMethods.GetAsyncKeyState(vk) & 0x8000) != 0;
}