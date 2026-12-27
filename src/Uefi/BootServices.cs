namespace SabakaMetal.Uefi;

public unsafe struct BootServices
{
    public TableHeader Header;
    fixed ulong _unused[37];
    public delegate* unmanaged<Guid*, void*, void**, ulong> LocateProtocol;
}

public struct Guid
{
    public ulong Low;
    public ulong High;
}