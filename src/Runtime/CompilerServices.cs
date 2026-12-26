// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices;

public class RuntimeHelpers
{
    public static unsafe int OffsetToStringData => sizeof(IntPtr) + sizeof(int);
}

public static class RuntimeFeature
{
    public const string UnmanagedSignatureCallingConvention = nameof(UnmanagedSignatureCallingConvention);
}