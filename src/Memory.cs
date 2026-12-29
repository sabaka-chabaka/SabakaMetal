using SabakaMetal.Uefi;

namespace SabakaMetal;

internal struct MemoryDescriptor
{
    public uint Type;
    public ulong PhysicalStart;
    public ulong VirtualStart;
    public ulong NumberOfPages;
    public ulong Attribute;
}

internal unsafe struct MapBuffer
{
    public fixed ulong Data[2048];
}

internal static unsafe class Memory
{
    static MapBuffer _map;
    static ulong _size = 16384;
    static ulong _descSize;

    public static void ExitBootServices(void* imageHandle, SystemTable* table)
    {
        ulong size = 16384;
        ulong key, descSize;
        uint version;

        fixed (ulong* map = _map.Data)
        {
            Kernel.Check(table->BootServices->GetMemoryMap(&size, map, &key, &descSize, &version));
            
            Kernel.Check(table->BootServices->ExitBootServices(imageHandle, key));
        }

        _size = size;
        _descSize = descSize;
    }
}