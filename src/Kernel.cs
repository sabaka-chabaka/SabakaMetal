using SabakaMetal.Uefi;

namespace SabakaMetal;

internal static unsafe class Kernel
{
    static void Main() { }

    [System.Runtime.RuntimeExport("EfiMain")]
    static long EfiMain(void* imageHandle, SystemTable* systemTable)
    {
        systemTable->ConOut->ClearScreen(systemTable->ConOut);
        Print(systemTable, "Woof from SabakaMetal!\r\n");

        while (true) ;
    }

    static void Print(SystemTable* systemTable, string text)
    {
        fixed (char* chars = text)
            systemTable->ConOut->OutputString(systemTable->ConOut, chars);
    }
}