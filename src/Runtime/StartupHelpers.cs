// ReSharper disable once CheckNamespace

using SabakaMetal;

namespace Internal.Runtime.CompilerHelpers;

internal struct MethodTable
{
    public uint Flags;
    public uint BaseSize;
}

class StartupCodeHelpers
{
    [System.Runtime.RuntimeExport("RhpReversePInvoke")]
    static void RhpReversePInvoke(System.IntPtr frame) { }
    [System.Runtime.RuntimeExport("RhpReversePInvokeReturn")]
    static void RhpReversePInvokeReturn(System.IntPtr frame) { }
    [System.Runtime.RuntimeExport("RhpPInvoke")]
    static void RhpPInvoke(System.IntPtr frame) { }
    [System.Runtime.RuntimeExport("RhpPInvokeReturn")]
    static void RhpPInvokeReturn(System.IntPtr frame) { }
    [System.Runtime.RuntimeExport("RhpFallbackFailFast")]
    static void RhpFallbackFailFast() { Kernel.Panic("RhpFallbackFailFast"); }

    [System.Runtime.RuntimeExport("RhpNewFast")]
    static unsafe void* RhpNewFast(MethodTable* type)
    {
        var obj = Memory.Alloc(type->BaseSize);
        *(MethodTable**)obj = type;
        return obj;
    }

    [System.Runtime.RuntimeExport("RhpNewArrayFast")]
    internal static unsafe void* RhpNewArrayFast(MethodTable* type, int length)
    {
        var obj = Memory.Alloc(type->BaseSize + (ulong)length * (type->Flags & 0xFFFF));
        *(int*)((byte*)obj + 8) = length;
        return obj;
    }
}

class ThrowHelpers
{
    static void ThrowInvalidProgramException() { Kernel.Panic("InvalidProgram"); }
    static void ThrowIndexOutOfRangeException() => SabakaMetal.Kernel.Panic("IndexOutOfRange");
    static void ThrowOverflowException() => SabakaMetal.Kernel.Panic("Overflow");
}