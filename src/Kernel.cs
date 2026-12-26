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
        
        Console.Print("Woof from SabakaMetal!\r\n");

        while (true)
        {
            char c = Console.ReadKey();

            if (c == '\r')
                Console.Print("\r\n");
            else
                Console.PrintChar(c);
        }
    }
}