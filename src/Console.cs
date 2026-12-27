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
    static int _x;
    static int _y;
    
    public static void Init(SystemTable* systemTable) => _systemTable = systemTable;

    public static void Clear()
    {
        Graphics.FillRect(0, 0, Graphics.Width, Graphics.Height, 0x00000000);
        _x = 0;
        _y = 0;
    }
    
    public static void Print(string text)
    {
        fixed (char* chars = text)
            Print(chars);
    }
    
    public static void Print(char* text)
    {
        if (text == null) return;
        
        while (*text != '\0')
        {
            PrintChar(*text);
            text++;
        }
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
        if (c == '\r')
        {
            _x = 0;
            return;
        }
        if (c == '\n')
        {
            _y += Graphics.CharHeight;
            if (_y + Graphics.CharHeight > Graphics.Height)
            {
                Graphics.Scroll();
                _y -= Graphics.CharHeight;
            }
            return;
        }
        if (c == '\b')
        {
            if (_x != 0)
            {
                _x -= Graphics.CharWidth;
            }
            return;
        }
        Graphics.FillRect(_x, _y, Graphics.CharWidth, Graphics.CharHeight, 0x00000000);
        Graphics.DrawChar(_x, _y, c, 0x00FFFFFF);
        _x += Graphics.CharWidth;
        if (_x + Graphics.CharWidth > Graphics.Width)
        {
            PrintChar('\r'); PrintChar('\n');
        }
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