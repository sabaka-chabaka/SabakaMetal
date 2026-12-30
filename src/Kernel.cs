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
        
        Memory.ExitBootServices(imageHandle, systemTable);
        Console.Write("UEFI exit successful\r\n", bg: Color.Green);
        Memory.InitAllocator();
        Memory.InitHeap();
        
        Shell.Run();
        return 0;
    }

    public static void Panic(string message)
    {
        Console.Write("\r\nKERNEL PANIC: ", bg: Color.Red);
        Console.Write(message, bg: Color.Red);
        while (true) ;
    }

    public static void Check(ulong status)
    {
        if (status != 0)
        {
            Console.Write("\r\nStatus: ", Color.Black, Color.Yellow);
            Console.WriteHex(status, Color.Black, Color.Yellow);
            Panic("UEFI status isn't 0.");
        }
    }
}