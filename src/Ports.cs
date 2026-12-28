using System.Runtime;
using System.Runtime.CompilerServices;

namespace SabakaMetal;

internal static class Ports
{
    [MethodImpl(MethodImplOptions.InternalCall)]
    [RuntimeImport("Out8")]
    public static extern void Out8(ushort port, byte value);
    
    [MethodImpl(MethodImplOptions.InternalCall)]
    [RuntimeImport("In8")]
    public static extern byte In8(ushort port);
}