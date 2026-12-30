using SabakaMetal.Uefi;

namespace SabakaMetal;

internal struct MemoryDescriptor
{
    public uint Type;
    public ulong PhysicalStart;
    public ulong VirtualStart;
    public ulong NumberOfPages;
    public ulong Attribute;
}

internal unsafe struct MapBuffer
{
    public fixed ulong Data[2048];
}

internal static unsafe class Memory
{
    static MapBuffer _map;
    static ulong _size;
    static ulong _descSize;

    static ulong _next;
    static ulong _end;
    static ulong _heapNext;
    static ulong _heapEnd;
    static ulong _heapStart;

    public static void ExitBootServices(void* imageHandle, SystemTable* table)
    {
        ulong size = 16384;
        ulong key, descSize;
        uint version;

        fixed (ulong* map = _map.Data)
        {
            Kernel.Check(table->BootServices->GetMemoryMap(&size, map, &key, &descSize, &version));
            
            Kernel.Check(table->BootServices->ExitBootServices(imageHandle, key));
        }

        _size = size;
        _descSize = descSize;
    }

    public static void WriteMap()
    {
        fixed (ulong* map = _map.Data)
        {
            ulong freePages = 0;
            
            for (ulong offset = 0; offset < _size; offset += _descSize)
            {
                var entry = (MemoryDescriptor*)((byte*)map + offset);
                if (entry->Type == 7) freePages += entry->NumberOfPages;
                Console.WriteNumber(entry->Type);
                Console.WriteChar(' ');
                Console.WriteHex(entry->PhysicalStart);
                Console.WriteChar(' ');
                Console.WriteNumber(entry->NumberOfPages);
                Console.Write("\r\n");
            }
            
            Console.Write("Free MB: ");
            Console.WriteNumber(freePages * 4096 / 1024 / 1024);
            Console.Write("\r\n");
        }
    }

    public static void WriteStats()
    {
        ulong freePages = 0;

        fixed (ulong* map = _map.Data)
        {
            for (ulong offset = 0; offset < _size; offset += _descSize)
            {
                var entry = (MemoryDescriptor*)((byte*)map + offset);
                if (entry->Type == 7) freePages += entry->NumberOfPages;
            }
        }

        ulong used = _heapNext - _heapStart;
        ulong total = _heapEnd - _heapStart;

        Console.Write("Total free: ");
        Console.WriteNumber(freePages * 4096 / 1024 / 1024);
        Console.Write(" MB\r\n");

        Console.Write("Allocator:  ");
        Console.WriteNumber((_end - _next) / 1024 / 1024);
        Console.Write(" MB left\r\n");

        Console.Write("Heap:       ");
        Console.WriteNumber(used);
        Console.Write(" B used of ");
        Console.WriteNumber(total / 1024);
        Console.Write(" KB\r\n");
    }
    
    public static void InitAllocator()
    {
        fixed (ulong* map = _map.Data)
        {
            ulong best = 0;

            for (ulong offset = 0; offset < _size; offset += _descSize)
            {
                var entry = (MemoryDescriptor*)((byte*)map + offset);
                if (entry->Type == 7 && entry->NumberOfPages > best)
                {
                    best = entry->NumberOfPages;
                    _next = entry->PhysicalStart;
                    _end = entry->PhysicalStart + entry->NumberOfPages * 4096; 
                }
            }
        }
    }

    public static void* AllocPage()
    {
        if (_next >= _end)
        {
            Kernel.Panic("Out of memory.");
        }

        ulong page = _next;
        _next += 4096;
        return (void*)page;
    }

    public static void InitHeap()
    {
        _heapNext = _next;
        _heapStart = _next;
        _heapEnd = _next + 1024 * 4096;
        _next = _heapEnd;
        if (_heapEnd > _end) Kernel.Panic("Heap overflow");
    }
    
    public static void* Alloc(ulong size)
    {
        size = (size + 7) & ~7UL;

        if (_heapNext + size > _heapEnd)
        {
            Kernel.Panic("Heap overflow");
        }

        byte* result = (byte*)_heapNext;
        _heapNext += size;

        for (ulong i = 0; i < size; i++)
            result![i] = 0;

        return result;
    }
}