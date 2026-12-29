namespace SabakaMetal.Uefi;

public unsafe struct BootServices
{
    public TableHeader Header;
    public delegate* unmanaged<ulong, ulong> RaiseTPL;
    fixed ulong _unused[36];
    public delegate* unmanaged<Guid*, void*, void**, ulong> LocateProtocol;
}

public struct Guid
{
    public ulong Low;
    public ulong High;
}