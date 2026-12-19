using System;
using System.Threading;
using RecompOne.Runtime.Memory;

namespace RecompOne.Runtime;

public static class DbzOptions146
{
    private static int _characters, _sp;


    public static bool CharactersPending => Volatile.Read(ref _characters) != 0;
    public static bool SpPending => Volatile.Read(ref _sp) != 0;
    public static void SetCharacters(bool on) => Interlocked.Exchange(ref _characters, on ? 1 : 0);
    public static void SetSp(bool on) => Interlocked.Exchange(ref _sp, on ? 1 : 0);

    // Called on the game thread after the menu's initial progress setup.
    // These two codes change the game's progression flags; they are NOT file edits.
    public static void MenuTick(IMemory m)
    {
        if (CharactersPending && m.ReadU16(0x801FF002u) <= 7)
        {
            if (Interlocked.Exchange(ref _characters, 0) != 0)
            {
                m.WriteU8(0x801FF002u, 7);
                Console.WriteLine("[CHEAT146] roster progression set to 7");
            }
        }
        if (SpPending)
        {
            ushort before = m.ReadU16(0x801FF018u);
            if (before == 1 || before == 7)
            {
                if (Interlocked.Exchange(ref _sp, 0) != 0)
                {
                    if (before == 1) m.WriteU8(0x801FF018u, 7);
                    Console.WriteLine($"[CHEAT146] SP flag {before} -> {m.ReadU16(0x801FF018u)}");
                }
            }
        }
    }

}