// ReSharper disable once CheckNamespace
namespace System.Runtime;

internal sealed class RuntimeExportAttribute(string entry) : Attribute;

internal static unsafe class TypeCast
{
    static object CheckCastAny(void* type, object obj) { while (true) ; }
    static object CheckCastInterface(void* type, object obj) { while (true) ; }
    static object CheckCastClass(void* type, object obj) { while (true) ; }
    static object CheckCastClassSpecial(void* type, object obj) { while (true) ; }
    static object IsInstanceOfAny(void* type, object obj) { while (true) ; }
    static object IsInstanceOfInterface(void* type, object obj) { while (true) ; }
    static object IsInstanceOfClass(void* type, object obj) { while (true) ; }
    static bool IsInstanceOfException(void* type, object obj) { while (true) ; }
    static void StelemRef(object[] array, nint index, object obj) { while (true) ; }
    static ref object LdelemaRef(object[] array, nint index, void* type) { while (true) ; }
}