// ReSharper disable once CheckNamespace

using SabakaMetal;

namespace System;

public class Object
{ 
    IntPtr _methodTable;

    public virtual string ToString() => "System.Object";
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

public sealed class String
{
    public readonly int Length;
    char _firstChar;
    
    public static bool operator ==(string a, string b) => Equals(a, b);
    public static bool operator !=(string a, string b) => !Equals(a, b);

    public override string ToString() => this;

    public static unsafe bool Equals(string a, string b)
    {
        if ((object)a == (object)b) return true;
        if ((object)a == null || (object)b == null) return false;
        if (a.Length != b.Length) return false;
        
        fixed (char* p1 = &a._firstChar)
        fixed (char* p2 = &b._firstChar)
        {
            for (int i = 0; i < a.Length; i++)
            {
                if(p1[i] != p2[i]) return false;
            }
            return true;
        }
    }

    public unsafe char this[int index]
    {
        get
        {
            if (index < 0 || index >= Length)
            {
                Kernel.Panic("String index out of range.");
            }

            fixed (char* p = &_firstChar)
                return p[index];
        }
    }

    static unsafe string New(int length)
    {
        object sample = "";
        var type = **(Internal.Runtime.CompilerHelpers.MethodTable***)&sample;

        void* obj = Internal.Runtime.CompilerHelpers.StartupCodeHelpers.RhpNewArrayFast(type, length + 1);
        *(int*)((byte*)obj + 8) = length;

        return *(string*)&obj;
    }
    
    public static unsafe string Concat(string a, string b)
    {
        int lengthA = (object)a == null ? 0 : a.Length;
        int lengthB = (object)b == null ? 0 : b.Length;

        string result = New(lengthA + lengthB);

        fixed (char* r = &result._firstChar)
        {
            if (lengthA > 0)
            {
                fixed (char* pa = &a._firstChar)
                    for (int i = 0; i < lengthA; i++)
                        r[i] = pa[i];
            }

            if (lengthB > 0)
            {
                fixed (char* pb = &b._firstChar)
                    for (int i = 0; i < lengthB; i++)
                        r[lengthA + i] = pb[i];
            }
        }

        return result;
    }

    public static unsafe string FromChars(char* source, int length)
    { 
        string result = New(length);

        fixed (char* r = &result._firstChar)
        {
            for (int i = 0; i < length; i++)
                r[i] = source[i];
        }
        
        return result;
    }
}
public abstract class Array { public readonly int Length; }
public abstract class Delegate { }
public abstract class MulticastDelegate : Delegate { }

public sealed class RuntimeType { }