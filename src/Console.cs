using SabakaMetal.Uefi;

namespace SabakaMetal;

internal static unsafe class Console
{
    static SystemTable* _systemTable;
    
    public static void Init(SystemTable* systemTable) => _systemTable = systemTable;

    public static void Clear()
    {
        _systemTable->ConOut->ClearScreen(_systemTable->ConOut);
    }
    
    public static void Print(string text)
    {
        fixed (char* chars = text)
            _systemTable->ConOut->OutputString(_systemTable->ConOut, chars);
    }
}