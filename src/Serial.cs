namespace SabakaMetal;

internal static class Serial
{
    public static void Write(char c)
    {
        while ((Ports.In8(0x3FD) & 0x20) == 0) { }
        Ports.Out8(0x3F8, (byte)c);
    }
}