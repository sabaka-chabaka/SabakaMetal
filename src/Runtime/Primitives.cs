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

public struct Boolean
{
    public override string ToString() => this ? "True" : "False";
}

public struct Char
{
    public override unsafe string ToString()
    {
        fixed (char* c = &this)
        {
            return string.FromChars(c, 1);
        }
    }
}

public struct SByte
{
    public override string ToString()
    {
        return ((long)this).ToString();
    }
}

public struct Byte
{
    public override string ToString()
    {
        return ((ulong)this).ToString();
    }
}

public struct Int16
{
    public override string ToString()
    {
        return ((long)this).ToString();
    }
}

public struct UInt16
{
    public override string ToString()
    {
        return ((ulong)this).ToString();
    }
}

public struct Int32
{
    public override string ToString()
    {
        return ((long)this).ToString();
    }
}

public struct UInt32
{
    public override string ToString()
    {
        return ((ulong)this).ToString();
    }
}

public struct Int64
{
    public override unsafe string ToString()
    {
        long value = this;
        bool isNegative = value < 0;
        ulong abs = isNegative ? 0UL - (ulong)value : (ulong)value;

        var chars = new char[21];

        fixed (char* p = chars)
        {
            int i = 21;

            do
            {
                p[--i] = (char)('0' + abs % 10);
                abs /= 10;
            } while (abs != 0);

            if (isNegative) p[--i] = '-';

            return string.FromChars(p + i, 21 - i);
        }
    }
}

public struct UInt64
{
    public override unsafe string ToString()
    {
        ulong value = this;
        var chars = new char[20];

        fixed (char* p = chars)
        {
            int i = 20;

            do
            {
                p[--i] = (char)('0' + value % 10);
                value /= 10;
            } while (value != 0);

            return string.FromChars(p + i, 20 - i);
        }
    }
}
public struct IntPtr
{
    public override unsafe string ToString()
    {
        fixed (IntPtr* p = &this)
            return (*(long*)p).ToString();
    }
}

public struct UIntPtr
{
    public override unsafe string ToString()
    {
        fixed (UIntPtr* p = &this)
            return (*(ulong*)p).ToString();
    }
}

public struct Single
{
    public override string ToString() => ((double)this).ToString();
}

public struct Double
{
    public override string ToString()
    {
        double value = this;
        if (value != value) return "NaN";

        bool negative = value < 0;
        if (negative) value = -value;
        if (value > 1e18) return negative ? "-TooBig" : "TooBig";

        ulong whole = (ulong)value;
        ulong frac = (ulong)((value - whole) * 1000 + 0.5);
        if (frac >= 1000) { whole++; frac -= 1000; }

        string zeros = frac < 10 ? "00" : frac < 100 ? "0" : "";
        string result = whole.ToString() + "." + zeros + frac.ToString();

        return negative ? "-" + result : result;
    }
}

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
    
    public static string Concat(string a, string b, string c) => Concat(Concat(a, b), c);

    public static string Concat(string a, string b, string c, string d) => Concat(Concat(a, b), Concat(c, d));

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

    public bool StartsWith(string prefix) =>
        Length >= prefix.Length && Substring(0, prefix.Length) == prefix;

    public string Substring(int start) => Substring(start, Length - start);
    
    public unsafe string Substring(int start, int length)
    {
        if (start < 0 || start > Length)
            Kernel.Panic("String start out of range.");

        if (length < 0 || length > Length - start)
            Kernel.Panic("String length out of range.");

        if (length == 0) return "";
        if (start == 0 && length == Length) return this;

        fixed (char* r = &_firstChar)
            return FromChars(r + start, length);
    }
}
public abstract class Array
{
    public readonly int Length;

    public override string ToString() => "Array[" + Length + "]";
}
public abstract class Delegate { }
public abstract class MulticastDelegate : Delegate { }

public sealed class RuntimeType { }