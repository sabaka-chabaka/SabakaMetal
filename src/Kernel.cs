using SabakaMetal.Uefi;

namespace SabakaMetal;

internal static unsafe class Kernel
{
    static void Main() { }

    [System.Runtime.RuntimeExport("EfiMain")]
    static long EfiMain(void* imageHandle, SystemTable* systemTable)
    {
        Graphics.Init(systemTable);
        Console.Init(systemTable);
        Console.Clear();
        
        Shell.Run();
        return 0;
    }

    public static void Panic(string message)
    {
        Console.Print("\r\nKERNEL PANIC: ");
        Console.Print(message);
        while (true) ;
    }

    public static void Check(ulong status)
    {
        if (status != 0)
        {
            Console.Print("\r\nStatus: ");
            Console.PrintHex(status);
            Panic("UEFI status isn't 0.");
        }
    }
}