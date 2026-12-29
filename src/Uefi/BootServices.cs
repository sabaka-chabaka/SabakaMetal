namespace SabakaMetal.Uefi;

public unsafe struct BootServices
{
    public TableHeader Header;
    public delegate* unmanaged<ulong, ulong> RaiseTPL;
    private fixed ulong _unused1[3];
    public delegate* unmanaged<ulong*, void*, ulong*, ulong*, uint*, ulong> GetMemoryMap;
    private fixed ulong _unused2[21];
    public delegate* unmanaged<void*, ulong, ulong> ExitBootServices;
    private fixed ulong _unused3[10];
    public delegate* unmanaged<Guid*, void*, void**, ulong> LocateProtocol;
}

public struct Guid
{
    public ulong Low;
    public ulong High;
}