using SabakaMetal.Uefi;

namespace SabakaMetal;

internal unsafe struct MapBuffer
{
    public fixed ulong Data[2048];
}

internal static unsafe class Memory
{
    static MapBuffer _map;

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
    }
}