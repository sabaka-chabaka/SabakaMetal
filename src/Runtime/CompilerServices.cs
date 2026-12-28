// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices;

public enum MethodImplOptions { InternalCall = 0x1000 }

public sealed class MethodImplAttribute(MethodImplOptions options) : Attribute;

public class RuntimeHelpers
{
    public static unsafe int OffsetToStringData => sizeof(IntPtr) + sizeof(int);
}

public static class RuntimeFeature
{
    public const string UnmanagedSignatureCallingConvention = nameof(UnmanagedSignatureCallingConvention);
}