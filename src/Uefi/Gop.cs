namespace SabakaMetal.Uefi;

public unsafe struct Gop
{
    void* _queryMode, _setMode, _blt;
    public GopMode* Mode;
}

public unsafe struct GopMode
{
    public uint MaxMode, Current;
    public GopInfo* Info;
    public ulong SizeOfInfo;
    public uint* FrameBuffer;
    public ulong FrameBufferSize;
}

public struct GopInfo
{
    public uint Version, Width, Height, PixelFormat;
    public uint RedMask, GreenMask, BlueMask, ReservedMask;
    public uint PixelsPerScanLine;
}