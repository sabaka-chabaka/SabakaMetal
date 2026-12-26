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
                    switch (_length)
                    {
                        case 0:
                            break;
                        default:
                        {
                            if (Is("help")) Console.Print("Commands: help, clear, bark, panic\r\n");
                            else if (Is("clear")) Console.Clear();
                            else if (Is("bark")) Console.Print("Woof!\r\n");
                            else if (Is("panic")) Kernel.Panic("manual panic");
                            else Console.Print("Unknown command\r\n");
                            break;
                        }
                    }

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

    static bool Is(string command)
    {
        fixed (char* c = command)
        {
            int i = 0;

            while (c[i] != '\0' && _buffer.Chars[i] == c[i]) i++;

            return _buffer.Chars[i] == c[i];
        }
    }
}