// ReSharper disable once CheckNamespace
namespace System;

public class Object
{ 
    IntPtr _methodTable;
}

public struct Void { }
public abstract class ValueType { }
public abstract class Enum : ValueType { }

public struct Boolean { }
public struct Char { }
public struct SByte { }
public struct Byte { }
public struct Int16 { }
public struct UInt16 { }
public struct Int32 { }
public struct UInt32 { }
public struct Int64 { }
public struct UInt64 { }
public struct IntPtr { }
public struct UIntPtr { }
public struct Single { }
public struct Double { }

public sealed class String { public readonly int Length; }
public abstract class Array { public readonly int Length; }
public abstract class Delegate { }
public abstract class MulticastDelegate : Delegate { }