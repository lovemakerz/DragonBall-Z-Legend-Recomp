using System;
using System.Collections.Generic;
namespace Recompiled;
internal static class MenuAudio130
{
    private static readonly Dictionary<string, int> Counts = new();
    internal static void Note(string name, uint a0, uint a1, uint a2, uint ra)
    {
        int count = Counts.GetValueOrDefault(name);
        if (count >= 12) return;
        Counts[name] = count + 1;
        Console.WriteLine($"[MENU130] {name} A0={a0:X8} A1={a1:X8} A2={a2:X8} RA={ra:X8}");
    }
}