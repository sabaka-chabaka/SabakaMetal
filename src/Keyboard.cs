namespace SabakaMetal;

internal static unsafe class Keyboard
{
    const string Normal =
        "\0\01234567890-=\b\0qwertyuiop[]\r\0asdfghjkl;'`\0\\zxcvbnm,./\0*\0 ";

    const string Shifted =
        "\0\0!@#$%^&*()_+\b\0QWERTYUIOP{}\r\0ASDFGHJKL:\"~\0|ZXCVBNM<>?\0*\0 ";

    static bool _shift;

    public static char ReadKey()
    {
        while (true)
        {
            var code = ReadScanCode();
        
            var released = (code & 0x80) != 0;

            if (code == 0x2A || code == 0x36)
            {
                _shift = true;
                continue;
            }

            if (code == 0xAA || code == 0xB6)
            {
                _shift = false;
                continue;
            }

            if (released) continue;

            var ch = ToChar(code, _shift);
            
            if (ch != '\0')
            {
                return ch;
            }
        }
    }
    
    static byte ReadScanCode()
    {
        while ((Ports.In8(0x64) & 0x01) == 0) { }
        return Ports.In8(0x60);
    }

    static char ToChar(byte code, bool shift)
    {
        if (shift)
        {
            if (code >= Shifted.Length) return '\0';
            
            fixed(char* table = Shifted)
                return table[code];
        }

        if (code >= Normal.Length) return '\0';

        fixed (char* table = Normal)
            return table[code];
    }
}