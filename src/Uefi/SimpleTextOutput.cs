namespace SabakaMetal.Uefi;

public unsafe struct SimpleTextOutput
{
    void* reset;
    public delegate* unmanaged<SimpleTextOutput*, char*, ulong> OutputString;
    void* TestString;
    void* QueryMode;
    void* SetMode;
    void* SetAttribute;
    public delegate* unmanaged<SimpleTextOutput*, ulong> ClearScreen;
}