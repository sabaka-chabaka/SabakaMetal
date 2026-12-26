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
    
    public static void Print(char* text)
    {
        _systemTable->ConOut->OutputString(_systemTable->ConOut, text);
    }

    public static char ReadKey()
    {
        InputKey key;

        while (true)
        {
            ulong status = _systemTable->ConIn->ReadKeyStroke(_systemTable->ConIn, &key);
            if (status == 0)
            {
                return key.UnicodeChar;
            }
        }
    }

    public static void PrintChar(char c)
    {
        uint buffer = c;
        _systemTable->ConOut->OutputString(_systemTable->ConOut, (char*)&buffer);
    }
}