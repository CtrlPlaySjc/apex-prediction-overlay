#include <windows.h>

// Native input injector invoked by AimbotHandler through P/Invoke.
extern "C" __declspec(dllexport) void InjectMouseDelta(int dx, int dy)
{
    INPUT input{};
    input.type = INPUT_MOUSE;
    input.mi.dx = dx;
    input.mi.dy = dy;
    input.mi.dwFlags = MOUSEEVENTF_MOVE;
    SendInput(1, &input, sizeof(INPUT));
}

extern "C" __declspec(dllexport) void InjectMouseButton(bool right, bool down)
{
    INPUT input{};
    input.type = INPUT_MOUSE;
    input.mi.dwFlags = (right ? MOUSEEVENTF_RIGHTDOWN : MOUSEEVENTF_LEFTDOWN);
    if (!down)
        input.mi.dwFlags = (right ? MOUSEEVENTF_RIGHTUP : MOUSEEVENTF_LEFTUP);
    SendInput(1, &input, sizeof(INPUT));
}

BOOL APIENTRY DllMain(HMODULE, DWORD, LPVOID) { return TRUE; }