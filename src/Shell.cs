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
        Console.Write("> ");

        while (true)
        {
            char c = Console.ReadKey();

            switch (c)
            {
                case '\r':
                    Console.WriteLine();

                    fixed (char* p = _buffer.Chars)
                    {
                        string input = string.FromChars(p, _length);
                        
                        if (input == "") { }
                        else if (input == "help") Console.WriteLine("Commands: help, clear, mem, memmap, echo");
                        else if (input == "clear") Console.Clear();
                        else if (input == "mem") Memory.WriteStats();
                        else if (input == "memmap") Memory.WriteMap();
                        else if (StartsWith(input, "echo ")) Console.WriteLine(input.Substring("echo ".Length));
                        else Console.WriteLine("Unknown command");
                    }

                    _length = 0;
                    Console.Write("> ");
                    break;
                case '\b':
                    if (_length > 0)
                    {
                        _length--;
                        Console.Write("\b \b");
                    }
                    break;
                default:
                    if (c >= 32 && c <= 126 && _length < 63)
                    {
                        _buffer.Chars[_length] = c;
                        _length++;
                        Console.Write(c);
                    }
                    break;
            }
        }
    }
    
    static bool StartsWith(string text, string prefix) =>
        text.Length >= prefix.Length && text.Substring(0, prefix.Length) == prefix;
}