using SabakaMetal.Uefi;

namespace SabakaMetal;

internal static unsafe class Graphics
{
    static Gop* _gop;

    public static void Init(SystemTable* table)
    {
        Guid guid;
        guid.Low = 0x4A3823DC9042A9DE;
        guid.High = 0x6A5180D0DE7AFB96;

        Gop* gop;
        Kernel.Check(table->BootServices->LocateProtocol(&guid, null, (void**)&gop));
        _gop = gop;
    }

    public static void FillRect(int x, int y, int width, int height, uint color)
    {
        int screenW = (int)_gop->Mode->Info->Width;
        int screenH = (int)_gop->Mode->Info->Height;
        int stride = (int)_gop->Mode->Info->PixelsPerScanLine;
        uint* fb = _gop->Mode->FrameBuffer;

        for (int py = y; py < y + height && py < screenH; py++)
        {
            if (py < 0) continue;

            for (int px = x; px < x + width && px < screenW; px++)
            {
                if (px >= 0)
                    fb[py * stride + px] = color;
            }
        }   
    }
}