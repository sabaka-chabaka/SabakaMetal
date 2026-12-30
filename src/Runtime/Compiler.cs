// ReSharper disable once CheckNamespace

using SabakaMetal;

namespace System;

public class Attribute { }
public enum AttributeTargets { }
public sealed class AttributeUsageAttribute : Attribute
{
    public AttributeUsageAttribute(AttributeTargets validOn) { }
    public bool AllowMultiple { get; set; }
    public bool Inherited { get; set; }
}

public struct Nullable<T> where T : struct { }
public struct RuntimeTypeHandle { }
public struct RuntimeMethodHandle { }
public struct RuntimeFieldHandle { }
public class AppContext { public static void SetData(string s, object o) { } }

class Array<T> : Array { }

public static class Buffer
{
    static void BulkMoveWithWriteBarrier(ref byte dest, ref byte src, ulong count) { Kernel.Panic("BulkMoveWithWriteBarrier"); }
}

static class SpanHelpers
{
    static unsafe void Memmove(ref byte dest, ref byte src, nuint len)
    {
        fixed (byte* d = &dest)
        fixed (byte* s = &src)
        {
            if (d < s)
            {
                for (nuint i = 0; i < len; i++)
                    d[i] = s[i];
            }
            else
            {
                for (nuint i = len; i > 0; i--)
                    d[i - 1] = s[i - 1];
            }
        }
    }
    static void Fill<T>(ref T dest, nuint count, T value) { Kernel.Panic("Fill"); }
    static void ClearWithoutReferences(ref byte dest, nuint len) { Kernel.Panic("ClearWithoutReferences"); }
}