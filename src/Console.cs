using SabakaMetal.Uefi;

namespace SabakaMetal;

internal unsafe struct NumberBuffer
{
    public fixed char Chars[21];
}

internal static unsafe class Console
{
    static SystemTable* _systemTable;
    static NumberBuffer _number;
    
    public static void Init(SystemTable* systemTable) => _systemTable = systemTable;

    public static void Clear()
    {
        Kernel.Check(_systemTable->ConOut->ClearScreen(_systemTable->ConOut));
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

    public static void PrintNumber(ulong value)
    {
        fixed (char* chars = _number.Chars)
        {
            int i = 20;
            chars[i] = '\0';

            do
            {
                i--;
                chars[i] = (char)('0' + value % 10);
                value /= 10;
            } while (value != 0);
            
            Print(chars + i);
        } 
    }

    public static void PrintHex(ulong value)
    {
        fixed (char* digits = "0123456789ABCDEF")
        {
            Print("0x");
            fixed (char* chars = _number.Chars)
            {
                int i = 20;
                chars[i] = '\0';

                do
                {
                    i--;
                    chars[i] = digits[value % 16];
                    value /= 16;
                } while (value != 0);
                
                Print(chars + i);
            }
        }
    }
}