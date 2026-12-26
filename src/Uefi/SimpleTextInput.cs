namespace SabakaMetal.Uefi;

public unsafe struct SimpleTextInput
{
    void* reset;
    public delegate* unmanaged<SimpleTextInput*, InputKey*, ulong> ReadKeyStroke;
    void* WaitForKey;
}