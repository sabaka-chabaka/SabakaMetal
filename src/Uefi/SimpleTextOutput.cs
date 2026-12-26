namespace SabakaMetal.Uefi;

public unsafe struct SimpleTextOutput
{
    void* reset;
    public delegate* unmanaged<SimpleTextOutput*, char*, ulong> OutputString;
}