using SabakaMetal.Uefi;

namespace SabakaMetal;

internal static unsafe class Kernel
{
    static void Main() { }

    [System.Runtime.RuntimeExport("EfiMain")]
    static long EfiMain(void* imageHandle, SystemTable* systemTable)
    {
        Console.Init(systemTable);
        Console.Clear();
        
        Shell.Run();
        return 0;
    }
}