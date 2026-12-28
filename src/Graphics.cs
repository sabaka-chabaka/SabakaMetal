using SabakaMetal.Uefi;

namespace SabakaMetal;

internal static unsafe class Graphics
{
    static Gop* _gop;
    const int Scale = 2;
    public const int CharWidth = 8 * Scale;
    public const int CharHeight = 16 * Scale;
    public static int Width => (int)_gop->Mode->Info->Width;
    public static int Height => (int)_gop->Mode->Info->Height;

    public static void Init(SystemTable* table)
    {
        Guid guid;
        guid.Low = 0x4A3823DC9042A9DE;
        guid.High = 0x6A5180D0DE7AFB96;

        Gop* gop;
        Kernel.Check(table->BootServices->LocateProtocol(&guid, null, (void**)&gop));
        _gop = gop;
    }

    public static void FillRect(int x, int y, int width, int height, Color color)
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
                    fb[py * stride + px] = (uint)color;
            }
        }   
    }
    
    public static void DrawChar(int x, int y, char c, Color color)
    {
        if (c < 32 || c > 126) return;

        fixed (char* font = Font.Data)
        {
            char* glyph = font + (c - 32) * CharHeight;

            for (int i = 0; i < CharHeight; i++)
            {
                var bits = glyph[i];
                for (int j = 0; j < CharWidth; j++)
                {
                    if ((bits & (0x8000 >> j)) != 0)
                        FillRect(x + j, y + i, 1, 1, color);
                }
            }
        }
    }

    public static void Scroll()
    {
        uint* fb = _gop->Mode->FrameBuffer;
        
        for (int py = 0; py < Height - CharHeight; py++)
        {
            for (int px = 0; px < Width; px++)
            {
                fb[py * _gop->Mode->Info->PixelsPerScanLine + px] = fb[(py + CharHeight) * _gop->Mode->Info->PixelsPerScanLine + px];
            }
        }
        
        FillRect(0, Height - CharHeight, Width, CharHeight, Color.Black);
    }
}