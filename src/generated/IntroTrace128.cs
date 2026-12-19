using System;
using RecompOne.Runtime.Context;
using RecompOne.Runtime.Memory;
namespace Recompiled;
internal static class IntroTrace128
{
    private static int _main, _movie;
    internal static void Note(string module, string stage, PSMemory mem, CpuContext c, uint ptr)
    {
        bool main = module == "main";
        int seq = main ? ++_main : ++_movie;
        if (seq > 160) return;
        try
        {
            uint b = mem.ReadU32(main ? 0x800B38D4u : 0x800A5E54u);
            uint n = mem.ReadU32(main ? 0x800B39A0u : 0x800A5E5Cu);
            uint read = mem.ReadU32(main ? 0x800B3038u : 0x800A5E40u);
            ulong start = (ulong)b + (ulong)n * 32u;
            ulong end = start + (ulong)n * 2016u;
            bool valid = n > 0 && n <= 1024 && read < n && (ulong)ptr >= start && (ulong)ptr < end && ((ulong)ptr - start) % 2016u == 0;
            uint state = 0xFFFFFFFFu;
            if (b >= 0x80000000u && b < 0x80200000u && n <= 1024 && read < n && (ulong)b + (ulong)read * 32u + 2 <= 0x80200000u)
                state = mem.ReadU16(b + read * 32u);
            Console.WriteLine($"[INTRO128] {module} {stage} seq={seq} vb={RecompOne.Runtime.Interrupts.VBlankCount} ptr={ptr:X8} base={b:X8} count={n} read={read} state={state:X4} valid={valid} S1={c.S1:X8} SP={c.SP:X8} RA={c.RA:X8} V0={c.V0:X8} A1={c.A1:X8}");
        }
        catch (Exception ex) { Console.WriteLine("[INTRO128] trace read failed: " + ex.Message); }
    }
}