using RecompOne.Runtime.Memory;
namespace Recompiled;
internal static class StreamTrace
{
    private static int _headers, _full, _free;
    internal static void FreeRing(PSMemory mem, uint ptr)
    {
        if (_free++ >= 100) return;
        Console.WriteLine($"[STRFREE] ptr={ptr:X8} base={mem.ReadU32(0x800B38D4u):X8} count={mem.ReadU32(0x800B39A0u)} read={mem.ReadU32(0x800B3038u)} write={mem.ReadU32(0x800B302Cu)}");
    }
    internal static void Header(PSMemory mem, uint addr)
    {
        if (_headers++ >= 100 || addr == 0) return;
        Console.WriteLine($"[STR] header={mem.ReadU16(addr):X4} type={mem.ReadU16(addr + 2):X4} chunk={mem.ReadU16(addr + 4)} frame={mem.ReadU16(addr + 8)} expectedType={mem.ReadU32(0x800B17D0u)}");
    }
    internal static void RingFull(uint value)
    {
        if (_full++ < 40) Console.WriteLine($"[STR] ring busy state={value:X}");
    }
}