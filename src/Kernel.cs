unsafe struct TextOutput
{
    void* _reset;
    public delegate* unmanaged<TextOutput*, char*, ulong> OutputString;
}

unsafe struct SystemTable
{
    ulong _header1, _header2, _header3;
    char* _firmwareVendor;
    uint _firmwareRevision;
    void* _consoleInHandle;
    void* _conIn;
    void* _consoleOutHandle;
    public TextOutput* ConOut;
}

unsafe class Kernel
{
    static void Main() { }

    [System.Runtime.RuntimeExport("EfiMain")]
    static long EfiMain(void* image, SystemTable* table)
    {
        fixed (char* text = "Woof from SabakaMetal!\r\n")
            table->ConOut->OutputString(table->ConOut, text);

        while (true) ;
    }
}