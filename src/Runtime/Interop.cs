// ReSharper disable once CheckNamespace
namespace System.Runtime;

internal sealed class RuntimeExportAttribute(string entry) : Attribute;
internal sealed class RuntimeImportAttribute(string entry) : Attribute;

internal static unsafe class TypeCast
{
    private static void Fail(string name) => SabakaMetal.Kernel.Panic(name);

    static object CheckCastAny(void* type, object obj) { Fail("CheckCastAny"); while (true) ; }
    static object CheckCastInterface(void* type, object obj) { Fail("CheckCastInterface"); while (true) ; }
    static object CheckCastClass(void* type, object obj) { Fail("CheckCastClass"); while (true) ; }
    static object CheckCastClassSpecial(void* type, object obj) { Fail("CheckCastClassSpecial"); while (true) ; }
    static object IsInstanceOfAny(void* type, object obj) { Fail("IsInstanceOfAny"); while (true) ; }
    static object IsInstanceOfInterface(void* type, object obj) { Fail("IsInstanceOfInterface"); while (true) ; }
    static object IsInstanceOfClass(void* type, object obj) { Fail("IsInstanceOfClass"); while (true) ; }
    static bool IsInstanceOfException(void* type, object obj) { Fail("IsInstanceOfException"); while (true) ; }
    static void StelemRef(object[] array, nint index, object obj) { Fail("StelemRef"); while (true) ; }
    static ref object LdelemaRef(object[] array, nint index, void* type) { Fail("LdelemaRef"); while (true) ; }
}