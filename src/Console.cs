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

    public static void Clear(Color bg = Color.Black)
    {
        Graphics.FillRect(0, 0, Graphics.Width, Graphics.Height, bg);
        _x = 0;
        _y = 0;
    }

    public static char ReadKey() => Keyboard.ReadKey();

    public static void WriteLine() => Write("\r\n");
    
    public static void WriteLine(bool value, Color fg = Color.White, Color bg = Color.Black)
    {
        Write(value, fg, bg);
        WriteLine();
    }

    public static void WriteLine(char* text, Color fg = Color.White, Color bg = Color.Black)
    {
        Write(text, fg, bg);
        WriteLine();
    }

    public static void WriteLine(ulong value, Color fg = Color.White, Color bg = Color.Black)
    {
        Write(value, fg, bg);
        WriteLine();
    }

    public static void WriteLine(string text, Color fg = Color.White, Color bg = Color.Black)
    {
        Write(text, fg, bg);
        Write("\r\n", fg, bg);
    }

    public static void Write(bool value, Color fg = Color.White, Color bg = Color.Black)
    {
        if (value)
        {
            Write("True", fg, bg);
        }
        else
        {
            Write("False", fg, bg);
        }
    }

    public static void Write(string text, Color fg = Color.White, Color bg = Color.Black)
    {
        fixed (char* chars = text)
            Write(chars, fg, bg);
    }

    public static void Write(char* text, Color fg = Color.White, Color bg = Color.Black)
    {
        if (text == null) return;

        for (; *text != '\0'; text++)
            Write(*text, fg, bg);
    }

    public static void Write(char c, Color fg = Color.White, Color bg = Color.Black)
    {
        Serial.Write(c);
        
        switch (c)
        {
            case '\r':
                _x = 0;
                return;
            case '\n':
                NewLine();
                return;
            case '\b':
                if (_x > 0) _x -= Graphics.CharWidth;
                return;
        }

        Graphics.FillRect(_x, _y, Graphics.CharWidth, Graphics.CharHeight, bg);
        Graphics.DrawChar(_x, _y, c, fg);
        _x += Graphics.CharWidth;

        if (_x + Graphics.CharWidth > Graphics.Width)
        {
            _x = 0;
            NewLine();
        }
    }

    static void NewLine()
    {
        _y += Graphics.CharHeight;

        if (_y + Graphics.CharHeight > Graphics.Height)
        {
            Graphics.Scroll();
            _y -= Graphics.CharHeight;
        }
    }

    public static void Write(ulong value, Color fg = Color.White, Color bg = Color.Black)
    {
        fixed (char* chars = _number.Chars)
        {
            int i = 20;
            chars[i] = '\0';

            do
            {
                chars[--i] = (char)('0' + value % 10);
                value /= 10;
            } while (value != 0);

            Write(chars + i, fg, bg);
        }
    }

    public static void WriteHex(ulong value, Color fg = Color.White, Color bg = Color.Black)
    {
        fixed (char* digits = "0123456789ABCDEF")
        fixed (char* chars = _number.Chars)
        {
            int i = 20;
            chars[i] = '\0';

            do
            {
                chars[--i] = digits[value % 16];
                value /= 16;
            } while (value != 0);

            Write("0x", fg, bg);
            Write(chars + i, fg, bg);
        }
    }
}