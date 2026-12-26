// ReSharper disable once CheckNamespace
namespace Internal.Runtime.CompilerHelpers;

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
    static void RhpFallbackFailFast() { while (true) ; }
}

class ThrowHelpers
{
    static void ThrowInvalidProgramException() { while (true) ; }
}