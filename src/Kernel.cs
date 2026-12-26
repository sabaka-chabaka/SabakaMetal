using SabakaMetal.Uefi;

namespace SabakaMetal;

internal static unsafe class Kernel
{
    private static void Main() { }

    [System.Runtime.RuntimeExport("EfiMain")]
    private static long EfiMain(void* imageHandle, SystemTable* systemTable)
    {
        Print(systemTable, "Woof from SabakaMetal!\r\n");

        while (true) ;
    }

    private static void Print(SystemTable* systemTable, string text)
    {
        fixed (char* chars = text)
            systemTable->ConOut->OutputString(systemTable->ConOut, chars);
    }
}