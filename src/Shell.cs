namespace SabakaMetal;

internal unsafe struct CommandBuffer
{
    public fixed char Chars[64];
}

internal class Dog
{
    public int Age;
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
                    Console.Write("\r\n");
                    _buffer.Chars[_length] = '\0';
                    switch (_length)
                    {
                        case 0:
                            break;
                        default:
                        {
                            if (Is("help")) Console.Write("Commands: help, clear, bark, panic, mem, alloc, heap, dog, arr\r\n");
                            else if (Is("clear")) Console.Clear();
                            else if (Is("bark")) Console.Write("Woof!\r\n");
                            else if (Is("panic")) Kernel.Panic("manual panic");
                            else if (Is("mem")) Memory.WriteMap();
                            else if (Is("alloc"))
                            {
                                Console.WriteHex((ulong)Memory.AllocPage());
                                Console.Write("\r\n");
                            }
                            else if (Is("heap"))
                            {
                                Console.WriteHex((ulong)Memory.Alloc(24));
                                Console.Write("\r\n");
                                Console.WriteHex((ulong)Memory.Alloc(24));
                                Console.Write("\r\n");
                            }
                            else if (Is("dog"))
                            {
                                var rex = new Dog();
                                var sharik = new Dog();
                                rex.Age = 3;
                                sharik.Age = 5;
                                
                                Console.WriteNumber((ulong)rex.Age);
                                Console.Write(" ");
                                Console.WriteNumber((ulong)sharik.Age);
                                Console.Write("\r\n");
                            }
                            else if (Is("arr"))
                            {
                                var numbers = new int[10];
                                numbers[0] = 7;
                                numbers[9] = 42;

                                Console.WriteNumber((ulong)numbers[0]);
                                Console.Write(" ");
                                Console.WriteNumber((ulong)numbers[9]);
                                Console.Write(" ");
                                Console.WriteNumber((ulong)numbers.Length);
                                Console.Write("\r\n");
                            }
                            else Console.Write("Unknown command\r\n");
                            break;
                        }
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
                        Console.WriteChar(c);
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