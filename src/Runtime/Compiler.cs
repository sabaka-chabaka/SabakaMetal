// ReSharper disable once CheckNamespace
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
    static void BulkMoveWithWriteBarrier(ref byte dest, ref byte src, ulong count) { while (true) ; }
}

static class SpanHelpers
{
    static void Memmove(ref byte dest, ref byte src, nuint len) { while (true) ; }
    static void Fill<T>(ref T dest, nuint count, T value) { while (true) ; }
    static void ClearWithoutReferences(ref byte dest, nuint len) { while (true) ; }
}