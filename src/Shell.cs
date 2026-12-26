namespace SabakaMetal;

internal unsafe struct CommandBuffer
{
    public fixed char Chars[64];
}

internal static unsafe class Shell
{
    static CommandBuffer _buffer;
    static int _length;

    public static void Run()
    {
        Console.Print("> ");

        while (true)
        {
            char c = Console.ReadKey();

            switch (c)
            {
                case '\r':
                    Console.Print("\r\n");
                    _buffer.Chars[_length] = '\0';
                    fixed (char* p = _buffer.Chars)
                        Console.Print(p);
                    Console.Print("\r\n");
                    _length = 0;
                    Console.Print("> ");
                    break;
                case '\b':
                    if (_length > 0)
                    {
                        _length--;
                        Console.Print("\b \b");
                    }
                    break;
                default:
                    if (c >= 32 && c <= 126 && _length < 63)
                    {
                        _buffer.Chars[_length] = c;
                        _length++;
                        Console.PrintChar(c);
                    }
                    break;
            }
        }
    }
}