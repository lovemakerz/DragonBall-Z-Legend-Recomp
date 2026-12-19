using RecompOne.Runtime.Context;
using RecompOne.Runtime.Dispatch;
using RecompOne.Runtime.Memory;

namespace Recompiled;

public static partial class Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie
{
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800209FC(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.RA = 0x80020A0Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.__main_movie(c, m);
        c.RA = 0x80020A14u;
        Dispatcher.Call(c, m, 0x8002AB00u);
        c.RA = 0x80020A1Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdInit_movie(c, m);
        c.RA = 0x80020A24u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.PadInit_movie(c, m);
        c.RA = 0x80020A2Cu;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80022568(c, m);
        c.RA = 0x80020A34u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetGraphDebug_movie(c, m);
        c.A0 = 0u | 0x03C0u;
        c.RA = 0x80020A40u;
        c.A1 = 0u | 0x0100u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.FntLoad_movie(c, m);
        c.A0 = 0u | 0x0020u;
        c.A1 = 0u | 0x0020u;
        c.V0 = 0u | 0x0200u;
        c.A2 = 0u | 0x0140u;
        c.A3 = 0u | 0x00C8u;
        mem.WriteU32((c.SP + 0x10u), 0u);
        c.RA = 0x80020A60u;
        mem.WriteU32((c.SP + 0x14u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025290(c, m);
        c.RA = 0x80020A68u;
        c.A0 = c.V0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDumpFnt_movie(c, m);
        c.V0 = 0u | 0x001Eu;
        mem.WriteU32((c.GP + 0x1Cu), c.V0);
        L80020A70: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80020A78u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020A90(c, m);
        goto L80020A70;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80020A90(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0xE0u;
        mem.WriteU32((c.SP + 0xD0u), c.S0);
        c.S0 = 0xFFFFFFFFu;
        mem.WriteU32((c.SP + 0xDCu), c.RA);
        mem.WriteU32((c.SP + 0xD8u), c.S2);
        mem.WriteU32((c.SP + 0xD4u), c.S1);
        L80020AA8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A1 = 0x80020000u;
        c.A1 = c.A1 + 0x0u;
        c.RA = 0x80020AB8u;
        c.A0 = c.SP + 0xB0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800268AC(c, m);
        if (c.V0 == 0u) {
            goto L80020AA8;
        }
        if (c.V0 == c.S0) {
            c.A1 = 0u;
            goto L80020AA8;
        }
        c.A1 = 0u;
        c.V0 = 0x80090000u;
        c.V0 = c.V0 - 0x23D0u;
        c.A0 = c.V0;
        c.A2 = 0u;
        c.A3 = 0u;
        c.S1 = c.V0;
        c.V1 = mem.ReadU8((c.SP + 0xB0u));
        c.T0 = mem.ReadU8((c.SP + 0xB1u));
        c.T1 = mem.ReadU8((c.SP + 0xB2u));
        c.V0 = 0u | 0x00F0u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        mem.WriteU8((c.GP + 0x8u), (byte)c.V1);
        mem.WriteU8((c.GP + 0x9u), (byte)c.T0);
        mem.WriteU8((c.GP + 0xAu), (byte)c.T1);
        c.RA = 0x80020B08u;
        c.S2 = c.SP + 0x30u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020D58(c, m);
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0xE8u;
        c.A1 = 0x80020000u;
        c.A1 = c.A1 + 0xE64u;
        c.RA = 0x80020B20u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020DCC(c, m);
        c.RA = 0x80020B28u;
        c.A0 = c.S1;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020F98(c, m);
        L80020B28: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32((c.GP + 0xCu));
        if (c.V0 != 0u) {
            goto L80020B94;
        }
        c.V0 = 0x80090000u;
        c.V0 = mem.ReadU32((c.V0 - 0x23C8u));
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 + c.S1;
        c.A0 = mem.ReadU32(c.V0);
        c.RA = 0x80020B58u;
        c.A1 = 0u | 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DecDCTin_movie(c, m);
        c.V1 = (uint)(short)mem.ReadU16((c.S1 + 0x28u));
        c.V0 = (uint)(short)mem.ReadU16((c.S1 + 0x2Au));
        { var _r = (long)(int)c.V1 * (int)c.V0; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.A0 = mem.ReadU32((c.S1 + 0xCu));
        c.A1 = c.LO;
        c.V0 = c.A1 >> 31;
        c.A1 = c.A1 + c.V0;
        c.RA = 0x80020B80u;
        c.A1 = (uint)((int)c.A1 >> 1);
        Dispatcher.Call(c, m, 0x8002165Cu);
        c.RA = 0x80020B88u;
        c.A0 = c.S1;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020F98(c, m);
        c.A0 = c.S1;
        c.RA = 0x80020B94u;
        c.A1 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021164(c, m);
        L80020B94: ;
        c.RA = 0x80020B9Cu;
        c.A0 = 0u | 0x0004u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.S0 = 0x80090000u;
        c.S0 = mem.ReadU32((c.S0 - 0x23B0u));
        c.S0 = c.S0 < 0x00000001u ? 1u : 0u;
        c.S0 = c.S0 << 3;
        c.At = 0x80090000u;
        c.At = c.At - 0x23C0u;
        c.At = c.At + c.S0;
        c.A1 = (uint)(short)mem.ReadU16(c.At);
        c.At = 0x80090000u;
        c.At = c.At - 0x23BEu;
        c.At = c.At + c.S0;
        c.A2 = (uint)(short)mem.ReadU16(c.At);
        c.At = 0x80090000u;
        c.At = c.At - 0x23BCu;
        c.At = c.At + c.S0;
        c.A3 = (uint)(short)mem.ReadU16(c.At);
        c.At = 0x80090000u;
        c.At = c.At - 0x23BAu;
        c.At = c.At + c.S0;
        c.V0 = (uint)(short)mem.ReadU16(c.At);
        c.A0 = c.SP + 0x18u;
        c.RA = 0x80020BFCu;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDefDispEnv_movie(c, m);
        c.At = 0x80090000u;
        c.At = c.At - 0x23C0u;
        c.At = c.At + c.S0;
        c.A1 = (uint)(short)mem.ReadU16(c.At);
        c.At = 0x80090000u;
        c.At = c.At - 0x23BEu;
        c.At = c.At + c.S0;
        c.A2 = (uint)(short)mem.ReadU16(c.At);
        c.At = 0x80090000u;
        c.At = c.At - 0x23BCu;
        c.At = c.At + c.S0;
        c.A3 = (uint)(short)mem.ReadU16(c.At);
        c.At = 0x80090000u;
        c.At = c.At - 0x23BAu;
        c.At = c.At + c.S0;
        c.V0 = (uint)(short)mem.ReadU16(c.At);
        c.A0 = c.S2;
        c.RA = 0x80020C48u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002657C(c, m);
        c.V0 = 0x55550000u;
        c.V1 = (uint)(short)mem.ReadU16((c.SP + 0x1Cu));
        c.V0 = c.V0 | 0x5556u;
        c.V1 = c.V1 << 1;
        { var _r = (long)(int)c.V1 * (int)c.V0; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.A0 = c.SP + 0x18u;
        c.V0 = 0u | 0x0001u;
        c.V1 = (uint)((int)c.V1 >> 31);
        mem.WriteU8((c.SP + 0x29u), (byte)c.V0);
        c.V0 = c.HI;
        c.V0 = c.V0 - c.V1;
        c.RA = 0x80020C7Cu;
        mem.WriteU16((c.SP + 0x1Cu), (ushort)c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800230DC(c, m);
        c.RA = 0x80020C84u;
        c.A0 = c.S2;
        Dispatcher.Call(c, m, 0x80022FE0u);
        c.RA = 0x80020C8Cu;
        c.A0 = 0u | 0x0001u;
        Dispatcher.Call(c, m, 0x8002296Cu);
        c.V1 = mem.ReadU32((c.GP + 0xCu));
        c.V0 = 0u | 0x0003u;
        if (c.V1 == c.V0) {
            c.V0 = 0u | 0x0001u;
            goto L80020CE4;
        }
        c.V0 = 0u | 0x0001u;
        if (c.V1 != c.V0) {
            c.V0 = 0xFFFFFFFFu;
            goto L80020CD0;
        }
        c.V0 = 0xFFFFFFFFu;
        c.V1 = mem.ReadU32((c.GP + 0x1Cu));
        c.V1 = c.V1 - 0x1u;
        mem.WriteU32((c.GP + 0x1Cu), c.V1);
        if (c.V1 == c.V0) {
            goto L80020CE4;
        }
        c.RA = 0x80020CC4u;
        c.A0 = 0u | 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.PadRead_movie(c, m);
        c.V0 = c.V0 & 0x0800u;
        if (c.V0 != 0u) {
            goto L80020CE4;
        }
        L80020CD0: ;
        c.RA = 0x80020CD8u;
        c.A0 = 0u | 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.PadRead_movie(c, m);
        c.V0 = c.V0 & 0x0800u;
        if (c.V0 == 0u) {
            goto L80020B28;
        }
        L80020CE4: ;
        c.RA = 0x80020CECu;
        c.A0 = 0u;
        Dispatcher.Call(c, m, 0x8002296Cu);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x14u;
        c.RA = 0x80020CFCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021274(c, m);
        c.V0 = 0u | 0x0080u;
        mem.WriteU8((c.SP + 0xC8u), (byte)c.V0);
        c.A0 = 0u | 0x000Eu;
        c.A1 = c.SP + 0xC8u;
        c.RA = 0x80020D14u;
        c.A2 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027714(c, m);
        c.RA = 0x80020D1Cu;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800216E0(c, m);
        c.RA = 0x80020D24u;
        c.A0 = 0u;
        Dispatcher.Call(c, m, 0x800278B0u);
        c.RA = 0x80020D2Cu;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027460(c, m);
        c.A0 = 0u | 0x0009u;
        c.A1 = 0u;
        c.RA = 0x80020D3Cu;
        c.A2 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027714(c, m);
        c.RA = mem.ReadU32((c.SP + 0xDCu));
        c.S2 = mem.ReadU32((c.SP + 0xD8u));
        c.S1 = mem.ReadU32((c.SP + 0xD4u));
        c.S0 = mem.ReadU32((c.SP + 0xD0u));
        c.SP = c.SP + 0xE0u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80020D58(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0xD0u;
        mem.WriteU32(c.A0, c.V0);
        c.V0 = 0x80060000u;
        c.V0 = c.V0 + 0x5730u;
        mem.WriteU32((c.A0 + 0x4u), c.V0);
        c.V0 = 0x80090000u;
        c.V0 = c.V0 - 0x50D0u;
        mem.WriteU32((c.A0 + 0xCu), c.V0);
        c.V0 = 0u | 0x03C0u;
        c.V1 = 0u | 0x00F0u;
        mem.WriteU32((c.A0 + 0x8u), 0u);
        mem.WriteU32((c.A0 + 0x20u), 0u);
        mem.WriteU32((c.A0 + 0x2Cu), 0u);
        mem.WriteU16((c.A0 + 0x10u), (ushort)c.A1);
        mem.WriteU16((c.A0 + 0x12u), (ushort)c.A2);
        mem.WriteU16((c.A0 + 0x14u), (ushort)c.V0);
        mem.WriteU16((c.A0 + 0x16u), (ushort)c.V1);
        mem.WriteU16((c.A0 + 0x18u), (ushort)c.A3);
        mem.WriteU16((c.A0 + 0x1Cu), (ushort)c.V0);
        mem.WriteU16((c.A0 + 0x1Eu), (ushort)c.V1);
        mem.WriteU16((c.A0 + 0x24u), (ushort)c.A1);
        mem.WriteU16((c.A0 + 0x26u), (ushort)c.A2);
        c.A1 = mem.ReadU32((c.SP + 0x10u));
        c.V0 = 0u | 0x0018u;
        mem.WriteU16((c.A0 + 0x28u), (ushort)c.V0);
        mem.WriteU16((c.A0 + 0x2Au), (ushort)c.V1);
        mem.WriteU16((c.A0 + 0x1Au), (ushort)c.A1);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80020DCC(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A1;
        mem.WriteU32((c.SP + 0x20u), c.RA);
        c.RA = 0x80020DECu;
        c.A0 = 0u;
        Dispatcher.Call(c, m, 0x800214B0u);
        mem.WriteU32((c.GP + 0xCu), 0u);
        c.RA = 0x80020DF8u;
        c.A0 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800216E0(c, m);
        c.A0 = 0x80090000u;
        c.A0 = c.A0 - 0x23A0u;
        c.RA = 0x80020E08u;
        c.A1 = 0u | 0x0020u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StSetRing_movie(c, m);
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u | 0x0001u;
        c.A2 = 0xFFFFFFFFu;
        c.A3 = 0u;
        c.RA = 0x80020E20u;
        mem.WriteU32((c.SP + 0x10u), 0u);
        Dispatcher.Call(c, m, 0x80026824u);
        c.RA = 0x80020E28u;
        c.A0 = c.S1;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021228(c, m);
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0xDCu;
        c.V0 = 0u | 0x0080u;
        mem.WriteU8((c.GP + 0x14u), (byte)c.V0);
        mem.WriteU8((c.GP + 0x15u), (byte)0u);
        mem.WriteU8((c.GP + 0x16u), (byte)c.V0);
        mem.WriteU8((c.GP + 0x17u), (byte)0u);
        c.RA = 0x80020E4Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdMix_movie(c, m);
        c.RA = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80020E64(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x45F4u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        if (c.V0 == 0u) {
            mem.WriteU32((c.SP + 0x10u), c.S0);
            goto L80020E8C;
        }
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.RA = 0x80020E84u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CF0(c, m);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45F4u), 0u);
        L80020E8C: ;
        c.S0 = 0x80090000u;
        c.S0 = c.S0 - 0x23ACu;
        c.A1 = 0x80090000u;
        c.A1 = mem.ReadU32((c.A1 - 0x23C4u));
        c.RA = 0x80020EA4u;
        c.A0 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.LoadImage_movie(c, m);
        c.V0 = mem.ReadU16(c.S0);
        c.A2 = 0x80090000u;
        c.A2 = mem.ReadU16((c.A2 - 0x23A8u));
        c.V0 = c.V0 + c.A2;
        mem.WriteU16(c.S0, (ushort)c.V0);
        c.A1 = 0x80090000u;
        c.A1 = mem.ReadU32((c.A1 - 0x23B0u));
        c.V0 = c.V0 << 16;
        c.A0 = c.A1 << 3;
        c.At = 0x80090000u;
        c.At = c.At - 0x23C0u;
        c.At = c.At + c.A0;
        c.V1 = (uint)(short)mem.ReadU16(c.At);
        c.At = 0x80090000u;
        c.At = c.At - 0x23BCu;
        c.At = c.At + c.A0;
        c.A0 = (uint)(short)mem.ReadU16(c.At);
        c.V0 = (uint)((int)c.V0 >> 16);
        c.V1 = c.V1 + c.A0;
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.A2 << 16;
            goto L80020F34;
        }
        c.V0 = c.A2 << 16;
        c.V1 = 0x80090000u;
        c.V1 = (uint)(short)mem.ReadU16((c.V1 - 0x23A6u));
        c.V0 = (uint)((int)c.V0 >> 16);
        { var _r = (long)(int)c.V0 * (int)c.V1; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.A0 = 0x80090000u;
        c.A0 = mem.ReadU32((c.A0 - 0x23C4u));
        c.A1 = c.LO;
        c.V0 = c.A1 >> 31;
        c.A1 = c.A1 + c.V0;
        c.RA = 0x80020F2Cu;
        c.A1 = (uint)((int)c.A1 >> 1);
        Dispatcher.Call(c, m, 0x8002165Cu);
        goto L80020F84;
        L80020F34: ;
        c.V0 = 0u | 0x0001u;
        c.At = 0x80090000u;
        mem.WriteU32((c.At - 0x23A4u), c.V0);
        c.V0 = c.A1 < 0x00000001u ? 1u : 0u;
        c.At = 0x80090000u;
        mem.WriteU32((c.At - 0x23B0u), c.V0);
        c.V0 = c.V0 << 3;
        c.At = 0x80090000u;
        c.At = c.At - 0x23C0u;
        c.At = c.At + c.V0;
        c.V1 = mem.ReadU16(c.At);
        mem.WriteU16(c.S0, (ushort)c.V1);
        c.At = 0x80090000u;
        c.At = c.At - 0x23BEu;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU16(c.At);
        c.At = 0x80090000u;
        mem.WriteU16((c.At - 0x23AAu), (ushort)c.V0);
        L80020F84: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80020F98(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = 0x00800000u;
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        mem.WriteU32((c.SP + 0x14u), c.S1);
        L80020FB4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80020FBCu;
        c.A0 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021020(c, m);
        c.S1 = c.V0;
        if (c.S1 == 0u) {
            c.S2 = c.S2 - 0x1u;
            goto L80020FFC;
        }
        c.S2 = c.S2 - 0x1u;
        c.V0 = mem.ReadU32((c.S0 + 0x8u));
        c.V0 = c.V0 < 0x00000001u ? 1u : 0u;
        mem.WriteU32((c.S0 + 0x8u), c.V0);
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 + c.S0;
        c.A1 = mem.ReadU32(c.V0);
        c.RA = 0x80020FECu;
        c.A0 = c.S1;
        Recompiled.IntroTrace128.Note("movie", "before-vlc", mem, c, c.S1);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021BC4(c, m);
        Recompiled.IntroTrace128.Note("movie", "after-vlc", mem, c, c.S1);
        c.RA = 0x80020FF4u;
        c.A0 = c.S1;
        Recompiled.IntroTrace128.Note("movie", "before-free", mem, c, c.A0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StFreeRing_movie(c, m);
        c.V0 = 0u;
        goto L80021004;
        L80020FFC: ;
        if (c.S2 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L80020FB4;
        }
        c.V0 = 0xFFFFFFFFu;
        L80021004: ;
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021020(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x30u;
        mem.WriteU32((c.SP + 0x24u), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x20u), c.S0);
        c.S0 = 0x00800000u;
        mem.WriteU32((c.SP + 0x28u), c.RA);
        c.A0 = c.SP + 0x10u;
        L8002103C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80021044u;
        c.A1 = c.SP + 0x14u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StGetNext_movie(c, m);
        if (c.V0 == 0u) {
            c.S0 = c.S0 - 0x1u;
            goto L8002105C;
        }
        c.S0 = c.S0 - 0x1u;
        if (c.S0 != 0u) {
            c.A0 = c.SP + 0x10u;
            goto L8002103C;
        }
        c.A0 = c.SP + 0x10u;
        c.V0 = 0u;
        goto L8002114C;
        L8002105C: ;
        c.V0 = mem.ReadU32((c.SP + 0x14u));
        c.V0 = mem.ReadU32((c.V0 + 0x8u));
        c.V0 = c.V0 < 0x000003A2u ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x0001u;
            goto L800210AC;
        }
        c.V0 = 0u | 0x0001u;
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0xDCu;
        mem.WriteU32((c.GP + 0xCu), c.V0);
        mem.WriteU8((c.GP + 0x17u), (byte)0u);
        mem.WriteU8((c.GP + 0x16u), (byte)0u);
        mem.WriteU8((c.GP + 0x15u), (byte)0u);
        mem.WriteU8((c.GP + 0x14u), (byte)0u);
        c.RA = 0x8002109Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdMix_movie(c, m);
        c.A0 = 0u | 0x0009u;
        c.A1 = 0u;
        c.RA = 0x800210ACu;
        c.A2 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027714(c, m);
        L800210AC: ;
        c.A0 = mem.ReadU32((c.SP + 0x14u));
        c.V0 = mem.ReadU32(c.GP);
        c.V1 = mem.ReadU16((c.A0 + 0x10u));
        if (c.V0 != c.V1) {
            c.A1 = 0u;
            goto L800210D8;
        }
        c.A1 = 0u;
        c.V1 = mem.ReadU16((c.A0 + 0x12u));
        c.V0 = mem.ReadU32((c.GP + 0x4u));
        if (c.V0 == c.V1) {
            goto L80021118;
        }
        L800210D8: ;
        c.A0 = c.SP + 0x18u;
        c.A2 = 0u;
        c.V0 = 0u | 0x0280u;
        mem.WriteU16((c.SP + 0x1Cu), (ushort)c.V0);
        c.V0 = 0u | 0x01E0u;
        c.A3 = 0u;
        mem.WriteU16((c.SP + 0x18u), (ushort)0u);
        mem.WriteU16((c.SP + 0x1Au), (ushort)0u);
        c.RA = 0x80021100u;
        mem.WriteU16((c.SP + 0x1Eu), (ushort)c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.ClearImage_movie(c, m);
        c.V0 = mem.ReadU32((c.SP + 0x14u));
        c.V1 = mem.ReadU16((c.V0 + 0x10u));
        c.V0 = mem.ReadU16((c.V0 + 0x12u));
        mem.WriteU32(c.GP, c.V1);
        mem.WriteU32((c.GP + 0x4u), c.V0);
        L80021118: ;
        c.A0 = mem.ReadU32(c.GP);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        c.V1 = c.A0 << 1;
        c.V1 = c.V1 + c.A0;
        c.A0 = c.V1 >> 31;
        c.V1 = c.V1 + c.A0;
        c.A0 = mem.ReadU16((c.GP + 0x4u));
        c.V1 = c.V1 >> 1;
        mem.WriteU16((c.S1 + 0x1Cu), (ushort)c.V1);
        mem.WriteU16((c.S1 + 0x14u), (ushort)c.V1);
        mem.WriteU16((c.S1 + 0x1Eu), (ushort)c.A0);
        mem.WriteU16((c.S1 + 0x16u), (ushort)c.A0);
        mem.WriteU16((c.S1 + 0x2Au), (ushort)c.A0);
        L8002114C: ;
        c.RA = mem.ReadU32((c.SP + 0x28u));
        c.S1 = mem.ReadU32((c.SP + 0x24u));
        c.S0 = mem.ReadU32((c.SP + 0x20u));
        c.SP = c.SP + 0x30u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021164(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x20u), c.RA);
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.V1 = mem.ReadU32((c.S0 + 0x2Cu));
        c.V0 = 0x00800000u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        if (c.V1 != 0u) {
            goto L8002120C;
        }
        c.S1 = 0u | 0x0001u;
        L80021190: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        c.V0 = c.V0 - 0x1u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        if (c.V0 != 0u) {
            goto L800211FC;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x28u;
        c.RA = 0x800211C0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = mem.ReadU32((c.S0 + 0x20u));
        mem.WriteU32((c.S0 + 0x2Cu), c.S1);
        c.V0 = c.V0 < 0x00000001u ? 1u : 0u;
        mem.WriteU32((c.S0 + 0x20u), c.V0);
        c.V0 = c.V0 << 3;
        c.V0 = c.S0 + c.V0;
        c.V1 = mem.ReadU16((c.V0 + 0x10u));
        c.V0 = mem.ReadU32((c.S0 + 0x20u));
        c.V0 = c.V0 << 3;
        c.V0 = c.S0 + c.V0;
        mem.WriteU16((c.S0 + 0x24u), (ushort)c.V1);
        c.V0 = mem.ReadU16((c.V0 + 0x12u));
        mem.WriteU16((c.S0 + 0x26u), (ushort)c.V0);
        L800211FC: ;
        c.V0 = mem.ReadU32((c.S0 + 0x2Cu));
        if (c.V0 == 0u) {
            goto L80021190;
        }
        L8002120C: ;
        mem.WriteU32((c.S0 + 0x2Cu), 0u);
        c.RA = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021228(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.A0 = 0u | 0x0015u;
        L8002123C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A1 = c.S0;
        c.RA = 0x80021248u;
        c.A2 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027490(c, m);
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0015u;
            goto L8002123C;
        }
        c.A0 = 0u | 0x0015u;
        L80021250: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80021258u;
        c.A0 = 0u | 0x01C0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdRead2_movie(c, m);
        if (c.V0 == 0u) {
            goto L80021250;
        }
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021274(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.RA = 0x8002128Cu;
        c.A0 = 0xF2000000u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021430(c, m);
        c.A0 = 0xF2000000u;
        c.RA = 0x80021298u;
        c.A0 = c.A0 | 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021430(c, m);
        c.A0 = 0xF2000000u;
        c.RA = 0x800212A4u;
        c.A0 = c.A0 | 0x0002u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021430(c, m);
        c.A0 = 0xF2000000u;
        c.RA = 0x800212B0u;
        c.A0 = c.A0 | 0x0003u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021430(c, m);
        c.RA = 0x800212B8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.PadStop_movie(c, m);
        c.RA = 0x800212C0u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80022568(c, m);
        c.RA = 0x800212C8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdFlush_movie(c, m);
        c.RA = 0x800212D0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StopCallback_movie(c, m);
        c.RA = 0x800212D8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021300(c, m);
        c.A0 = c.S0;
        c.A1 = 0x801F0000u;
        c.A1 = c.A1 | 0xFF00u;
        c.RA = 0x800212ECu;
        c.A2 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021310(c, m);
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021300(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t80021304 = c.T2;
        c.T1 = 0x00000071u;
        Dispatcher.Call(c, m, _t80021304);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021310(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t80021314 = c.T2;
        c.T1 = 0x00000051u;
        Dispatcher.Call(c, m, _t80021314);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002131C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.T0 = c.A0 & 0xFFFFu;
        c.V0 = (int)c.T0 < 3 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.A3 = 0u | 0x0048u;
            goto L80021338;
        }
        c.A3 = 0u | 0x0048u;
        c.V0 = 0u;
        goto L800213B8;
        L80021338: ;
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x4518u));
        c.V1 = c.T0 << 4;
        c.V1 = c.V1 + c.V0;
        c.V0 = c.T0 < 0x00000002u ? 1u : 0u;
        mem.WriteU16((c.V1 + 0x4u), (ushort)0u);
        mem.WriteU16((c.V1 + 0x8u), (ushort)c.A1);
        if (c.V0 == 0u) {
            c.V0 = c.A2 & 0x0010u;
            goto L80021378;
        }
        c.V0 = c.A2 & 0x0010u;
        if (c.V0 == 0u) {
            c.V0 = c.A2 & 0x0001u;
            goto L80021368;
        }
        c.V0 = c.A2 & 0x0001u;
        c.A3 = 0u | 0x0049u;
        L80021368: ;
        if (c.V0 != 0u) {
            c.V0 = c.A2 & 0x1000u;
            goto L80021394;
        }
        c.V0 = c.A2 & 0x1000u;
        c.A3 = c.A3 | 0x0100u;
        goto L80021394;
        L80021378: ;
        c.V0 = 0u | 0x0002u;
        if (c.T0 != c.V0) {
            c.V0 = c.A2 & 0x1000u;
            goto L80021394;
        }
        c.V0 = c.A2 & 0x1000u;
        c.V0 = c.A2 & 0x0001u;
        if (c.V0 != 0u) {
            c.V0 = c.A2 & 0x1000u;
            goto L80021394;
        }
        c.V0 = c.A2 & 0x1000u;
        c.A3 = 0u | 0x0248u;
        L80021394: ;
        if (c.V0 == 0u) {
            c.V1 = c.T0 << 4;
            goto L800213A0;
        }
        c.V1 = c.T0 << 4;
        c.A3 = c.A3 | 0x0010u;
        L800213A0: ;
        c.V0 = 0u | 0x0001u;
        c.A0 = 0x80030000u;
        c.A0 = mem.ReadU32((c.A0 - 0x4518u));
        c.V1 = c.V1 + c.A0;
        mem.WriteU16((c.V1 + 0x4u), (ushort)c.A3);
        L800213B8: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void GetRCnt_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = c.A0 & 0xFFFFu;
        c.V0 = (int)c.V1 < 3 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V1 = c.V1 << 4;
            goto L800213EC;
        }
        c.V1 = c.V1 << 4;
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x4518u));
        c.V1 = c.V1 + c.V0;
        c.V0 = mem.ReadU16(c.V1);
        goto L800213F0;
        L800213EC: ;
        c.V0 = 0u;
        L800213F0: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800213F8(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = c.A0 & 0xFFFFu;
        c.A0 = c.V0 << 2;
        c.A1 = 0x80030000u;
        c.A1 = mem.ReadU32((c.A1 - 0x451Cu));
        c.At = 0x80030000u;
        c.At = c.At - 0x4514u;
        c.At = c.At + c.A0;
        c.A0 = mem.ReadU32(c.At);
        c.V1 = mem.ReadU32((c.A1 + 0x4u));
        c.V0 = (int)c.V0 < 3 ? 1u : 0u;
        c.V1 = c.V1 | c.A0;
        mem.WriteU32((c.A1 + 0x4u), c.V1);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021430(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A0 = c.A0 & 0xFFFFu;
        c.A0 = c.A0 << 2;
        c.A1 = 0x80030000u;
        c.A1 = mem.ReadU32((c.A1 - 0x451Cu));
        c.At = 0x80030000u;
        c.At = c.At - 0x4514u;
        c.At = c.At + c.A0;
        c.V0 = mem.ReadU32(c.At);
        c.V1 = mem.ReadU32((c.A1 + 0x4u));
        c.V0 = ~(0u | c.V0);
        c.V0 = c.V0 & c.V1;
        mem.WriteU32((c.A1 + 0x4u), c.V0);
        c.V0 = 0u | 0x0001u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void ResetRCnt_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = c.A0 & 0xFFFFu;
        c.V0 = (int)c.V1 < 3 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0001u;
            goto L80021494;
        }
        c.V0 = 0u | 0x0001u;
        c.A0 = 0x80030000u;
        c.A0 = mem.ReadU32((c.A0 - 0x4518u));
        c.V1 = c.V1 << 4;
        c.V1 = c.V1 + c.A0;
        mem.WriteU16(c.V1, (ushort)0u);
        goto L80021498;
        L80021494: ;
        c.V0 = 0u;
        L80021498: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800214A0(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t800214A4 = c.T2;
        c.T1 = 0x0000003Fu;
        Dispatcher.Call(c, m, _t800214A4);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DecDCTReset_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        if (c.S0 != 0u) {
            mem.WriteU32((c.SP + 0x14u), c.RA);
            goto L800214CC;
        }
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.RA = 0x800214CCu;
        Dispatcher.Call(c, m, 0x8002AB00u);
        L800214CC: ;
        c.RA = 0x800214D4u;
        c.A0 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021704(c, m);
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DecDCTGetEnv_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A2 = c.A0;
        c.A1 = 0x80030000u;
        c.A1 = c.A1 - 0x4500u;
        c.V1 = 0u | 0x000Fu;
        c.A3 = 0xFFFFFFFFu;
        L800214FC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.A1);
        c.A1 = c.A1 + 0x4u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU32(c.A2, c.V0);
        if (c.V1 != c.A3) {
            c.A2 = c.A2 + 0x4u;
            goto L800214FC;
        }
        c.A2 = c.A2 + 0x4u;
        c.A2 = c.A0 + 0x40u;
        c.A1 = 0x80030000u;
        c.A1 = c.A1 - 0x44C0u;
        c.V1 = 0u | 0x000Fu;
        c.A3 = 0xFFFFFFFFu;
        L80021528: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.A1);
        c.A1 = c.A1 + 0x4u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU32(c.A2, c.V0);
        if (c.V1 != c.A3) {
            c.A2 = c.A2 + 0x4u;
            goto L80021528;
        }
        c.A2 = c.A2 + 0x4u;
        c.A2 = c.A0 + 0x80u;
        c.A1 = 0x80030000u;
        c.A1 = c.A1 - 0x447Cu;
        c.V1 = 0u | 0x001Fu;
        c.A3 = 0xFFFFFFFFu;
        L80021554: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.A1);
        c.A1 = c.A1 + 0x4u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU32(c.A2, c.V0);
        if (c.V1 != c.A3) {
            c.A2 = c.A2 + 0x4u;
            goto L80021554;
        }
        c.A2 = c.A2 + 0x4u;
        c.V0 = c.A0;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021574_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A2 = 0x80030000u;
        c.A2 = c.A2 - 0x4500u;
        c.A1 = c.A0;
        c.V1 = 0u | 0x000Fu;
        c.A3 = 0xFFFFFFFFu;
        L80021588: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.A1);
        c.A1 = c.A1 + 0x4u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU32(c.A2, c.V0);
        if (c.V1 != c.A3) {
            c.A2 = c.A2 + 0x4u;
            goto L80021588;
        }
        c.A2 = c.A2 + 0x4u;
        c.A2 = 0x80030000u;
        c.A2 = c.A2 - 0x44C0u;
        c.A1 = c.A0 + 0x40u;
        c.V1 = 0u | 0x000Fu;
        c.A3 = 0xFFFFFFFFu;
        L800215B4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.A1);
        c.A1 = c.A1 + 0x4u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU32(c.A2, c.V0);
        if (c.V1 != c.A3) {
            c.A2 = c.A2 + 0x4u;
            goto L800215B4;
        }
        c.A2 = c.A2 + 0x4u;
        c.V0 = c.A0;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DecDCTBufSize_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = mem.ReadU16(c.A0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DecDCTin_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.V0 = c.A1 & 0x0001u;
        if (c.V0 == 0u) {
            mem.WriteU32((c.SP + 0x10u), c.RA);
            goto L80021604;
        }
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V1 = 0xF7FF0000u;
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = c.V1 | 0xFFFFu;
        c.V0 = c.V0 & c.V1;
        goto L80021610;
        L80021604: ;
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = 0x08000000u;
        c.V0 = c.V0 | c.V1;
        L80021610: ;
        mem.WriteU32(c.A0, c.V0);
        c.V0 = c.A1 & 0x0002u;
        if (c.V0 == 0u) {
            c.V1 = 0x02000000u;
            goto L8002162C;
        }
        c.V1 = 0x02000000u;
        c.V0 = mem.ReadU32(c.A0);
        c.V0 = c.V0 | c.V1;
        goto L8002163C;
        L8002162C: ;
        c.V1 = 0xFDFF0000u;
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = c.V1 | 0xFFFFu;
        c.V0 = c.V0 & c.V1;
        L8002163C: ;
        mem.WriteU32(c.A0, c.V0);
        c.A1 = mem.ReadU16(c.A0);
        c.RA = 0x8002164Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002180C(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002165C_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x8002166Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800218A0(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002167C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x8002168Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021930(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002169C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x800216ACu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800219C8(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DecDCTinCallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.A1 = c.A0;
        c.RA = 0x800216D0u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DMACallback_movie(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800216E0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.A1 = c.A0;
        c.RA = 0x800216F4u;
        c.A0 = 0u | 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DMACallback_movie(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021704(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.A1 = c.A0;
        if (c.A1 == 0u) {
            mem.WriteU32((c.SP + 0x10u), c.RA);
            goto L80021728;
        }
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = 0u | 0x0001u;
        if (c.A1 == c.V0) {
            c.V0 = 0x80000000u;
            goto L8002178C;
        }
        c.V0 = 0x80000000u;
        goto L800217E4;
        L80021728: ;
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43C8u));
        c.V0 = 0x80000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43F4u));
        c.A0 = 0x80030000u;
        c.A0 = c.A0 - 0x4504u;
        mem.WriteU32(c.V0, 0u);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43E8u));
        c.A1 = 0u | 0x0020u;
        mem.WriteU32(c.V0, 0u);
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43C8u));
        c.V0 = 0x60000000u;
        mem.WriteU32(c.V1, c.V0);
        c.RA = 0x80021774u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002180C(c, m);
        c.A0 = 0x80030000u;
        c.A0 = c.A0 - 0x4480u;
        c.RA = 0x80021784u;
        c.A1 = 0u | 0x0020u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002180C(c, m);
        goto L800217FC;
        L8002178C: ;
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43C8u));
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43F4u));
        mem.WriteU32(c.V0, 0u);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43E8u));
        mem.WriteU32(c.V0, 0u);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43E8u));
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43C8u));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = 0x60000000u;
        mem.WriteU32(c.V1, c.V0);
        goto L800217FC;
        L800217E4: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x40u;
        c.RA = 0x800217F4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.RA = 0x800217FCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021B94(c, m);
        L800217FC: ;
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002180C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.RA = 0x80021828u;
        c.S0 = c.A1;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021930(c, m);
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43C4u));
        c.S0 = c.S0 >> 5;
        c.V0 = mem.ReadU32(c.V1);
        c.S0 = c.S0 << 16;
        c.V0 = c.V0 | 0x0088u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43FCu));
        c.V0 = c.S1 + 0x4u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43F8u));
        c.S0 = c.S0 | 0x0020u;
        mem.WriteU32(c.V0, c.S0);
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43CCu));
        c.V0 = mem.ReadU32(c.S1);
        c.A0 = 0x01000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43F4u));
        c.A0 = c.A0 | 0x0201u;
        mem.WriteU32(c.V0, c.A0);
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800218A0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.RA = 0x800218BCu;
        c.S0 = c.A1;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800219C8(c, m);
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43C4u));
        c.V0 = mem.ReadU32(c.V1);
        c.S0 = c.S0 >> 5;
        c.V0 = c.V0 | 0x0088u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43E8u));
        c.S0 = c.S0 << 16;
        mem.WriteU32(c.V0, 0u);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43F0u));
        c.S0 = c.S0 | 0x0020u;
        mem.WriteU32(c.V0, c.S1);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43ECu));
        c.V1 = 0x01000000u;
        mem.WriteU32(c.V0, c.S0);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43E8u));
        c.V1 = c.V1 | 0x0200u;
        mem.WriteU32(c.V0, c.V1);
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021930(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43C8u));
        c.V0 = 0x00100000u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.V0 = mem.ReadU32(c.V1);
        c.V1 = 0x20000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            c.V0 = 0u;
            goto L800219B8;
        }
        c.V0 = 0u;
        c.A0 = 0xFFFFFFFFu;
        L80021960: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        c.V0 = c.V0 - 0x1u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        if (c.V0 != c.A0) {
            goto L80021998;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x5Cu;
        c.RA = 0x80021990u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021A60(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L800219B8;
        L80021998: ;
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43C8u));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            c.V0 = 0u;
            goto L80021960;
        }
        c.V0 = 0u;
        L800219B8: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800219C8(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43E8u));
        c.V0 = 0x00100000u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.V0 = mem.ReadU32(c.V1);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            c.V0 = 0u;
            goto L80021A50;
        }
        c.V0 = 0u;
        c.A0 = 0xFFFFFFFFu;
        L800219F8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        c.V0 = c.V0 - 0x1u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        if (c.V0 != c.A0) {
            goto L80021A30;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x6Cu;
        c.RA = 0x80021A28u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021A60(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L80021A50;
        L80021A30: ;
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43E8u));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            c.V0 = 0u;
            goto L800219F8;
        }
        c.V0 = 0u;
        L80021A50: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021A60(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        c.A1 = c.A0;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0xDCu;
        mem.WriteU32((c.SP + 0x24u), c.RA);
        c.RA = 0x80021A7Cu;
        mem.WriteU32((c.SP + 0x20u), c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7Cu;
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43C8u));
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43F4u));
        c.S0 = mem.ReadU32(c.V0);
        c.A1 = mem.ReadU32(c.V1);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43E8u));
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43FCu));
        c.A1 = c.A1 >> 24;
        c.A2 = mem.ReadU32(c.V0);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43F0u));
        c.A1 = c.A1 & 0x0001u;
        c.V0 = mem.ReadU32(c.V0);
        c.A2 = c.A2 >> 24;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.A3 = mem.ReadU32(c.V1);
        c.RA = 0x80021AD8u;
        c.A2 = c.A2 & 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0xA4u;
        c.A1 = ~(0u | c.S0);
        c.A1 = c.A1 >> 31;
        c.A2 = c.S0 >> 30;
        c.A2 = c.A2 & 0x0001u;
        c.A3 = c.S0 >> 29;
        c.A3 = c.A3 & 0x0001u;
        c.V0 = c.S0 >> 28;
        c.V0 = c.V0 & 0x0001u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.V0 = c.S0 >> 27;
        c.V0 = c.V0 & 0x0001u;
        mem.WriteU32((c.SP + 0x14u), c.V0);
        c.V0 = c.S0 >> 25;
        c.V0 = c.V0 & 0x0001u;
        c.S0 = c.S0 >> 23;
        c.S0 = c.S0 & 0x0001u;
        mem.WriteU32((c.SP + 0x18u), c.V0);
        c.RA = 0x80021B2Cu;
        mem.WriteU32((c.SP + 0x1Cu), c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43C8u));
        c.V0 = 0x80000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43F4u));
        mem.WriteU32(c.V0, 0u);
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43E8u));
        mem.WriteU32(c.V0, 0u);
        c.V0 = 0u;
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43E8u));
        c.A0 = 0x80030000u;
        c.A0 = mem.ReadU32((c.A0 - 0x43C8u));
        c.V1 = mem.ReadU32(c.V1);
        c.V1 = 0x60000000u;
        mem.WriteU32(c.A0, c.V1);
        c.RA = mem.ReadU32((c.SP + 0x24u));
        c.S0 = mem.ReadU32((c.SP + 0x20u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021B94(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t80021B98 = c.T2;
        c.T1 = 0x00000038u;
        Dispatcher.Call(c, m, _t80021B98);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021BA0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x80021BB4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021C14(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021BC4(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.RA = 0x80021BE0u;
        c.S1 = c.A1;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021C44(c, m);
        c.V1 = c.V0;
        c.V0 = 0xFFFFFFFFu;
        if (c.V1 != c.V0) {
            c.V0 = c.V1;
            goto L80021BFC;
        }
        c.V0 = c.V1;
        c.A0 = c.S0;
        c.RA = 0x80021BFCu;
        c.A1 = c.S1;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021F78(c, m);
        L80021BFC: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021C14(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x80030000u;
        c.V1 = mem.ReadU32((c.V1 - 0x43C0u));
        if (c.A0 == 0u) {
            goto L80021C2C;
        }
        c.V0 = c.A0 << 1;
        goto L80021C34;
        L80021C2C: ;
        c.V0 = 0x00FF0000u;
        c.V0 = c.V0 | 0xFFFFu;
        L80021C34: ;
        c.At = 0x80030000u;
        mem.WriteU32((c.At - 0x43C0u), c.V0);
        c.V0 = c.V1;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021C44(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        if (c.A0 != 0u) {
            goto L80021C88;
        }
        c.A1 = 0x80030000u;
        c.A1 = mem.ReadU32((c.A1 - 0x43BCu));
        c.T2 = 0x80030000u;
        c.T2 = mem.ReadU32((c.T2 - 0x43B8u));
        c.T0 = 0x80030000u;
        c.T0 = mem.ReadU32((c.T0 - 0x43B4u));
        c.A0 = 0x80030000u;
        c.A0 = mem.ReadU32((c.A0 - 0x43B0u));
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43C0u));
        c.A2 = 0x80030000u;
        c.A2 = mem.ReadU32((c.A2 - 0x43ACu));
        c.V0 = c.V0 << 1;
        c.T3 = c.A1 + c.V0;
        goto L80021D20;
        L80021C88: ;
        c.V0 = 0x80030000u;
        c.V0 = mem.ReadU32((c.V0 - 0x43C0u));
        c.V1 = mem.ReadU16(c.A0);
        c.A0 = c.A0 + 0x2u;
        c.V0 = c.V0 << 1;
        c.T3 = c.A1 + c.V0;
        mem.WriteU16(c.A1, (ushort)c.V1);
        c.A1 = c.A1 + 0x2u;
        c.V0 = mem.ReadU16(c.A0);
        c.A0 = c.A0 + 0x2u;
        mem.WriteU16(c.A1, (ushort)c.V0);
        c.A1 = c.A1 + 0x2u;
        c.T2 = mem.ReadU16(c.A0);
        c.A0 = c.A0 + 0x2u;
        c.V1 = mem.ReadU16(c.A0);
        c.V0 = 0u | 0x0001u;
        if (c.V1 == c.V0) {
            c.A0 = c.A0 + 0x2u;
            goto L80021CDC;
        }
        c.A0 = c.A0 + 0x2u;
        c.V0 = 0u | 0x0002u;
        if (c.V1 != c.V0) {
            c.V0 = 0xFFFFFFFFu;
            goto L80021F70;
        }
        c.V0 = 0xFFFFFFFFu;
        L80021CDC: ;
        c.T0 = c.A0 + 0x4u;
        c.A2 = 0u | 0x000Au;
        c.T1 = c.A1;
        c.A1 = c.A1 + 0x2u;
        c.A3 = c.T2 << 10;
        c.V0 = mem.ReadU16(c.A0);
        c.V1 = mem.ReadU16((c.A0 + 0x2u));
        c.V0 = c.V0 << 16;
        c.A0 = c.V0 | c.V1;
        c.V1 = c.A0 >> 22;
        if ((int)c.V1 < 0) {
            c.A0 = c.A0 << 10;
            goto L80021D14;
        }
        c.A0 = c.A0 << 10;
        c.V0 = c.A3 | c.V1;
        goto L80021D1C;
        L80021D14: ;
        c.V0 = c.V1 + 0x400u;
        c.V0 = c.A3 | c.V0;
        L80021D1C: ;
        mem.WriteU16(c.T1, (ushort)c.V0);
        L80021D20: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = c.A0 >> 19;
        L80021D24: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = c.V0 << 3;
        c.V1 = 0x80030000u;
        c.V1 = c.V1 - 0x33A8u;
        c.A3 = c.V0 + c.V1;
        c.V0 = mem.ReadU16((c.A3 + 0x2u));
        if (c.V0 != 0u) {
            c.V0 = c.A0 >> 15;
            goto L80021D78;
        }
        c.V0 = c.A0 >> 15;
        c.V0 = c.V0 << 3;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x33A8u;
        c.A3 = c.V0 + c.V1;
        c.A2 = c.A2 + 0x8u;
        c.V0 = c.A2 & 0x0010u;
        if (c.V0 == 0u) {
            c.A0 = c.A0 << 8;
            goto L80021D78;
        }
        c.A0 = c.A0 << 8;
        c.A2 = c.A2 & 0x000Fu;
        c.V0 = mem.ReadU16(c.T0);
        c.T0 = c.T0 + 0x2u;
        c.V0 = c.V0 << (int)(c.A2 & 31u);
        c.A0 = c.A0 | c.V0;
        L80021D78: ;
        c.V0 = mem.ReadU16(c.A3);
        c.A0 = c.A0 << (int)(c.V0 & 31u);
        c.A2 = c.A2 + c.V0;
        c.V0 = c.A2 & 0x0010u;
        if (c.V0 == 0u) {
            goto L80021DA8;
        }
        c.A2 = c.A2 & 0x000Fu;
        c.V0 = mem.ReadU16(c.T0);
        c.T0 = c.T0 + 0x2u;
        c.V0 = c.V0 << (int)(c.A2 & 31u);
        c.A0 = c.A0 | c.V0;
        L80021DA8: ;
        c.V0 = mem.ReadU16((c.A3 + 0x2u));
        c.V1 = c.V0 & 0xFFFFu;
        mem.WriteU16(c.A1, (ushort)c.V0);
        c.V0 = 0u | 0x7C1Fu;
        if (c.V1 == c.V0) {
            c.V0 = 0u | 0xFE00u;
            goto L80021E9C;
        }
        c.V0 = 0u | 0xFE00u;
        if (c.V1 != c.V0) {
            c.V1 = c.A0 >> 22;
            goto L80021E14;
        }
        c.V1 = c.A0 >> 22;
        L80021DCC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0u | 0x01FFu;
        if (c.V1 == c.V0) {
            c.A1 = c.A1 + 0x2u;
            goto L80021F28;
        }
        c.A1 = c.A1 + 0x2u;
        c.A2 = c.A2 + 0xAu;
        c.V0 = c.A2 & 0x0010u;
        if (c.V0 == 0u) {
            c.A0 = c.A0 << 10;
            goto L80021DFC;
        }
        c.A0 = c.A0 << 10;
        c.A2 = c.A2 & 0x000Fu;
        c.V0 = mem.ReadU16(c.T0);
        c.T0 = c.T0 + 0x2u;
        c.V0 = c.V0 << (int)(c.A2 & 31u);
        c.A0 = c.A0 | c.V0;
        L80021DFC: ;
        c.T1 = c.A1;
        c.A1 = c.A1 + 0x2u;
        if ((int)c.V1 >= 0) {
            c.A3 = c.T2 << 10;
            goto L80021F00;
        }
        c.A3 = c.T2 << 10;
        c.V0 = c.V1 + 0x400u;
        goto L80021F0C;
        L80021E14: ;
        c.V0 = mem.ReadU16((c.A3 + 0x4u));
        c.A1 = c.A1 + 0x2u;
        c.V1 = c.V0 & 0xFFFFu;
        mem.WriteU16(c.A1, (ushort)c.V0);
        c.V0 = 0u | 0x7C1Fu;
        if (c.V1 == c.V0) {
            c.V0 = (int)c.V1 < 31776 ? 1u : 0u;
            goto L80021E9C;
        }
        c.V0 = (int)c.V1 < 31776 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80021E48;
        }
        if (c.V1 == 0u) {
            c.V0 = c.A0 >> 19;
            goto L80021D24;
        }
        c.V0 = c.A0 >> 19;
        goto L80021E54;
        L80021E48: ;
        c.V0 = 0u | 0xFE00u;
        if (c.V1 == c.V0) {
            c.V1 = c.A0 >> 22;
            goto L80021DCC;
        }
        c.V1 = c.A0 >> 22;
        L80021E54: ;
        c.V0 = mem.ReadU16((c.A3 + 0x6u));
        c.A1 = c.A1 + 0x2u;
        c.V1 = c.V0 & 0xFFFFu;
        mem.WriteU16(c.A1, (ushort)c.V0);
        c.V0 = 0u | 0x7C1Fu;
        if (c.V1 == c.V0) {
            c.V0 = (int)c.V1 < 31776 ? 1u : 0u;
            goto L80021E9C;
        }
        c.V0 = (int)c.V1 < 31776 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80021E88;
        }
        if (c.V1 == 0u) {
            c.V0 = c.A0 >> 19;
            goto L80021D24;
        }
        c.V0 = c.A0 >> 19;
        c.A1 = c.A1 + 0x2u;
        goto L80021D24;
        L80021E88: ;
        c.V0 = 0u | 0xFE00u;
        if (c.V1 == c.V0) {
            c.V1 = c.A0 >> 22;
            goto L80021EC0;
        }
        c.V1 = c.A0 >> 22;
        c.A1 = c.A1 + 0x2u;
        goto L80021D20;
        L80021E9C: ;
        c.V0 = c.A0 >> 16;
        c.A0 = c.A0 << 16;
        mem.WriteU16(c.A1, (ushort)c.V0);
        c.V0 = mem.ReadU16(c.T0);
        c.T0 = c.T0 + 0x2u;
        c.A1 = c.A1 + 0x2u;
        c.V0 = c.V0 << (int)(c.A2 & 31u);
        c.A0 = c.A0 | c.V0;
        goto L80021D20;
        L80021EC0: ;
        c.V0 = 0u | 0x01FFu;
        if (c.V1 == c.V0) {
            c.A1 = c.A1 + 0x2u;
            goto L80021F28;
        }
        c.A1 = c.A1 + 0x2u;
        c.A2 = c.A2 + 0xAu;
        c.V0 = c.A2 & 0x0010u;
        if (c.V0 == 0u) {
            c.A0 = c.A0 << 10;
            goto L80021EF0;
        }
        c.A0 = c.A0 << 10;
        c.A2 = c.A2 & 0x000Fu;
        c.V0 = mem.ReadU16(c.T0);
        c.T0 = c.T0 + 0x2u;
        c.V0 = c.V0 << (int)(c.A2 & 31u);
        c.A0 = c.A0 | c.V0;
        L80021EF0: ;
        c.T1 = c.A1;
        c.A1 = c.A1 + 0x2u;
        if ((int)c.V1 < 0) {
            c.A3 = c.T2 << 10;
            goto L80021F08;
        }
        c.A3 = c.T2 << 10;
        L80021F00: ;
        c.V0 = c.A3 | c.V1;
        goto L80021F10;
        L80021F08: ;
        c.V0 = c.V1 + 0x400u;
        L80021F0C: ;
        c.V0 = c.A3 | c.V0;
        L80021F10: ;
        mem.WriteU16(c.T1, (ushort)c.V0);
        c.V0 = c.T3 < c.A1 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x0001u;
            goto L80021F48;
        }
        c.V0 = 0u | 0x0001u;
        c.V0 = c.A0 >> 19;
        goto L80021D24;
        L80021F28: ;
        c.V0 = 0u | 0xFE00u;
        c.V1 = 0u | 0x003Fu;
        L80021F30: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU16(c.A1, (ushort)c.V0);
        c.V1 = c.V1 - 0x1u;
        if ((int)c.V1 >= 0) {
            c.A1 = c.A1 + 0x2u;
            goto L80021F30;
        }
        c.A1 = c.A1 + 0x2u;
        c.V0 = 0u;
        goto L80021F70;
        L80021F48: ;
        c.At = 0x80030000u;
        mem.WriteU32((c.At - 0x43BCu), c.A1);
        c.At = 0x80030000u;
        mem.WriteU32((c.At - 0x43B8u), c.T2);
        c.At = 0x80030000u;
        mem.WriteU32((c.At - 0x43B4u), c.T0);
        c.At = 0x80030000u;
        mem.WriteU32((c.At - 0x43B0u), c.A0);
        c.At = 0x80030000u;
        mem.WriteU32((c.At - 0x43ACu), c.A2);
        L80021F70: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80021F78(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A1;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4634u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45D4u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E58u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4618u), 0u);
        c.V0 = mem.ReadU16(c.A0);
        c.A0 = c.A0 + 0x2u;
        mem.WriteU16(c.S0, (ushort)c.V0);
        c.S0 = c.S0 + 0x2u;
        c.V0 = mem.ReadU16(c.A0);
        c.A0 = c.A0 + 0x2u;
        mem.WriteU16(c.S0, (ushort)c.V0);
        c.S0 = c.S0 + 0x2u;
        c.S1 = mem.ReadU16(c.A0);
        c.A0 = c.A0 + 0x2u;
        c.V1 = mem.ReadU16(c.A0);
        c.V0 = 0u | 0x0003u;
        if (c.V1 == c.V0) {
            c.A0 = c.A0 + 0x2u;
            goto L80021FFC;
        }
        c.A0 = c.A0 + 0x2u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0xECu;
        c.RA = 0x80021FF4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L8002233C;
        L80021FFC: ;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), 0u);
        c.V0 = mem.ReadU16(c.A0);
        c.V1 = c.A0 + 0x4u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E8u), c.V1);
        c.V1 = mem.ReadU16((c.A0 + 0x2u));
        c.V0 = c.V0 << 16;
        c.V0 = c.V0 | c.V1;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.V0);
        c.RA = 0x80022030u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80022354(c, m);
        c.V1 = c.V0;
        c.A1 = c.S0;
        c.S0 = c.S0 + 0x2u;
        if ((int)c.V1 < 0) {
            c.A0 = c.S1 << 10;
            goto L8002204C;
        }
        c.A0 = c.S1 << 10;
        L80022044: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = c.A0 | c.V1;
        goto L80022054;
        L8002204C: ;
        c.V0 = c.V1 + 0x400u;
        L80022050: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = c.A0 | c.V0;
        L80022054: ;
        mem.WriteU16(c.A1, (ushort)c.V0);
        L80022058: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x461Cu));
        c.V1 = 0x80030000u;
        c.V1 = c.V1 - 0x33A8u;
        c.V0 = c.A1 >> 19;
        c.V0 = c.V0 << 3;
        c.A2 = c.V0 + c.V1;
        c.V0 = mem.ReadU16((c.A2 + 0x2u));
        if (c.V0 == 0u) {
            c.V0 = c.A1 >> 15;
            goto L800220EC;
        }
        c.V0 = c.A1 >> 15;
        c.V0 = mem.ReadU16(c.A2);
        c.A0 = mem.ReadU16(c.A2);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x462Cu));
        c.A1 = c.A1 << (int)(c.V0 & 31u);
        c.A0 = c.A0 + c.V1;
        c.V0 = c.A0 & 0x0010u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.A1);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.A0);
        if (c.V0 == 0u) {
            goto L800221D4;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45E8u));
        c.V0 = c.V1 + 0x2u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E8u), c.V0);
        c.V0 = mem.ReadU16(c.V1);
        c.V1 = c.A0 & 0x000Fu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.V1);
        c.V0 = c.V0 << (int)(c.V1 & 31u);
        c.V0 = c.V0 | c.A1;
        goto L800221CC;
        L800220EC: ;
        c.V0 = c.V0 << 3;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x33A8u;
        c.A2 = c.V0 + c.V1;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x462Cu));
        c.A1 = c.A1 << 8;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.A1);
        c.A0 = c.V0 + 0x8u;
        c.V0 = c.A0 & 0x0010u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.A0);
        if (c.V0 == 0u) {
            goto L80022160;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45E8u));
        c.V0 = c.V1 + 0x2u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E8u), c.V0);
        c.V0 = mem.ReadU16(c.V1);
        c.V1 = c.A0 & 0x000Fu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.V1);
        c.V0 = c.V0 << (int)(c.V1 & 31u);
        c.V0 = c.V0 | c.A1;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.V0);
        L80022160: ;
        c.A0 = mem.ReadU16(c.A2);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x461Cu));
        c.A1 = mem.ReadU16(c.A2);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x462Cu));
        c.A0 = c.V0 << (int)(c.A0 & 31u);
        c.A1 = c.A1 + c.V1;
        c.V0 = c.A1 & 0x0010u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.A0);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.A1);
        if (c.V0 == 0u) {
            goto L800221D4;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45E8u));
        c.V0 = c.V1 + 0x2u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E8u), c.V0);
        c.V0 = mem.ReadU16(c.V1);
        c.V1 = c.A1 & 0x000Fu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.V1);
        c.V0 = c.V0 << (int)(c.V1 & 31u);
        c.V0 = c.V0 | c.A0;
        L800221CC: ;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.V0);
        L800221D4: ;
        c.V0 = mem.ReadU16((c.A2 + 0x2u));
        c.V1 = c.V0 & 0xFFFFu;
        mem.WriteU16(c.S0, (ushort)c.V0);
        c.V0 = 0u | 0x7C1Fu;
        if (c.V1 == c.V0) {
            c.V0 = 0u | 0xFE00u;
            goto L800222C0;
        }
        c.V0 = 0u | 0xFE00u;
        if (c.V1 != c.V0) {
            goto L80022238;
        }
        L800221F8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x461Cu));
        c.V1 = c.V0 >> 22;
        c.V0 = 0u | 0x03FFu;
        if (c.V1 == c.V0) {
            c.S0 = c.S0 + 0x2u;
            goto L80022320;
        }
        c.S0 = c.S0 + 0x2u;
        c.RA = 0x8002221Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80022354(c, m);
        c.V1 = c.V0;
        c.A1 = c.S0;
        c.S0 = c.S0 + 0x2u;
        if ((int)c.V1 >= 0) {
            c.A0 = c.S1 << 10;
            goto L80022044;
        }
        c.A0 = c.S1 << 10;
        c.V0 = c.V1 + 0x400u;
        goto L80022050;
        L80022238: ;
        c.V0 = mem.ReadU16((c.A2 + 0x4u));
        c.S0 = c.S0 + 0x2u;
        c.V1 = c.V0 & 0xFFFFu;
        mem.WriteU16(c.S0, (ushort)c.V0);
        c.V0 = 0u | 0x7C1Fu;
        if (c.V1 == c.V0) {
            c.V0 = (int)c.V1 < 31776 ? 1u : 0u;
            goto L800222C0;
        }
        c.V0 = (int)c.V1 < 31776 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L8002226C;
        }
        if (c.V1 == 0u) {
            goto L80022058;
        }
        goto L80022278;
        L8002226C: ;
        c.V0 = 0u | 0xFE00u;
        if (c.V1 == c.V0) {
            goto L800221F8;
        }
        L80022278: ;
        c.V0 = mem.ReadU16((c.A2 + 0x6u));
        c.S0 = c.S0 + 0x2u;
        c.V1 = c.V0 & 0xFFFFu;
        mem.WriteU16(c.S0, (ushort)c.V0);
        c.V0 = 0u | 0x7C1Fu;
        if (c.V1 == c.V0) {
            c.V0 = (int)c.V1 < 31776 ? 1u : 0u;
            goto L800222C0;
        }
        c.V0 = (int)c.V1 < 31776 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L800222AC;
        }
        if (c.V1 == 0u) {
            goto L80022058;
        }
        c.S0 = c.S0 + 0x2u;
        goto L80022058;
        L800222AC: ;
        c.V0 = 0u | 0xFE00u;
        if (c.V1 == c.V0) {
            goto L800221F8;
        }
        c.S0 = c.S0 + 0x2u;
        goto L80022058;
        L800222C0: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU16((c.V0 + 0x461Eu));
        mem.WriteU16(c.S0, (ushort)c.V0);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x461Cu));
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x45E8u));
        c.V1 = c.V1 << 16;
        c.V0 = c.A0 + 0x2u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.V1);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E8u), c.V0);
        c.V0 = mem.ReadU16(c.A0);
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x462Cu));
        c.V0 = c.V0 << (int)(c.A0 & 31u);
        c.V0 = c.V0 | c.V1;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.V0);
        c.S0 = c.S0 + 0x2u;
        goto L80022058;
        L80022320: ;
        c.V0 = 0u | 0xFE00u;
        c.V1 = 0u | 0x003Fu;
        L80022328: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU16(c.S0, (ushort)c.V0);
        c.V1 = c.V1 - 0x1u;
        if ((int)c.V1 >= 0) {
            c.S0 = c.S0 + 0x2u;
            goto L80022328;
        }
        c.S0 = c.S0 + 0x2u;
        c.V0 = 0u;
        L8002233C: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80022354(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4618u));
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.A2 = 0u;
            goto L80022384;
        }
        c.A2 = 0u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU8((c.V0 + 0x461Fu));
        c.V1 = 0x80030000u;
        c.V1 = c.V1 - 0x3BA8u;
        c.V0 = c.V0 << 3;
        goto L80022398;
        L80022384: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU8((c.V0 + 0x461Fu));
        c.V1 = 0x80030000u;
        c.V1 = c.V1 - 0x43A8u;
        c.V0 = c.V0 << 3;
        L80022398: ;
        c.A3 = c.V0 + c.V1;
        c.A0 = mem.ReadU16(c.A3);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x461Cu));
        c.A1 = mem.ReadU16(c.A3);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x462Cu));
        c.A0 = c.V0 << (int)(c.A0 & 31u);
        c.A1 = c.A1 + c.V1;
        c.V0 = c.A1 & 0x0010u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.A0);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.A1);
        if (c.V0 == 0u) {
            goto L80022410;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45E8u));
        c.V0 = c.V1 + 0x2u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E8u), c.V0);
        c.V0 = mem.ReadU16(c.V1);
        c.V1 = c.A1 & 0x000Fu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.V1);
        c.V0 = c.V0 << (int)(c.V1 & 31u);
        c.V0 = c.V0 | c.A0;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.V0);
        L80022410: ;
        c.A0 = mem.ReadU16((c.A3 + 0x2u));
        if (c.A0 == 0u) {
            c.V0 = 0u | 0x0020u;
            goto L800224B4;
        }
        c.V0 = 0u | 0x0020u;
        c.A3 = 0x800A0000u;
        c.A3 = mem.ReadU32((c.A3 + 0x461Cu));
        c.V0 = c.V0 - c.A0;
        c.V1 = c.A0 - 0x1u;
        c.A2 = c.A3 >> (int)(c.V0 & 31u);
        c.V0 = 0u | 0x0001u;
        c.A1 = c.V0 << (int)(c.V1 & 31u);
        c.V0 = (int)c.A2 < (int)c.A1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V1 = c.A2 + 0x1u;
            goto L80022450;
        }
        c.V1 = c.A2 + 0x1u;
        c.V0 = c.A1 << 1;
        c.A2 = c.V1 - c.V0;
        L80022450: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x462Cu));
        c.A1 = c.A3 << (int)(c.A0 & 31u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.A1);
        c.A0 = c.A0 + c.V0;
        c.V0 = c.A0 & 0x0010u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.A0);
        if (c.V0 == 0u) {
            goto L800224B4;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45E8u));
        c.V0 = c.V1 + 0x2u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E8u), c.V0);
        c.V0 = mem.ReadU16(c.V1);
        c.V1 = c.A0 & 0x000Fu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x462Cu), c.V1);
        c.V0 = c.V0 << (int)(c.V1 & 31u);
        c.V0 = c.V0 | c.A1;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x461Cu), c.V0);
        L800224B4: ;
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x4618u));
        if (c.V1 == 0u) {
            c.V0 = 0u | 0x0001u;
            goto L800224D8;
        }
        c.V0 = 0u | 0x0001u;
        if (c.V1 == c.V0) {
            goto L800224FC;
        }
        goto L8002251C;
        L800224D8: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x45D4u));
        c.V0 = c.A2 + c.V0;
        c.A2 = c.V0;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45D4u), c.A2);
        goto L80022538;
        L800224FC: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E58u));
        c.V0 = c.A2 + c.V0;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E58u), c.V0);
        c.A2 = c.V0;
        goto L80022538;
        L8002251C: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4634u));
        c.V0 = c.A2 + c.V0;
        c.A2 = c.V0;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4634u), c.V0);
        L80022538: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4618u));
        c.V1 = 0u | 0x0006u;
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4618u), c.V0);
        if (c.V0 != c.V1) {
            goto L80022560;
        }
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4618u), 0u);
        L80022560: ;
        c.V0 = c.A2 << 2;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80022568(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A0;
        c.V0 = c.S1 & 0x0007u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        if (c.V0 != 0u) {
            mem.WriteU32((c.SP + 0x10u), c.S0);
            goto L8002265C;
        }
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x13Cu;
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x23A8u;
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x2360u;
        c.RA = 0x800225A4u;
        c.A2 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.A0 = c.S0;
        c.A1 = 0u;
        c.RA = 0x800225B4u;
        c.A2 = 0u | 0x0080u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025160(c, m);
        c.RA = 0x800225BCu;
        Dispatcher.Call(c, m, 0x8002AB00u);
        c.V0 = 0x00FF0000u;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x2368u));
        c.V0 = c.V0 | 0xFFFFu;
        c.RA = 0x800225D4u;
        c.A0 = c.A0 & c.V0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002518C(c, m);
        c.RA = 0x800225DCu;
        c.A0 = c.S1;
        Dispatcher.Call(c, m, 0x80024C5Cu);
        c.A0 = c.S0 + 0x10u;
        mem.WriteU8(c.S0, (byte)c.V0);
        c.V0 = mem.ReadU8(c.S0);
        c.V1 = 0u | 0x0001u;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x235Fu), (byte)c.V1);
        c.V0 = c.V0 << 2;
        c.At = 0x80040000u;
        c.At = c.At - 0x22E0u;
        c.At = c.At + c.V0;
        c.V1 = mem.ReadU16(c.At);
        c.V0 = mem.ReadU8(c.S0);
        c.A1 = 0xFFFFFFFFu;
        c.V0 = c.V0 << 2;
        c.At = 0x80040000u;
        mem.WriteU16((c.At - 0x235Cu), (ushort)c.V1);
        c.At = 0x80040000u;
        c.At = c.At - 0x22CCu;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU16(c.At);
        c.At = 0x80040000u;
        mem.WriteU16((c.At - 0x235Au), (ushort)c.V0);
        c.RA = 0x80022640u;
        c.A2 = 0u | 0x005Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025160(c, m);
        c.A0 = c.S0 + 0x6Cu;
        c.A1 = 0xFFFFFFFFu;
        c.RA = 0x80022650u;
        c.A2 = 0u | 0x0014u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025160(c, m);
        c.V0 = mem.ReadU8(c.S0);
        goto L800226AC;
        L8002265C: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Eu));
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80022690;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x15Cu;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        {
        var _t80022688 = c.V0;
        c.RA = 0x80022690u;
        c.A1 = c.S1;
        Dispatcher.Call(c, m, _t80022688);
        }
        L80022690: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2368u));
        c.V0 = mem.ReadU32((c.V0 + 0x34u));
        {
        var _t800226A4 = c.V0;
        c.RA = 0x800226ACu;
        c.A0 = 0u | 0x0001u;
        Dispatcher.Call(c, m, _t800226A4);
        }
        L800226AC: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetGraphReverse_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Eu));
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x235Du;
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = mem.ReadU8(c.S0);
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S1 = c.A0;
            goto L80022714;
        }
        c.S1 = c.A0;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x170u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        {
        var _t8002270C = c.V0;
        c.RA = 0x80022714u;
        c.A1 = c.S1;
        Dispatcher.Call(c, m, _t8002270C);
        }
        L80022714: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2368u));
        mem.WriteU8(c.S0, (byte)c.S1);
        c.V0 = mem.ReadU32((c.V0 + 0x28u));
        {
        var _t80022728 = c.V0;
        c.RA = 0x80022730u;
        c.A0 = 0u | 0x0008u;
        Dispatcher.Call(c, m, _t80022728);
        }
        c.V1 = mem.ReadU8(c.S0);
        if (c.V1 == 0u) {
            c.A0 = c.V0;
            goto L8002274C;
        }
        c.A0 = c.V0;
        c.V0 = 0x08000000u;
        c.V0 = c.V0 | 0x0080u;
        goto L80022750;
        L8002274C: ;
        c.V0 = 0x08000000u;
        L80022750: ;
        c.A0 = c.A0 | c.V0;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2368u));
        c.V0 = mem.ReadU32((c.V0 + 0x10u));
        c.RA = 0x80022770u;
        Dispatcher.Call(c, m, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU8((c.V1 - 0x2360u));
        c.V0 = 0u | 0x0002u;
        if (c.V1 != c.V0) {
            c.V0 = c.S2;
            goto L800227BC;
        }
        c.V0 = c.S2;
        c.A0 = 0x20000000u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Du));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2368u));
        if (c.V0 == 0u) {
            c.A0 = c.A0 | 0x0504u;
            goto L800227A8;
        }
        c.A0 = c.A0 | 0x0504u;
        c.A0 = 0x20000000u;
        c.A0 = c.A0 | 0x0501u;
        L800227A8: ;
        c.V0 = mem.ReadU32((c.V1 + 0x10u));
        c.RA = 0x800227B8u;
        Dispatcher.Call(c, m, c.V0);
        c.V0 = c.S2;
        L800227BC: ;
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetGraphDebug_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x235Eu;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = mem.ReadU8(c.V1);
        mem.WriteU8(c.V1, (byte)c.A0);
        c.A0 = c.A0 & 0x00FFu;
        if (c.A0 == 0u) {
            c.V0 = c.S0;
            goto L80022830;
        }
        c.V0 = c.S0;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        c.A1 = mem.ReadU8(c.V1);
        c.A2 = 0x80040000u;
        c.A2 = mem.ReadU8((c.A2 - 0x2360u));
        c.A3 = 0x80040000u;
        c.A3 = mem.ReadU8((c.A3 - 0x235Du));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x188u;
        c.RA = 0x8002282Cu;
        Dispatcher.Call(c, m, c.V0);
        c.V0 = c.S0;
        L80022830: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetGraphQueue_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Eu));
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = 0x80040000u;
        c.S1 = c.S1 - 0x235Fu;
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = mem.ReadU8(c.S1);
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S0 = c.A0;
            goto L80022894;
        }
        c.S0 = c.A0;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x1B4u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        {
        var _t8002288C = c.V0;
        c.RA = 0x80022894u;
        c.A1 = c.S0;
        Dispatcher.Call(c, m, _t8002288C);
        }
        L80022894: ;
        c.V0 = mem.ReadU8(c.S1);
        if (c.S0 == c.V0) {
            c.V0 = c.S2;
            goto L800228D4;
        }
        c.V0 = c.S2;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2368u));
        c.V0 = mem.ReadU32((c.V0 + 0x34u));
        {
        var _t800228B8 = c.V0;
        c.RA = 0x800228C0u;
        c.A0 = 0u | 0x0001u;
        Dispatcher.Call(c, m, _t800228B8);
        }
        c.A0 = 0u | 0x0002u;
        c.A1 = 0u;
        c.RA = 0x800228D0u;
        mem.WriteU8(c.S1, (byte)c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DMACallback_movie(c, m);
        c.V0 = c.S2;
        L800228D4: ;
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800228F0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x2360u));
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80022900_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Eu));
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DrawSyncCallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Eu));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            mem.WriteU32((c.SP + 0x14u), c.RA);
            goto L80022948;
        }
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x1C8u;
        {
        var _t80022940 = c.V0;
        c.RA = 0x80022948u;
        c.A1 = c.S0;
        Dispatcher.Call(c, m, _t80022940);
        }
        L80022948: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2354u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2354u), c.S0);
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetDispMask_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = 0x80040000u;
        c.S1 = c.S1 - 0x235Eu;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.V0 = mem.ReadU8(c.S1);
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S0 = c.A0;
            goto L800229B4;
        }
        c.S0 = c.A0;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x1E4u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        {
        var _t800229AC = c.V0;
        c.RA = 0x800229B4u;
        c.A1 = c.S0;
        Dispatcher.Call(c, m, _t800229AC);
        }
        L800229B4: ;
        if (c.S0 != 0u) {
            c.A0 = c.S1 + 0x6Au;
            goto L800229C8;
        }
        c.A0 = c.S1 + 0x6Au;
        c.A1 = 0xFFFFFFFFu;
        c.RA = 0x800229C8u;
        c.A2 = 0u | 0x0014u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025160(c, m);
        L800229C8: ;
        c.A0 = 0x03000000u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2368u));
        if (c.S0 == 0u) {
            c.A0 = c.A0 | 0x0001u;
            goto L800229E0;
        }
        c.A0 = c.A0 | 0x0001u;
        c.A0 = 0x03000000u;
        L800229E0: ;
        c.V0 = mem.ReadU32((c.V0 + 0x10u));
        c.RA = 0x800229F0u;
        Dispatcher.Call(c, m, c.V0);
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DrawSync_movie(CpuContext c, IMemory m) => RecompOne.Runtime.Sdk.LibGpu.DrawSync(c, m);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80022A74(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        c.T0 = c.A0;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A1;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU8((c.V1 - 0x235Eu));
        c.V0 = 0u | 0x0001u;
        if (c.V1 == c.V0) {
            mem.WriteU32((c.SP + 0x1Cu), c.RA);
            goto L80022AAC;
        }
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        c.V0 = 0u | 0x0002u;
        if (c.V1 == c.V0) {
            goto L80022B44;
        }
        goto L80022B88;
        L80022AAC: ;
        c.A1 = (uint)(short)mem.ReadU16((c.S0 + 0x4u));
        c.V1 = 0x80040000u;
        c.V1 = (uint)(short)mem.ReadU16((c.V1 - 0x235Cu));
        c.V0 = (int)c.V1 < (int)c.A1 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80022B34;
        }
        c.A3 = (uint)(short)mem.ReadU16(c.S0);
        c.V0 = c.A1 + c.A3;
        c.V0 = (int)c.V1 < (int)c.V0 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80022B34;
        }
        c.V1 = (uint)(short)mem.ReadU16((c.S0 + 0x2u));
        c.A0 = 0x80040000u;
        c.A0 = (uint)(short)mem.ReadU16((c.A0 - 0x235Au));
        c.V0 = (int)c.A0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80022B34;
        }
        c.A2 = (uint)(short)mem.ReadU16((c.S0 + 0x6u));
        c.V0 = c.V1 + c.A2;
        c.V0 = (int)c.A0 < (int)c.V0 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80022B34;
        }
        if ((int)c.A1 <= 0) {
            goto L80022B34;
        }
        if ((int)c.A3 < 0) {
            goto L80022B34;
        }
        if ((int)c.V1 < 0) {
            goto L80022B34;
        }
        if ((int)c.A2 > 0) {
            goto L80022B88;
        }
        L80022B34: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x20Cu;
        goto L80022B4C;
        L80022B44: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x22Cu;
        L80022B4C: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        {
        var _t80022B58 = c.V0;
        c.RA = 0x80022B60u;
        c.A1 = c.T0;
        Dispatcher.Call(c, m, _t80022B58);
        }
        c.A1 = (uint)(short)mem.ReadU16(c.S0);
        c.A2 = (uint)(short)mem.ReadU16((c.S0 + 0x2u));
        c.A3 = (uint)(short)mem.ReadU16((c.S0 + 0x4u));
        c.V0 = (uint)(short)mem.ReadU16((c.S0 + 0x6u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x218u;
        {
        var _t80022B80 = c.V1;
        c.RA = 0x80022B88u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dispatcher.Call(c, m, _t80022B80);
        }
        L80022B88: ;
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void ClearImage_movie(CpuContext c, IMemory m) => RecompOne.Runtime.Sdk.LibGpu.ClearImage(c, m);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void LoadImage_movie(CpuContext c, IMemory m) => RecompOne.Runtime.Sdk.LibGpu.LoadImage(c, m);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void StoreImage_movie(CpuContext c, IMemory m) => RecompOne.Runtime.Sdk.LibGpu.StoreImage(c, m);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void MoveImage_movie(CpuContext c, IMemory m) => RecompOne.Runtime.Sdk.LibGpu.MoveImage(c, m);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void ClearOTag_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Eu));
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A1;
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            mem.WriteU32((c.SP + 0x18u), c.RA);
            goto L80022E00;
        }
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x260u;
        c.A1 = c.S0;
        {
        var _t80022DF8 = c.V0;
        c.RA = 0x80022E00u;
        c.A2 = c.S1;
        Dispatcher.Call(c, m, _t80022DF8);
        }
        L80022E00: ;
        c.S1 = c.S1 - 0x1u;
        if (c.S1 == 0u) {
            c.V1 = 0x00FF0000u;
            goto L80022E44;
        }
        c.V1 = 0x00FF0000u;
        c.A1 = 0x00FF0000u;
        c.A1 = c.A1 | 0xFFFFu;
        c.A2 = 0xFF000000u;
        L80022E18: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.S1 = c.S1 - 0x1u;
        c.A0 = c.S0 + 0x4u;
        mem.WriteU8((c.S0 + 0x3u), (byte)0u);
        c.V0 = mem.ReadU32(c.S0);
        c.V1 = c.A0 & c.A1;
        c.V0 = c.V0 & c.A2;
        c.V0 = c.V0 | c.V1;
        mem.WriteU32(c.S0, c.V0);
        if (c.S1 != 0u) {
            c.S0 = c.A0;
            goto L80022E18;
        }
        c.S0 = c.A0;
        c.V1 = 0x00FF0000u;
        L80022E44: ;
        c.V1 = c.V1 | 0xFFFFu;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x22A4u;
        c.V0 = c.V0 & c.V1;
        mem.WriteU32(c.S0, c.V0);
        c.V0 = c.S0;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void ClearOTagR_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Eu));
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A1;
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            mem.WriteU32((c.SP + 0x18u), c.RA);
            goto L80022EBC;
        }
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x278u;
        c.A1 = c.S0;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        {
        var _t80022EB4 = c.V0;
        c.RA = 0x80022EBCu;
        c.A2 = c.S1;
        Dispatcher.Call(c, m, _t80022EB4);
        }
        L80022EBC: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2368u));
        c.A0 = c.S0;
        c.V0 = mem.ReadU32((c.V0 + 0x2Cu));
        {
        var _t80022ED0 = c.V0;
        c.RA = 0x80022ED8u;
        c.A1 = c.S1;
        Dispatcher.Call(c, m, _t80022ED0);
        }
        c.A0 = 0x00FF0000u;
        c.A0 = c.A0 | 0xFFFFu;
        c.V0 = c.S0;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x22A4u;
        c.V1 = c.V1 & c.A0;
        mem.WriteU32(c.V0, c.V1);
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DrawPrim_movie(CpuContext c, IMemory m) => RecompOne.Runtime.Sdk.LibGpu.DrawPrim(c, m);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DrawOTag_movie(CpuContext c, IMemory m) => RecompOne.Runtime.Sdk.LibGpu.DrawOTag(c, m);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void PutDrawEnv_movie(CpuContext c, IMemory m) => RecompOne.Runtime.Sdk.LibGpu.PutDrawEnv(c, m);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void GetDrawEnv_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x2350u;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.RA = 0x800230C4u;
        c.A2 = 0u | 0x005Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002519C(c, m);
        c.V0 = c.S0;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800230DC(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Eu;
        mem.WriteU32((c.SP + 0x20u), c.RA);
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        mem.WriteU32((c.SP + 0x18u), c.S2);
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S2 = 0x08000000u;
            goto L80023130;
        }
        c.S2 = 0x08000000u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x2BCu;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        {
        var _t80023128 = c.V0;
        c.RA = 0x80023130u;
        c.A1 = c.S0;
        Dispatcher.Call(c, m, _t80023128);
        }
        L80023130: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x2360u));
        c.V0 = c.V0 - 0x1u;
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80023170;
        }
        c.RA = 0x80023154u;
        c.A0 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023C54(c, m);
        c.V1 = mem.ReadU16((c.S0 + 0x2u));
        c.V0 = c.V0 & 0x0FFFu;
        c.V1 = c.V1 & 0x0FFFu;
        c.V1 = c.V1 << 12;
        c.V1 = c.V1 | c.V0;
        c.V0 = 0x05000000u;
        goto L8002318C;
        L80023170: ;
        c.V0 = mem.ReadU16((c.S0 + 0x2u));
        c.V1 = mem.ReadU16(c.S0);
        c.V0 = c.V0 & 0x03FFu;
        c.V0 = c.V0 << 10;
        c.V1 = c.V1 & 0x03FFu;
        c.V0 = c.V0 | c.V1;
        c.V1 = 0x05000000u;
        L8002318C: ;
        c.A0 = c.V0 | c.V1;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2368u));
        c.V0 = mem.ReadU32((c.V0 + 0x10u));
        c.RA = 0x800231ACu;
        Dispatcher.Call(c, m, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x22ECu));
        c.V0 = mem.ReadU32((c.S0 + 0x8u));
        if (c.V1 != c.V0) {
            goto L800231DC;
        }
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x22E8u));
        c.V0 = mem.ReadU32((c.S0 + 0xCu));
        if (c.V1 == c.V0) {
            goto L80023398;
        }
        L800231DC: ;
        c.RA = 0x800231E4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B38C(c, m);
        c.V1 = (uint)(short)mem.ReadU16((c.S0 + 0x8u));
        mem.WriteU8((c.S0 + 0x12u), (byte)c.V0);
        c.V0 = c.V1 << 2;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 1;
        c.A1 = c.V0 + 0x260u;
        c.V0 = mem.ReadU8((c.S0 + 0x12u));
        c.A0 = (uint)(short)mem.ReadU16((c.S0 + 0xAu));
        if (c.V0 != 0u) {
            c.S1 = c.A0 + 0x13u;
            goto L80023210;
        }
        c.S1 = c.A0 + 0x13u;
        c.S1 = c.A0 + 0x10u;
        L80023210: ;
        c.V1 = (uint)(short)mem.ReadU16((c.S0 + 0xCu));
        if (c.V1 == 0u) {
            c.V0 = c.V1 << 2;
            goto L80023230;
        }
        c.V0 = c.V1 << 2;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 1;
        c.A2 = c.A1 + c.V0;
        goto L80023234;
        L80023230: ;
        c.A2 = c.A1 + 0xA00u;
        L80023234: ;
        c.V0 = (uint)(short)mem.ReadU16((c.S0 + 0xEu));
        if (c.V0 != 0u) {
            c.S3 = c.S1 + c.V0;
            goto L80023248;
        }
        c.S3 = c.S1 + c.V0;
        c.S3 = c.S1 + 0xF0u;
        L80023248: ;
        c.V0 = (int)c.A1 < 500 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.A0 = 0u | 0x01F4u;
            goto L80023268;
        }
        c.A0 = 0u | 0x01F4u;
        c.A0 = c.A1;
        c.V0 = (int)c.A0 < 3291 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.A1 = c.A0;
            goto L8002326C;
        }
        c.A1 = c.A0;
        c.A0 = 0u | 0x0CDAu;
        L80023268: ;
        c.A1 = c.A0;
        L8002326C: ;
        c.V1 = c.A1 + 0x50u;
        c.V0 = (int)c.A2 < (int)c.V1 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V0 = (int)c.A2 < 3291 ? 1u : 0u;
            goto L80023288;
        }
        c.V0 = (int)c.A2 < 3291 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V1 = c.A2;
            goto L80023288;
        }
        c.V1 = c.A2;
        c.V1 = 0u | 0x0CDAu;
        L80023288: ;
        if ((int)c.S1 < 0) {
            c.A2 = c.V1;
            goto L800232DC;
        }
        c.A2 = c.V1;
        c.V0 = mem.ReadU8((c.S0 + 0x12u));
        if (c.V0 == 0u) {
            c.V0 = (int)c.S1 < 311 ? 1u : 0u;
            goto L800232B0;
        }
        c.V0 = (int)c.S1 < 311 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L800232BC;
        }
        c.A0 = c.S1;
        goto L800232E0;
        L800232B0: ;
        c.V0 = (int)c.S1 < 255 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L800232D4;
        }
        L800232BC: ;
        c.V0 = mem.ReadU8((c.S0 + 0x12u));
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x00FEu;
            goto L800232E0;
        }
        c.A0 = 0u | 0x00FEu;
        c.A0 = 0u | 0x0136u;
        goto L800232E0;
        L800232D4: ;
        c.A0 = c.S1;
        goto L800232E0;
        L800232DC: ;
        c.A0 = 0u;
        L800232E0: ;
        c.S1 = c.A0;
        c.V1 = c.S1 + 0x1u;
        c.V0 = (int)c.S3 < (int)c.V1 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L8002333C;
        }
        c.V0 = mem.ReadU8((c.S0 + 0x12u));
        if (c.V0 == 0u) {
            c.V0 = (int)c.S3 < 313 ? 1u : 0u;
            goto L80023314;
        }
        c.V0 = (int)c.S3 < 313 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80023320;
        }
        c.V1 = c.S3;
        goto L8002333C;
        L80023314: ;
        c.V0 = (int)c.S3 < 257 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80023338;
        }
        L80023320: ;
        c.V0 = mem.ReadU8((c.S0 + 0x12u));
        if (c.V0 == 0u) {
            c.V1 = 0u | 0x0100u;
            goto L8002333C;
        }
        c.V1 = 0u | 0x0100u;
        c.V1 = 0u | 0x0138u;
        goto L8002333C;
        L80023338: ;
        c.V1 = c.S3;
        L8002333C: ;
        c.S3 = c.V1;
        c.V0 = c.A2 & 0x0FFFu;
        c.V0 = c.V0 << 12;
        c.A0 = c.A1 & 0x0FFFu;
        c.V1 = 0x06000000u;
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x2368u));
        c.A0 = c.A0 | c.V1;
        c.V1 = mem.ReadU32((c.A1 + 0x10u));
        {
        var _t80023364 = c.V1;
        c.RA = 0x8002336Cu;
        c.A0 = c.V0 | c.A0;
        Dispatcher.Call(c, m, _t80023364);
        }
        c.V0 = c.S3 & 0x03FFu;
        c.V0 = c.V0 << 10;
        c.A0 = c.S1 & 0x03FFu;
        c.V1 = 0x07000000u;
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x2368u));
        c.A0 = c.A0 | c.V1;
        c.V1 = mem.ReadU32((c.A1 + 0x10u));
        {
        var _t80023390 = c.V1;
        c.RA = 0x80023398u;
        c.A0 = c.V0 | c.A0;
        Dispatcher.Call(c, m, _t80023390);
        }
        L80023398: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x22E4u));
        c.V0 = mem.ReadU32((c.S0 + 0x10u));
        if (c.V1 != c.V0) {
            goto L800233E0;
        }
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x22F4u));
        c.V0 = mem.ReadU32(c.S0);
        if (c.V1 != c.V0) {
            goto L800233E0;
        }
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x22F0u));
        c.V0 = mem.ReadU32((c.S0 + 0x4u));
        if (c.V1 == c.V0) {
            goto L800234C8;
        }
        L800233E0: ;
        c.RA = 0x800233E8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B38C(c, m);
        mem.WriteU8((c.S0 + 0x12u), (byte)c.V0);
        c.V1 = mem.ReadU8((c.S0 + 0x12u));
        c.V0 = 0u | 0x0001u;
        if (c.V1 != c.V0) {
            goto L80023400;
        }
        c.S2 = c.S2 | 0x0008u;
        L80023400: ;
        c.V0 = mem.ReadU8((c.S0 + 0x11u));
        if (c.V0 == 0u) {
            goto L80023414;
        }
        c.S2 = c.S2 | 0x0010u;
        L80023414: ;
        c.V0 = mem.ReadU8((c.S0 + 0x10u));
        if (c.V0 == 0u) {
            goto L80023428;
        }
        c.S2 = c.S2 | 0x0020u;
        L80023428: ;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Du;
        c.V0 = mem.ReadU8(c.V0);
        if (c.V0 == 0u) {
            goto L80023444;
        }
        c.S2 = c.S2 | 0x0080u;
        L80023444: ;
        c.V1 = (uint)(short)mem.ReadU16((c.S0 + 0x4u));
        c.V0 = (int)c.V1 < 281 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V0 = (int)c.V1 < 353 ? 1u : 0u;
            goto L8002348C;
        }
        c.V0 = (int)c.V1 < 353 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = (int)c.V1 < 401 ? 1u : 0u;
            goto L80023468;
        }
        c.V0 = (int)c.V1 < 401 ? 1u : 0u;
        c.S2 = c.S2 | 0x0001u;
        goto L8002348C;
        L80023468: ;
        if (c.V0 == 0u) {
            c.V0 = (int)c.V1 < 561 ? 1u : 0u;
            goto L80023478;
        }
        c.V0 = (int)c.V1 < 561 ? 1u : 0u;
        c.S2 = c.S2 | 0x0040u;
        goto L8002348C;
        L80023478: ;
        if (c.V0 == 0u) {
            goto L80023488;
        }
        c.S2 = c.S2 | 0x0002u;
        goto L8002348C;
        L80023488: ;
        c.S2 = c.S2 | 0x0003u;
        L8002348C: ;
        c.V0 = mem.ReadU8((c.S0 + 0x12u));
        c.V1 = (uint)(short)mem.ReadU16((c.S0 + 0x6u));
        if (c.V0 != 0u) {
            c.V0 = (int)c.V1 < 289 ? 1u : 0u;
            goto L800234A0;
        }
        c.V0 = (int)c.V1 < 289 ? 1u : 0u;
        c.V0 = (int)c.V1 < 257 ? 1u : 0u;
        L800234A0: ;
        if (c.V0 != 0u) {
            goto L800234AC;
        }
        c.S2 = c.S2 | 0x0024u;
        L800234AC: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2368u));
        c.V0 = mem.ReadU32((c.V0 + 0x10u));
        {
        var _t800234C0 = c.V0;
        c.RA = 0x800234C8u;
        c.A0 = c.S2;
        Dispatcher.Call(c, m, _t800234C0);
        }
        L800234C8: ;
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0x22F4u;
        c.A1 = c.S0;
        c.RA = 0x800234DCu;
        c.A2 = 0u | 0x0014u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002519C(c, m);
        c.V0 = c.S0;
        c.RA = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void GetDispEnv_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x22F4u;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.RA = 0x80023520u;
        c.A2 = 0u | 0x0014u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002519C(c, m);
        c.V0 = c.S0;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void GetODE_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2368u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = mem.ReadU32((c.V0 + 0x38u));
        c.RA = 0x80023558u;
        Dispatcher.Call(c, m, c.V0);
        c.V0 = c.V0 >> 31;
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetTexWindow_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        c.V0 = 0u | 0x0002u;
        c.A0 = c.A1;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.RA = 0x8002358Cu;
        mem.WriteU8((c.S0 + 0x3u), (byte)c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023BD0(c, m);
        mem.WriteU32((c.S0 + 0x4u), c.V0);
        mem.WriteU32((c.S0 + 0x8u), 0u);
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetDrawArea_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A1;
        c.V0 = 0u | 0x0002u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        mem.WriteU8((c.S1 + 0x3u), (byte)c.V0);
        c.A0 = (uint)(short)mem.ReadU16(c.S0);
        c.A1 = (uint)(short)mem.ReadU16((c.S0 + 0x2u));
        c.RA = 0x800235D8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800239F0(c, m);
        mem.WriteU32((c.S1 + 0x4u), c.V0);
        c.A0 = mem.ReadU16(c.S0);
        c.V0 = mem.ReadU16((c.S0 + 0x4u));
        c.A1 = mem.ReadU16((c.S0 + 0x2u));
        c.A0 = c.A0 + c.V0;
        c.A0 = c.A0 - 0x1u;
        c.A0 = c.A0 << 16;
        c.V0 = mem.ReadU16((c.S0 + 0x6u));
        c.A0 = (uint)((int)c.A0 >> 16);
        c.A1 = c.A1 + c.V0;
        c.A1 = c.A1 - 0x1u;
        c.A1 = c.A1 << 16;
        c.RA = 0x80023610u;
        c.A1 = (uint)((int)c.A1 >> 16);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023ABC(c, m);
        mem.WriteU32((c.S1 + 0x8u), c.V0);
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetDrawOffset_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        c.V0 = 0u | 0x0002u;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        mem.WriteU8((c.S0 + 0x3u), (byte)c.V0);
        c.A0 = (uint)(short)mem.ReadU16(c.A1);
        c.A1 = (uint)(short)mem.ReadU16((c.A1 + 0x2u));
        c.RA = 0x80023654u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023B88(c, m);
        mem.WriteU32((c.S0 + 0x4u), c.V0);
        mem.WriteU32((c.S0 + 0x8u), 0u);
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetPriority_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0002u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        if (c.A1 == 0u) {
            c.V1 = 0xE6000000u;
            goto L80023684;
        }
        c.V1 = 0xE6000000u;
        c.V1 = c.V1 | 0x0002u;
        L80023684: ;
        c.V0 = 0u < c.A2 ? 1u : 0u;
        c.V0 = c.V1 | c.V0;
        mem.WriteU32((c.A0 + 0x4u), c.V0);
        mem.WriteU32((c.A0 + 0x8u), 0u);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetDrawMode_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        c.A0 = c.A1;
        c.V0 = 0u | 0x0002u;
        c.A1 = c.A2;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = mem.ReadU32((c.SP + 0x30u));
        c.A2 = c.A3 & 0xFFFFu;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.RA = 0x800236C8u;
        mem.WriteU8((c.S0 + 0x3u), (byte)c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023994(c, m);
        mem.WriteU32((c.S0 + 0x4u), c.V0);
        c.RA = 0x800236D4u;
        c.A0 = c.S1;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023BD0(c, m);
        mem.WriteU32((c.S0 + 0x8u), c.V0);
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetDrawEnv_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A1;
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x20u), c.RA);
        c.A0 = (uint)(short)mem.ReadU16(c.S0);
        c.A1 = (uint)(short)mem.ReadU16((c.S0 + 0x2u));
        c.RA = 0x80023718u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800239F0(c, m);
        mem.WriteU32((c.S1 + 0x4u), c.V0);
        c.A0 = mem.ReadU16((c.S0 + 0x4u));
        c.V0 = mem.ReadU16(c.S0);
        c.A1 = mem.ReadU16((c.S0 + 0x2u));
        c.A0 = c.A0 + c.V0;
        c.A0 = c.A0 - 0x1u;
        c.A0 = c.A0 << 16;
        c.V0 = mem.ReadU16((c.S0 + 0x6u));
        c.A0 = (uint)((int)c.A0 >> 16);
        c.A1 = c.A1 + c.V0;
        c.A1 = c.A1 - 0x1u;
        c.A1 = c.A1 << 16;
        c.RA = 0x80023750u;
        c.A1 = (uint)((int)c.A1 >> 16);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023ABC(c, m);
        mem.WriteU32((c.S1 + 0x8u), c.V0);
        c.A0 = (uint)(short)mem.ReadU16((c.S0 + 0x8u));
        c.A1 = (uint)(short)mem.ReadU16((c.S0 + 0xAu));
        c.RA = 0x80023764u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023B88(c, m);
        mem.WriteU32((c.S1 + 0xCu), c.V0);
        c.A0 = mem.ReadU8((c.S0 + 0x17u));
        c.A1 = mem.ReadU8((c.S0 + 0x16u));
        c.A2 = mem.ReadU16((c.S0 + 0x14u));
        c.RA = 0x8002377Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023994(c, m);
        c.A0 = c.S0 + 0xCu;
        c.RA = 0x80023788u;
        mem.WriteU32((c.S1 + 0x10u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023BD0(c, m);
        mem.WriteU32((c.S1 + 0x14u), c.V0);
        c.V0 = 0xE6000000u;
        mem.WriteU32((c.S1 + 0x18u), c.V0);
        c.V0 = mem.ReadU8((c.S0 + 0x18u));
        if (c.V0 == 0u) {
            c.T0 = 0u | 0x0007u;
            goto L80023974;
        }
        c.T0 = 0u | 0x0007u;
        c.V0 = mem.ReadU16(c.S0);
        mem.WriteU16((c.SP + 0x10u), (ushort)c.V0);
        c.V0 = mem.ReadU16((c.S0 + 0x2u));
        mem.WriteU16((c.SP + 0x12u), (ushort)c.V0);
        c.V0 = mem.ReadU16((c.S0 + 0x4u));
        mem.WriteU16((c.SP + 0x14u), (ushort)c.V0);
        c.V1 = mem.ReadU16((c.S0 + 0x6u));
        c.V0 = c.V0 << 16;
        mem.WriteU16((c.SP + 0x16u), (ushort)c.V1);
        c.V1 = (uint)((int)c.V0 >> 16);
        if ((int)c.V1 < 0) {
            c.V0 = 0u;
            goto L80023810;
        }
        c.V0 = 0u;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Cu;
        c.V0 = mem.ReadU16(c.V0);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.A0 = c.V0 - 0x1u;
        c.V0 = (int)c.A0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.V1;
            goto L80023810;
        }
        c.V0 = c.V1;
        c.V1 = c.A0;
        c.V0 = c.V1;
        L80023810: ;
        c.V1 = (uint)(short)mem.ReadU16((c.SP + 0x16u));
        if ((int)c.V1 < 0) {
            mem.WriteU16((c.SP + 0x14u), (ushort)c.V0);
            goto L80023854;
        }
        mem.WriteU16((c.SP + 0x14u), (ushort)c.V0);
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Au;
        c.V0 = mem.ReadU16(c.V0);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.A0 = c.V0 - 0x1u;
        c.V0 = (int)c.A0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.V1;
            goto L80023858;
        }
        c.V0 = c.V1;
        c.V1 = c.A0;
        c.V0 = c.V1;
        goto L80023858;
        L80023854: ;
        c.V0 = 0u;
        L80023858: ;
        c.V1 = mem.ReadU16((c.SP + 0x10u));
        mem.WriteU16((c.SP + 0x16u), (ushort)c.V0);
        c.V0 = c.V1 & 0x003Fu;
        if (c.V0 != 0u) {
            c.A2 = c.T0 << 2;
            goto L80023880;
        }
        c.A2 = c.T0 << 2;
        c.V0 = mem.ReadU16((c.SP + 0x14u));
        c.V0 = c.V0 & 0x003Fu;
        if (c.V0 == 0u) {
            c.A1 = c.T0 << 2;
            goto L8002391C;
        }
        c.A1 = c.T0 << 2;
        L80023880: ;
        c.T0 = c.T0 + 0x1u;
        c.A1 = c.T0 << 2;
        c.T0 = c.T0 + 0x1u;
        c.V0 = mem.ReadU16((c.S0 + 0x8u));
        c.A2 = c.A2 + c.S1;
        c.V0 = c.V1 - c.V0;
        mem.WriteU16((c.SP + 0x10u), (ushort)c.V0);
        c.V0 = mem.ReadU16((c.SP + 0x12u));
        c.V1 = mem.ReadU16((c.S0 + 0xAu));
        c.A0 = 0x60000000u;
        c.V0 = c.V0 - c.V1;
        mem.WriteU16((c.SP + 0x12u), (ushort)c.V0);
        c.V0 = mem.ReadU8((c.S0 + 0x1Bu));
        c.V1 = mem.ReadU8((c.S0 + 0x1Au));
        c.V0 = c.V0 << 16;
        c.V1 = c.V1 << 8;
        c.V1 = c.V1 | c.A0;
        c.A0 = mem.ReadU8((c.S0 + 0x19u));
        c.V0 = c.V0 | c.V1;
        c.V0 = c.V0 | c.A0;
        mem.WriteU32(c.A2, c.V0);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        c.A1 = c.A1 + c.S1;
        mem.WriteU32(c.A1, c.V0);
        c.V0 = c.T0 << 2;
        c.V1 = mem.ReadU32((c.SP + 0x14u));
        c.V0 = c.V0 + c.S1;
        mem.WriteU32(c.V0, c.V1);
        c.V0 = mem.ReadU16((c.SP + 0x10u));
        c.V1 = mem.ReadU16((c.S0 + 0x8u));
        c.V0 = c.V0 + c.V1;
        mem.WriteU16((c.SP + 0x10u), (ushort)c.V0);
        c.V0 = mem.ReadU16((c.SP + 0x12u));
        c.V1 = mem.ReadU16((c.S0 + 0xAu));
        c.T0 = c.T0 + 0x1u;
        c.V0 = c.V0 + c.V1;
        mem.WriteU16((c.SP + 0x12u), (ushort)c.V0);
        goto L80023974;
        L8002391C: ;
        c.T0 = c.T0 + 0x1u;
        c.A2 = c.T0 << 2;
        c.T0 = c.T0 + 0x1u;
        c.A3 = c.T0 << 2;
        c.T0 = c.T0 + 0x1u;
        c.A1 = c.A1 + c.S1;
        c.A0 = 0x02000000u;
        c.V0 = mem.ReadU8((c.S0 + 0x1Bu));
        c.V1 = mem.ReadU8((c.S0 + 0x1Au));
        c.V0 = c.V0 << 16;
        c.V1 = c.V1 << 8;
        c.V1 = c.V1 | c.A0;
        c.A0 = mem.ReadU8((c.S0 + 0x19u));
        c.V0 = c.V0 | c.V1;
        c.V0 = c.V0 | c.A0;
        mem.WriteU32(c.A1, c.V0);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        c.A2 = c.A2 + c.S1;
        mem.WriteU32(c.A2, c.V0);
        c.V0 = mem.ReadU32((c.SP + 0x14u));
        c.A3 = c.A3 + c.S1;
        mem.WriteU32(c.A3, c.V0);
        L80023974: ;
        c.V0 = c.T0 - 0x1u;
        mem.WriteU8((c.S1 + 0x3u), (byte)c.V0);
        c.RA = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80023994(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x2360u;
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 - 0x1u;
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L800239D0;
        }
        if (c.A1 == 0u) {
            c.V1 = 0xE1000000u;
            goto L800239C0;
        }
        c.V1 = 0xE1000000u;
        c.V1 = c.V1 | 0x0800u;
        L800239C0: ;
        if (c.A0 == 0u) {
            c.V0 = c.A2 & 0x27FFu;
            goto L800239E8;
        }
        c.V0 = c.A2 & 0x27FFu;
        c.V0 = c.V0 | 0x1000u;
        goto L800239E8;
        L800239D0: ;
        if (c.A1 == 0u) {
            c.V1 = 0xE1000000u;
            goto L800239DC;
        }
        c.V1 = 0xE1000000u;
        c.V1 = c.V1 | 0x0200u;
        L800239DC: ;
        if (c.A0 == 0u) {
            c.V0 = c.A2 & 0x09FFu;
            goto L800239E8;
        }
        c.V0 = c.A2 & 0x09FFu;
        c.V0 = c.V0 | 0x0400u;
        L800239E8: ;
        c.V0 = c.V1 | c.V0;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800239F0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A0 = c.A0 << 16;
        c.A0 = (uint)((int)c.A0 >> 16);
        if ((int)c.A0 < 0) {
            c.V0 = 0u;
            goto L80023A30;
        }
        c.V0 = 0u;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Cu;
        c.V0 = mem.ReadU16(c.V0);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.A2 = c.V0 - 0x1u;
        c.V0 = (int)c.A2 < (int)c.A0 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.A0;
            goto L80023A30;
        }
        c.V0 = c.A0;
        c.A0 = c.A2;
        c.V0 = c.A0;
        L80023A30: ;
        c.A0 = c.V0;
        c.V0 = c.A1 << 16;
        c.V1 = (uint)((int)c.V0 >> 16);
        if ((int)c.V1 < 0) {
            c.A1 = 0u;
            goto L80023A74;
        }
        c.A1 = 0u;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Au;
        c.V0 = mem.ReadU16(c.V0);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.A1 = c.V0 - 0x1u;
        c.V0 = (int)c.A1 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80023A70;
        }
        c.V1 = c.A1;
        L80023A70: ;
        c.A1 = c.V1;
        L80023A74: ;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x2360u;
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 - 0x1u;
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V1 = c.A1 & 0x0FFFu;
            goto L80023AA4;
        }
        c.V1 = c.A1 & 0x0FFFu;
        c.V1 = c.A1 & 0x03FFu;
        c.V1 = c.V1 << 10;
        c.V0 = c.A0 & 0x03FFu;
        goto L80023AAC;
        L80023AA4: ;
        c.V1 = c.V1 << 12;
        c.V0 = c.A0 & 0x0FFFu;
        L80023AAC: ;
        c.A0 = 0xE3000000u;
        c.V0 = c.V0 | c.A0;
        c.V0 = c.V1 | c.V0;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80023ABC(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A0 = c.A0 << 16;
        c.A0 = (uint)((int)c.A0 >> 16);
        if ((int)c.A0 < 0) {
            c.V0 = 0u;
            goto L80023AFC;
        }
        c.V0 = 0u;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Cu;
        c.V0 = mem.ReadU16(c.V0);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.A2 = c.V0 - 0x1u;
        c.V0 = (int)c.A2 < (int)c.A0 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.A0;
            goto L80023AFC;
        }
        c.V0 = c.A0;
        c.A0 = c.A2;
        c.V0 = c.A0;
        L80023AFC: ;
        c.A0 = c.V0;
        c.V0 = c.A1 << 16;
        c.V1 = (uint)((int)c.V0 >> 16);
        if ((int)c.V1 < 0) {
            c.A1 = 0u;
            goto L80023B40;
        }
        c.A1 = 0u;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Au;
        c.V0 = mem.ReadU16(c.V0);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.A1 = c.V0 - 0x1u;
        c.V0 = (int)c.A1 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80023B3C;
        }
        c.V1 = c.A1;
        L80023B3C: ;
        c.A1 = c.V1;
        L80023B40: ;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x2360u;
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 - 0x1u;
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V1 = c.A1 & 0x0FFFu;
            goto L80023B70;
        }
        c.V1 = c.A1 & 0x0FFFu;
        c.V1 = c.A1 & 0x03FFu;
        c.V1 = c.V1 << 10;
        c.V0 = c.A0 & 0x03FFu;
        goto L80023B78;
        L80023B70: ;
        c.V1 = c.V1 << 12;
        c.V0 = c.A0 & 0x0FFFu;
        L80023B78: ;
        c.A0 = 0xE4000000u;
        c.V0 = c.V0 | c.A0;
        c.V0 = c.V1 | c.V0;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80023B88(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x2360u;
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 - 0x1u;
        c.V0 = c.V0 < 0x00000002u ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V1 = c.A1 & 0x0FFFu;
            goto L80023BB8;
        }
        c.V1 = c.A1 & 0x0FFFu;
        c.V1 = c.A1 & 0x07FFu;
        c.V1 = c.V1 << 11;
        c.V0 = c.A0 & 0x07FFu;
        goto L80023BC0;
        L80023BB8: ;
        c.V1 = c.V1 << 12;
        c.V0 = c.A0 & 0x0FFFu;
        L80023BC0: ;
        c.A0 = 0xE5000000u;
        c.V0 = c.V0 | c.A0;
        c.V0 = c.V1 | c.V0;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80023BD0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        if (c.A0 != 0u) {
            c.SP = c.SP - 0x10u;
            goto L80023BE0;
        }
        c.SP = c.SP - 0x10u;
        c.V0 = 0u;
        goto L80023C48;
        L80023BE0: ;
        c.A1 = mem.ReadU8(c.A0);
        c.A1 = c.A1 >> 3;
        mem.WriteU32(c.SP, c.A1);
        c.A2 = (uint)(short)mem.ReadU16((c.A0 + 0x4u));
        c.A2 = 0u - c.A2;
        c.A2 = c.A2 & 0x00FFu;
        c.A2 = (uint)((int)c.A2 >> 3);
        mem.WriteU32((c.SP + 0x8u), c.A2);
        c.V0 = mem.ReadU8((c.A0 + 0x2u));
        c.A1 = c.A1 << 10;
        c.V0 = c.V0 >> 3;
        mem.WriteU32((c.SP + 0x4u), c.V0);
        c.V0 = c.V0 << 15;
        c.V1 = (uint)(short)mem.ReadU16((c.A0 + 0x6u));
        c.A0 = 0xE2000000u;
        c.A1 = c.A1 | c.A0;
        c.V0 = c.V0 | c.A1;
        c.V1 = 0u - c.V1;
        c.V1 = c.V1 & 0x00FFu;
        c.V1 = (uint)((int)c.V1 >> 3);
        c.A0 = c.V1 << 5;
        c.V0 = c.V0 | c.A0;
        c.V0 = c.V0 | c.A2;
        mem.WriteU32((c.SP + 0xCu), c.V1);
        L80023C48: ;
        c.SP = c.SP + 0x10u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80023C54(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x2360u;
        c.V0 = mem.ReadU8(c.V0);
        c.V1 = c.V0 & 0x00FFu;
        c.V0 = 0u | 0x0001u;
        if (c.V1 == c.V0) {
            c.V0 = 0u | 0x0002u;
            goto L80023C84;
        }
        c.V0 = 0u | 0x0002u;
        if (c.V1 == c.V0) {
            goto L80023CAC;
        }
        goto L80023D04;
        L80023C84: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Du));
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0400u;
            goto L80023D04;
        }
        c.V0 = 0u | 0x0400u;
        c.V1 = (uint)(short)mem.ReadU16((c.A0 + 0x4u));
        c.A0 = (uint)(short)mem.ReadU16(c.A0);
        L80023CA0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = c.V0 - c.V1;
        c.V0 = c.V0 - c.A0;
        goto L80023D08;
        L80023CAC: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x235Du));
        if (c.V0 == 0u) {
            goto L80023CE4;
        }
        c.V0 = mem.ReadU16((c.A0 + 0x4u));
        c.A0 = (uint)(short)mem.ReadU16(c.A0);
        c.V0 = c.V0 << 16;
        c.V1 = (uint)((int)c.V0 >> 16);
        c.V0 = c.V0 >> 31;
        c.V1 = c.V1 + c.V0;
        c.V1 = (uint)((int)c.V1 >> 1);
        c.V0 = 0u | 0x0400u;
        goto L80023CA0;
        L80023CE4: ;
        c.V0 = mem.ReadU16(c.A0);
        c.V0 = c.V0 << 16;
        c.V1 = (uint)((int)c.V0 >> 16);
        c.V0 = c.V0 >> 31;
        c.V1 = c.V1 + c.V0;
        c.V0 = (uint)((int)c.V1 >> 1);
        goto L80023D08;
        L80023D04: ;
        c.V0 = (uint)(short)mem.ReadU16(c.A0);
        L80023D08: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80023D10(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V0 = mem.ReadU32(c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80023D28(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A1;
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x2270u));
        mem.WriteU32((c.SP + 0x18u), c.RA);
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.V0 = mem.ReadU32(c.A1);
        c.V1 = 0x08000000u;
        c.V0 = c.V0 | c.V1;
        mem.WriteU32(c.A1, c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2274u));
        mem.WriteU32(c.V0, 0u);
        c.V0 = c.S0 << 2;
        c.V0 = c.V0 - 0x4u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x227Cu));
        c.A0 = c.A0 + c.V0;
        mem.WriteU32(c.V1, c.A0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2278u));
        c.V1 = 0x11000000u;
        mem.WriteU32(c.V0, c.S0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2274u));
        c.V1 = c.V1 | 0x0002u;
        mem.WriteU32(c.V0, c.V1);
        c.RA = 0x80023DA4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024EE0(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2274u));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            c.V0 = c.S0;
            goto L80023DF8;
        }
        c.V0 = c.S0;
        c.S1 = 0x01000000u;
        L80023DC8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80023DD0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024F14(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L80023DF8;
        }
        c.V0 = 0xFFFFFFFFu;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2274u));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = c.V0 & c.S1;
        if (c.V0 != 0u) {
            c.V0 = c.S0;
            goto L80023DC8;
        }
        c.V0 = c.S0;
        L80023DF8: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80023E10(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        c.T0 = c.A0;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        mem.WriteU32((c.SP + 0x14u), c.S1);
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.V1 = (uint)(short)mem.ReadU16((c.T0 + 0x4u));
        if ((int)c.V1 < 0) {
            c.T1 = c.A1;
            goto L80023E68;
        }
        c.T1 = c.A1;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Cu;
        c.V0 = mem.ReadU16(c.V0);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.A0 = c.V0 - 0x1u;
        c.V0 = (int)c.A0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.V1;
            goto L80023E6C;
        }
        c.V0 = c.V1;
        c.V1 = c.A0;
        c.V0 = c.V1;
        goto L80023E6C;
        L80023E68: ;
        c.V0 = 0u;
        L80023E6C: ;
        c.V1 = (uint)(short)mem.ReadU16((c.T0 + 0x6u));
        if ((int)c.V1 < 0) {
            mem.WriteU16((c.T0 + 0x4u), (ushort)c.V0);
            goto L80023EAC;
        }
        mem.WriteU16((c.T0 + 0x4u), (ushort)c.V0);
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x235Au;
        c.V0 = mem.ReadU16(c.V0);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.A0 = c.V0 - 0x1u;
        c.V0 = (int)c.A0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80023EB0;
        }
        c.V1 = c.A0;
        goto L80023EB0;
        L80023EAC: ;
        c.V1 = 0u;
        L80023EB0: ;
        c.V0 = mem.ReadU16(c.T0);
        c.V0 = c.V0 & 0x003Fu;
        if (c.V0 != 0u) {
            mem.WriteU16((c.T0 + 0x6u), (ushort)c.V1);
            goto L80023ED8;
        }
        mem.WriteU16((c.T0 + 0x6u), (ushort)c.V1);
        c.V0 = mem.ReadU16((c.T0 + 0x4u));
        c.V0 = c.V0 & 0x003Fu;
        if (c.V0 == 0u) {
            c.V0 = 0x04FF0000u;
            goto L80023FB0;
        }
        c.V0 = 0x04FF0000u;
        L80023ED8: ;
        c.A0 = 0x00FF0000u;
        c.A0 = c.A0 | 0xFFFFu;
        c.A1 = 0xE4FF0000u;
        c.A1 = c.A1 | 0xFFFFu;
        c.A3 = 0x03FF0000u;
        c.A2 = 0x800A0000u;
        c.A2 = c.A2 - 0x2380u;
        c.V0 = c.A2 & c.A0;
        c.V1 = 0x07000000u;
        c.V0 = c.V0 | c.V1;
        c.S0 = 0xE3000000u;
        c.S1 = 0xE5000000u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x23A0u), c.V0);
        c.V0 = 0xE6000000u;
        c.A0 = c.T1 & c.A0;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2390u), c.V0);
        c.V0 = 0x60000000u;
        c.A0 = c.A0 | c.V0;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x239Cu), c.S0);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2398u), c.A1);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2394u), c.S1);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x238Cu), c.A0);
        c.V0 = mem.ReadU32(c.T0);
        c.A3 = c.A3 | 0xFFFFu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2388u), c.V0);
        c.V0 = mem.ReadU32((c.T0 + 0x4u));
        mem.WriteU32(c.A2, c.A3);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2384u), c.V0);
        c.RA = 0x80023F70u;
        c.A0 = 0u | 0x0003u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024600(c, m);
        c.V0 = c.V0 | c.S0;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x237Cu), c.V0);
        c.RA = 0x80023F84u;
        c.A0 = 0u | 0x0004u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024600(c, m);
        c.V1 = 0xE4000000u;
        c.V0 = c.V0 | c.V1;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2378u), c.V0);
        c.RA = 0x80023F9Cu;
        c.A0 = 0u | 0x0005u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024600(c, m);
        c.V0 = c.V0 | c.S1;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2374u), c.V0);
        goto L80024004;
        L80023FB0: ;
        c.V0 = c.V0 | 0xFFFFu;
        c.V1 = 0x00FF0000u;
        c.V1 = c.V1 | 0xFFFFu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x23A0u), c.V0);
        c.V0 = 0xE6000000u;
        c.V1 = c.T1 & c.V1;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x239Cu), c.V0);
        c.V0 = 0x02000000u;
        c.V1 = c.V1 | c.V0;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2398u), c.V1);
        c.V0 = mem.ReadU32(c.T0);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2394u), c.V0);
        c.V0 = mem.ReadU32((c.T0 + 0x4u));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At - 0x2390u), c.V0);
        L80024004: ;
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 - 0x23A0u;
        c.RA = 0x80024014u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800245B4(c, m);
        c.V0 = 0u;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024030(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x40u;
        mem.WriteU32((c.SP + 0x24u), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x28u), c.S2);
        c.S2 = c.A1;
        mem.WriteU32((c.SP + 0x38u), c.RA);
        mem.WriteU32((c.SP + 0x34u), c.S5);
        mem.WriteU32((c.SP + 0x30u), c.S4);
        mem.WriteU32((c.SP + 0x2Cu), c.S3);
        c.RA = 0x8002405Cu;
        mem.WriteU32((c.SP + 0x20u), c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024EE0(c, m);
        c.A0 = (uint)(short)mem.ReadU16((c.S1 + 0x4u));
        c.S5 = 0u;
        if ((int)c.A0 < 0) {
            c.V1 = c.A0;
            goto L8002409C;
        }
        c.V1 = c.A0;
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x235Cu;
        c.V0 = mem.ReadU16(c.A1);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.V0 = (int)c.V0 < (int)c.A0 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L800240A0;
        }
        c.V1 = mem.ReadU16(c.A1);
        goto L800240A0;
        L8002409C: ;
        c.V1 = 0u;
        L800240A0: ;
        c.A1 = (uint)(short)mem.ReadU16((c.S1 + 0x6u));
        mem.WriteU16((c.S1 + 0x4u), (ushort)c.V1);
        if ((int)c.A1 < 0) {
            c.V1 = c.A1;
            goto L800240E0;
        }
        c.V1 = c.A1;
        c.A2 = 0x80040000u;
        c.A2 = c.A2 - 0x235Au;
        c.V0 = mem.ReadU16(c.A2);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.V0 = (int)c.V0 < (int)c.A1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.A0 = c.V1;
            goto L800240E4;
        }
        c.A0 = c.V1;
        c.A0 = mem.ReadU16(c.A2);
        c.V0 = c.A0 << 16;
        goto L800240E8;
        L800240E0: ;
        c.A0 = 0u;
        L800240E4: ;
        c.V0 = c.A0 << 16;
        L800240E8: ;
        c.V1 = (uint)(short)mem.ReadU16((c.S1 + 0x4u));
        c.V0 = (uint)((int)c.V0 >> 16);
        { var _r = (long)(int)c.V1 * (int)c.V0; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        mem.WriteU16((c.S1 + 0x6u), (ushort)c.A0);
        c.V0 = c.LO;
        c.V0 = c.V0 + 0x1u;
        c.V1 = c.V0 >> 31;
        c.V0 = c.V0 + c.V1;
        c.A0 = (uint)((int)c.V0 >> 1);
        if ((int)c.A0 > 0) {
            c.S0 = (uint)((int)c.V0 >> 5);
            goto L8002411C;
        }
        c.S0 = (uint)((int)c.V0 >> 5);
        c.V0 = 0xFFFFFFFFu;
        goto L8002425C;
        L8002411C: ;
        c.V1 = c.S0;
        c.V0 = c.V1 << 4;
        c.S0 = c.A0 - c.V0;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.S4 = c.V1;
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x04000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            c.A0 = 0xA0000000u;
            goto L8002417C;
        }
        c.A0 = 0xA0000000u;
        c.S3 = 0x04000000u;
        L8002414C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80024154u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024F14(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L8002425C;
        }
        c.V0 = 0xFFFFFFFFu;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = c.V0 & c.S3;
        if (c.V0 == 0u) {
            c.A0 = 0xA0000000u;
            goto L8002414C;
        }
        c.A0 = 0xA0000000u;
        L8002417C: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.V0 = 0x04000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2290u));
        c.V0 = 0x01000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2290u));
        if (c.S5 == 0u) {
            goto L800241B0;
        }
        c.A0 = 0xB0000000u;
        L800241B0: ;
        mem.WriteU32(c.V0, c.A0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2290u));
        c.V0 = mem.ReadU32(c.S1);
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2290u));
        c.V0 = mem.ReadU32((c.S1 + 0x4u));
        c.S0 = c.S0 - 0x1u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0xFFFFFFFFu;
        if (c.S0 == c.V0) {
            goto L8002420C;
        }
        c.A0 = 0xFFFFFFFFu;
        L800241EC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V1 = mem.ReadU32(c.S2);
        c.S2 = c.S2 + 0x4u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2290u));
        c.S0 = c.S0 - 0x1u;
        mem.WriteU32(c.V0, c.V1);
        if (c.S0 != c.A0) {
            goto L800241EC;
        }
        L8002420C: ;
        if (c.S4 == 0u) {
            c.V1 = 0x04000000u;
            goto L80024258;
        }
        c.V1 = 0x04000000u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V1 = c.V1 | 0x0002u;
        mem.WriteU32(c.V0, c.V1);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2288u));
        c.A0 = 0x01000000u;
        mem.WriteU32(c.V0, c.S2);
        c.V0 = c.S4 << 16;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2284u));
        c.V0 = c.V0 | 0x0010u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.A0 = c.A0 | 0x0201u;
        mem.WriteU32(c.V0, c.A0);
        L80024258: ;
        c.V0 = 0u;
        L8002425C: ;
        c.RA = mem.ReadU32((c.SP + 0x38u));
        c.S5 = mem.ReadU32((c.SP + 0x34u));
        c.S4 = mem.ReadU32((c.SP + 0x30u));
        c.S3 = mem.ReadU32((c.SP + 0x2Cu));
        c.S2 = mem.ReadU32((c.SP + 0x28u));
        c.S1 = mem.ReadU32((c.SP + 0x24u));
        c.S0 = mem.ReadU32((c.SP + 0x20u));
        c.SP = c.SP + 0x40u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024284(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x38u;
        mem.WriteU32((c.SP + 0x24u), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x28u), c.S2);
        c.S2 = c.A1;
        mem.WriteU32((c.SP + 0x34u), c.RA);
        mem.WriteU32((c.SP + 0x30u), c.S4);
        mem.WriteU32((c.SP + 0x2Cu), c.S3);
        c.RA = 0x800242ACu;
        mem.WriteU32((c.SP + 0x20u), c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024EE0(c, m);
        c.A0 = (uint)(short)mem.ReadU16((c.S1 + 0x4u));
        if ((int)c.A0 < 0) {
            c.V1 = c.A0;
            goto L800242EC;
        }
        c.V1 = c.A0;
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x235Cu;
        c.V0 = mem.ReadU16(c.A1);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.V0 = (int)c.V0 < (int)c.A0 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L800242F0;
        }
        c.V1 = mem.ReadU16(c.A1);
        goto L800242F0;
        L800242EC: ;
        c.V1 = 0u;
        L800242F0: ;
        c.A1 = (uint)(short)mem.ReadU16((c.S1 + 0x6u));
        mem.WriteU16((c.S1 + 0x4u), (ushort)c.V1);
        if ((int)c.A1 < 0) {
            c.V1 = c.A1;
            goto L80024330;
        }
        c.V1 = c.A1;
        c.A2 = 0x80040000u;
        c.A2 = c.A2 - 0x235Au;
        c.V0 = mem.ReadU16(c.A2);
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        c.V0 = (int)c.V0 < (int)c.A1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.A0 = c.V1;
            goto L80024334;
        }
        c.A0 = c.V1;
        c.A0 = mem.ReadU16(c.A2);
        c.V0 = c.A0 << 16;
        goto L80024338;
        L80024330: ;
        c.A0 = 0u;
        L80024334: ;
        c.V0 = c.A0 << 16;
        L80024338: ;
        c.V1 = (uint)(short)mem.ReadU16((c.S1 + 0x4u));
        c.V0 = (uint)((int)c.V0 >> 16);
        { var _r = (long)(int)c.V1 * (int)c.V0; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        mem.WriteU16((c.S1 + 0x6u), (ushort)c.A0);
        c.V0 = c.LO;
        c.V0 = c.V0 + 0x1u;
        c.V1 = c.V0 >> 31;
        c.V0 = c.V0 + c.V1;
        c.A0 = (uint)((int)c.V0 >> 1);
        if ((int)c.A0 > 0) {
            c.S0 = (uint)((int)c.V0 >> 5);
            goto L8002436C;
        }
        c.S0 = (uint)((int)c.V0 >> 5);
        c.V0 = 0xFFFFFFFFu;
        goto L800244FC;
        L8002436C: ;
        c.V1 = c.S0;
        c.V0 = c.V1 << 4;
        c.S0 = c.A0 - c.V0;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.S4 = c.V1;
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x04000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            goto L800243CC;
        }
        c.S3 = 0x04000000u;
        L8002439C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x800243A4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024F14(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L800244FC;
        }
        c.V0 = 0xFFFFFFFFu;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = c.V0 & c.S3;
        if (c.V0 == 0u) {
            goto L8002439C;
        }
        L800243CC: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.V0 = 0x04000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2290u));
        c.V0 = 0x01000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2290u));
        c.V0 = 0xC0000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2290u));
        c.V0 = mem.ReadU32(c.S1);
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2290u));
        c.V0 = mem.ReadU32((c.S1 + 0x4u));
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x08000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            goto L80024478;
        }
        c.S1 = 0x08000000u;
        L80024448: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80024450u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024F14(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L800244FC;
        }
        c.V0 = 0xFFFFFFFFu;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = c.V0 & c.S1;
        if (c.V0 == 0u) {
            goto L80024448;
        }
        L80024478: ;
        c.S0 = c.S0 - 0x1u;
        c.V0 = 0xFFFFFFFFu;
        if (c.S0 == c.V0) {
            goto L800244AC;
        }
        c.V1 = 0xFFFFFFFFu;
        L8002448C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2290u));
        c.V0 = mem.ReadU32(c.V0);
        c.S0 = c.S0 - 0x1u;
        mem.WriteU32(c.S2, c.V0);
        if (c.S0 != c.V1) {
            c.S2 = c.S2 + 0x4u;
            goto L8002448C;
        }
        c.S2 = c.S2 + 0x4u;
        L800244AC: ;
        if (c.S4 == 0u) {
            c.V1 = 0x04000000u;
            goto L800244F8;
        }
        c.V1 = 0x04000000u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V1 = c.V1 | 0x0003u;
        mem.WriteU32(c.V0, c.V1);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2288u));
        c.A0 = 0x01000000u;
        mem.WriteU32(c.V0, c.S2);
        c.V0 = c.S4 << 16;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2284u));
        c.V0 = c.V0 | 0x0010u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.A0 = c.A0 | 0x0200u;
        mem.WriteU32(c.V0, c.A0);
        L800244F8: ;
        c.V0 = 0u;
        L800244FC: ;
        c.RA = mem.ReadU32((c.SP + 0x34u));
        c.S4 = mem.ReadU32((c.SP + 0x30u));
        c.S3 = mem.ReadU32((c.SP + 0x2Cu));
        c.S2 = mem.ReadU32((c.SP + 0x28u));
        c.S1 = mem.ReadU32((c.SP + 0x24u));
        c.S0 = mem.ReadU32((c.SP + 0x20u));
        c.SP = c.SP + 0x38u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024520(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        mem.WriteU32(c.V0, c.A0);
        c.V0 = c.A0 >> 24;
        c.At = 0x800A0000u;
        c.At = c.At - 0x2360u;
        c.At = c.At + c.V0;
        mem.WriteU8(c.At, (byte)c.A0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002454C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.At = 0x800A0000u;
        c.At = c.At - 0x2360u;
        c.At = c.At + c.A0;
        c.V0 = mem.ReadU8(c.At);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024564(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x8u;
        c.A2 = c.A1 - 0x1u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.V0 = 0x04000000u;
        mem.WriteU32(c.V1, c.V0);
        if (c.A1 == 0u) {
            c.V0 = 0u;
            goto L800245A8;
        }
        c.V0 = 0u;
        c.A1 = 0xFFFFFFFFu;
        L80024588: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V1 = mem.ReadU32(c.A0);
        c.A0 = c.A0 + 0x4u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2290u));
        c.A2 = c.A2 - 0x1u;
        mem.WriteU32(c.V0, c.V1);
        if (c.A2 != c.A1) {
            c.V0 = 0u;
            goto L80024588;
        }
        c.V0 = 0u;
        L800245A8: ;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800245B4(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x04000000u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V1 = c.V1 | 0x0002u;
        mem.WriteU32(c.V0, c.V1);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2288u));
        mem.WriteU32(c.V0, c.A0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2284u));
        c.V1 = 0x01000000u;
        mem.WriteU32(c.V0, 0u);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.V1 = c.V1 | 0x0401u;
        mem.WriteU32(c.V0, c.V1);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024600(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x10000000u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.A0 = c.A0 | c.V0;
        mem.WriteU32(c.V1, c.A0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2290u));
        c.V1 = 0x00FF0000u;
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = c.V1 | 0xFFFFu;
        c.V0 = c.V0 & c.V1;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024630(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.A3 = c.A2;
        c.RA = 0x80024644u;
        c.A2 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024654(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024654(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        c.S3 = c.A0;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A1;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A2;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        mem.WriteU32((c.SP + 0x20u), c.RA);
        c.RA = 0x80024680u;
        c.S2 = c.A3;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024EE0(c, m);
        goto L800246A0;
        L80024688: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80024690u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024F14(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L80024928;
        }
        c.V0 = 0xFFFFFFFFu;
        c.RA = 0x800246A0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024948(c, m);
        L800246A0: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x225Cu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.V0 = c.V0 + 0x1u;
        c.V0 = c.V0 & 0x003Fu;
        if (c.V0 == c.V1) {
            goto L80024688;
        }
        c.RA = 0x800246C8u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie(c, m);
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x2358u;
        c.A0 = 0u | 0x0001u;
        mem.WriteU32(c.V1, c.A0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU8((c.V1 - 0x235Fu));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2254u), c.V0);
        if (c.V1 == 0u) {
            c.A0 = 0x04000000u;
            goto L80024740;
        }
        c.A0 = 0x04000000u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2258u));
        if (c.V1 != c.V0) {
            goto L800247A0;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            goto L800247A0;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2354u));
        if (c.V0 != 0u) {
            goto L800247A0;
        }
        L80024740: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        L80024748: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.V1);
        c.V0 = c.V0 & c.A0;
        if (c.V0 == 0u) {
            goto L80024748;
        }
        c.A0 = c.S0;
        {
        var _t80024764 = c.S3;
        c.RA = 0x8002476Cu;
        c.A1 = c.S2;
        Dispatcher.Call(c, m, _t80024764);
        }
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x2254u));
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x226Cu;
        mem.WriteU32(c.V0, c.S3);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2268u), c.S0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2264u), c.S2);
        c.RA = 0x80024798u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie(c, m);
        c.V0 = 0u;
        goto L80024928;
        L800247A0: ;
        c.A1 = 0x80020000u;
        c.A1 = c.A1 + 0x4948u;
        c.RA = 0x800247B0u;
        c.A0 = 0u | 0x0002u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DMACallback_movie(c, m);
        if (c.S1 == 0u) {
            c.A2 = 0u;
            goto L80024864;
        }
        c.A2 = 0u;
        c.T0 = 0x800A0000u;
        c.T0 = c.T0 + 0x4644u;
        c.A3 = c.S0;
        c.V0 = c.S1;
        L800247C8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if ((int)c.V0 >= 0) {
            goto L800247D4;
        }
        c.V0 = c.V0 + 0x3u;
        L800247D4: ;
        c.V0 = (uint)((int)c.V0 >> 2);
        c.V0 = (int)c.A2 < (int)c.V0 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.A0 = c.A2 << 2;
            goto L80024818;
        }
        c.A0 = c.A2 << 2;
        c.A1 = mem.ReadU32(c.A3);
        c.A3 = c.A3 + 0x4u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.A2 = c.A2 + 0x1u;
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 5;
        c.V0 = c.V0 + c.T0;
        c.A0 = c.A0 + c.V0;
        mem.WriteU32(c.A0, c.A1);
        c.V0 = c.S1;
        goto L800247C8;
        L80024818: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x225Cu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.A0 = c.V0 << 1;
        c.A0 = c.A0 + c.V0;
        c.A0 = c.A0 << 5;
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 5;
        c.V1 = 0x800A0000u;
        c.V1 = c.V1 + 0x4644u;
        c.V0 = c.V0 + c.V1;
        c.At = 0x800A0000u;
        c.At = c.At + 0x463Cu;
        c.At = c.At + c.A0;
        mem.WriteU32(c.At, c.V0);
        goto L8002488C;
        L80024864: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 5;
        c.At = 0x800A0000u;
        c.At = c.At + 0x463Cu;
        c.At = c.At + c.V0;
        mem.WriteU32(c.At, c.S0);
        L8002488C: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 5;
        c.At = 0x800A0000u;
        c.At = c.At + 0x4640u;
        c.At = c.At + c.V0;
        mem.WriteU32(c.At, c.S2);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 5;
        c.At = 0x800A0000u;
        c.At = c.At + 0x4638u;
        c.At = c.At + c.V0;
        mem.WriteU32(c.At, c.S3);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x225Cu));
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x2254u));
        c.V0 = c.V0 + 0x1u;
        c.V0 = c.V0 & 0x003Fu;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x225Cu), c.V0);
        c.RA = 0x80024904u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie(c, m);
        c.RA = 0x8002490Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024948(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x225Cu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.V0 = c.V0 - c.V1;
        c.V0 = c.V0 & 0x003Fu;
        L80024928: ;
        c.RA = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024948(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.V0 = mem.ReadU32(c.V0);
        c.S0 = 0x01000000u;
        c.V0 = c.V0 & c.S0;
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x0001u;
            goto L80024C48;
        }
        c.V0 = 0u | 0x0001u;
        c.RA = 0x80024978u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie(c, m);
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x225Cu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2250u), c.V0);
        if (c.A0 == c.V1) {
            goto L80024B9C;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = c.V0 & c.S0;
        if (c.V0 != 0u) {
            goto L80024B9C;
        }
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x226Cu;
        L800249C0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2258u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.V0 = c.V0 + 0x1u;
        c.V0 = c.V0 & 0x003Fu;
        if (c.V0 != c.V1) {
            goto L80024A00;
        }
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x2354u;
        c.V0 = mem.ReadU32(c.V0);
        if (c.V0 != 0u) {
            c.A0 = 0u | 0x0002u;
            goto L80024A00;
        }
        c.A0 = 0u | 0x0002u;
        c.RA = 0x80024A00u;
        c.A1 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DMACallback_movie(c, m);
        L80024A00: ;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x228Cu));
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = 0x04000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            c.V1 = c.A0;
            goto L80024A38;
        }
        c.V1 = c.A0;
        c.A0 = 0x04000000u;
        L80024A24: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.V1);
        c.V0 = c.V0 & c.A0;
        if (c.V0 == 0u) {
            goto L80024A24;
        }
        L80024A38: ;
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x2258u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 5;
        c.V1 = c.A1 << 1;
        c.V1 = c.V1 + c.A1;
        c.At = 0x800A0000u;
        c.At = c.At + 0x463Cu;
        c.At = c.At + c.V0;
        c.A0 = mem.ReadU32(c.At);
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x2258u));
        c.V1 = c.V1 << 5;
        c.V0 = c.A1 << 1;
        c.V0 = c.V0 + c.A1;
        c.V0 = c.V0 << 5;
        c.At = 0x800A0000u;
        c.At = c.At + 0x4640u;
        c.At = c.At + c.V0;
        c.A1 = mem.ReadU32(c.At);
        c.At = 0x800A0000u;
        c.At = c.At + 0x4638u;
        c.At = c.At + c.V1;
        c.V0 = mem.ReadU32(c.At);
        c.RA = 0x80024AB4u;
        Dispatcher.Call(c, m, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 5;
        c.At = 0x800A0000u;
        c.At = c.At + 0x4638u;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        mem.WriteU32(c.S0, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 5;
        c.At = 0x800A0000u;
        c.At = c.At + 0x463Cu;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        mem.WriteU32((c.S0 + 0x4u), c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 5;
        c.At = 0x800A0000u;
        c.At = c.At + 0x4640u;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        mem.WriteU32((c.S0 + 0x8u), c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2258u));
        c.V0 = c.V0 + 0x1u;
        c.V0 = c.V0 & 0x003Fu;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2258u), c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2258u));
        if (c.V1 == c.V0) {
            goto L80024B9C;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            goto L800249C0;
        }
        L80024B9C: ;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x2250u));
        c.RA = 0x80024BACu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie(c, m);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2258u));
        if (c.V1 != c.V0) {
            goto L80024C2C;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            goto L80024C2C;
        }
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x2358u;
        c.V0 = mem.ReadU32(c.V1);
        if (c.V0 == 0u) {
            goto L80024C2C;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2354u));
        if (c.V0 == 0u) {
            goto L80024C2C;
        }
        mem.WriteU32(c.V1, 0u);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2354u));
        c.RA = 0x80024C2Cu;
        Dispatcher.Call(c, m, c.V0);
        L80024C2C: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x225Cu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.V0 = c.V0 - c.V1;
        c.V0 = c.V0 & 0x003Fu;
        L80024C48: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024C5C_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.RA = 0x80024C74u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie(c, m);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2258u), 0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x224Cu), c.V0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x225Cu), c.V1);
        c.V1 = c.S0 & 0x0007u;
        if (c.V1 == 0u) {
            c.V0 = 0u | 0x0001u;
            goto L80024CB0;
        }
        c.V0 = 0u | 0x0001u;
        if (c.V1 == c.V0) {
            c.V0 = 0u | 0x0401u;
            goto L80024D14;
        }
        c.V0 = 0u | 0x0401u;
        goto L80024D60;
        L80024CB0: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2280u));
        c.V0 = 0u | 0x0401u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2270u));
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 - 0x2360u;
        c.V0 = mem.ReadU32(c.V1);
        c.A1 = 0u;
        c.V0 = c.V0 | 0x0800u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.A2 = 0u | 0x0100u;
        mem.WriteU32(c.V0, 0u);
        c.RA = 0x80024CF8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025160(c, m);
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 + 0x4638u;
        c.A1 = 0u;
        c.RA = 0x80024D0Cu;
        c.A2 = 0u | 0x1800u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025160(c, m);
        goto L80024D60;
        L80024D14: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2280u));
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2270u));
        c.V0 = mem.ReadU32(c.V1);
        c.V0 = c.V0 | 0x0800u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.V0 = 0x02000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.V0 = 0x01000000u;
        mem.WriteU32(c.V1, c.V0);
        L80024D60: ;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x224Cu));
        c.RA = 0x80024D70u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie(c, m);
        c.V0 = c.S0 & 0x0007u;
        if (c.V0 != 0u) {
            c.V0 = 0u;
            goto L80024D84;
        }
        c.V0 = 0u;
        c.RA = 0x80024D84u;
        c.A0 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025080(c, m);
        L80024D84: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024D98(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        if (c.A0 != 0u) {
            mem.WriteU32((c.SP + 0x10u), c.S0);
            goto L80024E4C;
        }
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.RA = 0x80024DB0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024EE0(c, m);
        goto L80024DD0;
        L80024DB8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80024DC0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024948(c, m);
        c.RA = 0x80024DC8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024F14(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L80024ECC;
        }
        c.V0 = 0xFFFFFFFFu;
        L80024DD0: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x225Cu));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2258u));
        if (c.V1 == c.V0) {
            goto L80024E04;
        }
        goto L80024DB8;
        L80024DF4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80024DFCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024F14(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L80024ECC;
        }
        c.V0 = 0xFFFFFFFFu;
        L80024E04: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            goto L80024DF4;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x04000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            c.V0 = 0u;
            goto L80024DF4;
        }
        c.V0 = 0u;
        goto L80024ECC;
        L80024E4C: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x225Cu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.V0 = c.V0 - c.V1;
        c.S0 = c.V0 & 0x003Fu;
        if (c.S0 == 0u) {
            goto L80024E78;
        }
        c.RA = 0x80024E78u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024948(c, m);
        L80024E78: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            goto L80024EB8;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x04000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            goto L80024EC8;
        }
        L80024EB8: ;
        if (c.S0 != 0u) {
            c.V0 = c.S0;
            goto L80024ECC;
        }
        c.V0 = c.S0;
        c.V0 = 0u | 0x0001u;
        goto L80024ECC;
        L80024EC8: ;
        c.V0 = c.S0;
        L80024ECC: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024EE0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x80024EF0u;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V0 = c.V0 + 0xF0u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2248u), c.V0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2244u), 0u);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80024F14(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.RA = 0x80024F24u;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2248u));
        c.V1 = (int)c.V1 < (int)c.V0 ? 1u : 0u;
        if (c.V1 != 0u) {
            goto L80024F64;
        }
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2244u));
        c.V0 = c.V1 + 0x1u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2244u), c.V0);
        c.V0 = 0x000F0000u;
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L8002506C;
        }
        L80024F64: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x2D4u;
        c.V0 = mem.ReadU32(c.V1);
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x225Cu));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2288u));
        c.T0 = 0x80040000u;
        c.T0 = mem.ReadU32((c.T0 - 0x2258u));
        c.V0 = mem.ReadU32(c.V0);
        c.A1 = c.A1 - c.T0;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2280u));
        c.A2 = mem.ReadU32(c.V1);
        c.A3 = mem.ReadU32(c.V0);
        c.RA = 0x80024FB4u;
        c.A1 = c.A1 & 0x003Fu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x226Cu;
        c.A1 = mem.ReadU32(c.V0);
        c.A2 = 0x80040000u;
        c.A2 = mem.ReadU32((c.A2 - 0x2268u));
        c.A3 = 0x80040000u;
        c.A3 = mem.ReadU32((c.A3 - 0x2264u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x308u;
        c.RA = 0x80024FE0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.RA = 0x80024FE8u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie(c, m);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2258u), 0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2258u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x224Cu), c.V0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x225Cu), c.V1);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2280u));
        c.V0 = 0u | 0x0401u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2270u));
        c.V0 = mem.ReadU32(c.V1);
        c.V0 = c.V0 | 0x0800u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.V0 = 0x02000000u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.V0 = 0x01000000u;
        mem.WriteU32(c.V1, c.V0);
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x224Cu));
        c.RA = 0x80025064u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L80025070;
        L8002506C: ;
        c.V0 = 0u;
        L80025070: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80025080(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x10000000u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V1 = c.V1 | 0x0007u;
        mem.WriteU32(c.V0, c.V1);
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x2290u));
        c.V1 = 0x00FF0000u;
        c.V0 = mem.ReadU32(c.A1);
        c.V1 = c.V1 | 0xFFFFu;
        c.V0 = c.V0 & c.V1;
        c.V1 = 0u | 0x0002u;
        if (c.V0 == c.V1) {
            c.V1 = 0xE1000000u;
            goto L8002512C;
        }
        c.V1 = 0xE1000000u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x228Cu));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = c.V1 | 0x1000u;
        c.V0 = c.V0 & 0x3FFFu;
        c.V0 = c.V0 | c.V1;
        mem.WriteU32(c.A1, c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2290u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = mem.ReadU32(c.V1);
        c.V0 = c.V0 & 0x1000u;
        if (c.V0 != 0u) {
            c.V0 = c.A0 & 0x0008u;
            goto L8002510C;
        }
        c.V0 = c.A0 & 0x0008u;
        c.V0 = 0u;
        goto L80025158;
        L8002510C: ;
        if (c.V0 != 0u) {
            c.V0 = 0x20000000u;
            goto L8002511C;
        }
        c.V0 = 0x20000000u;
        c.V0 = 0u | 0x0001u;
        goto L80025158;
        L8002511C: ;
        c.V0 = c.V0 | 0x0504u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0u | 0x0002u;
        goto L80025158;
        L8002512C: ;
        c.V0 = c.A0 & 0x0008u;
        if (c.V0 == 0u) {
            c.A0 = 0x09000000u;
            goto L80025154;
        }
        c.A0 = 0x09000000u;
        c.A0 = c.A0 | 0x0001u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x228Cu));
        c.V0 = 0u | 0x0004u;
        mem.WriteU32(c.V1, c.A0);
        goto L80025158;
        L80025154: ;
        c.V0 = 0u | 0x0003u;
        L80025158: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80025160(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x8u;
        if (c.A2 == 0u) {
            c.V0 = c.A2 - 0x1u;
            goto L80025180;
        }
        c.V0 = c.A2 - 0x1u;
        c.V1 = 0xFFFFFFFFu;
        L80025170: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU8(c.A0, (byte)c.A1);
        c.V0 = c.V0 - 0x1u;
        if (c.V0 != c.V1) {
            c.A0 = c.A0 + 0x1u;
            goto L80025170;
        }
        c.A0 = c.A0 + 0x1u;
        L80025180: ;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002518C(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t80025190 = c.T2;
        c.T1 = 0x00000049u;
        Dispatcher.Call(c, m, _t80025190);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002519C(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t800251A0 = c.T2;
        c.T1 = 0x0000002Au;
        Dispatcher.Call(c, m, _t800251A0);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetDumpFnt_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        if ((int)c.A0 < 0) {
            goto L800251E4;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x20C0u));
        c.V0 = (int)c.V0 < (int)c.A0 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L800251E4;
        }
        c.V0 = 0x80020000u;
        c.V0 = c.V0 + 0x588Cu;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x20BCu), c.A0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x2364u), c.V0);
        L800251E4: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void FntLoad_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x30u;
        mem.WriteU32((c.SP + 0x28u), c.S2);
        c.S2 = c.A0;
        mem.WriteU32((c.SP + 0x24u), c.S1);
        c.S1 = c.A1;
        mem.WriteU32((c.SP + 0x20u), c.S0);
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x20B8u;
        c.A0 = c.S0;
        c.A1 = c.S2;
        mem.WriteU32((c.SP + 0x2Cu), c.RA);
        c.RA = 0x80025220u;
        c.A2 = c.S1 + 0x80u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.LoadClut_movie(c, m);
        c.A0 = c.S0 + 0x200u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.At = 0x800A0000u;
        mem.WriteU16((c.At + 0x21A4u), (ushort)c.V0);
        c.V0 = 0u | 0x0080u;
        mem.WriteU32((c.SP + 0x14u), c.V0);
        c.V0 = 0u | 0x0020u;
        c.A3 = c.S2;
        mem.WriteU32((c.SP + 0x10u), c.S1);
        c.RA = 0x80025250u;
        mem.WriteU32((c.SP + 0x18u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.LoadTPage_movie(c, m);
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0x2240u;
        c.A1 = 0u;
        c.At = 0x800A0000u;
        mem.WriteU16((c.At + 0x21A0u), (ushort)c.V0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x20C0u), 0u);
        c.RA = 0x80025274u;
        c.A2 = 0u | 0x0180u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025C74(c, m);
        c.RA = mem.ReadU32((c.SP + 0x2Cu));
        c.S2 = mem.ReadU32((c.SP + 0x28u));
        c.S1 = mem.ReadU32((c.SP + 0x24u));
        c.S0 = mem.ReadU32((c.SP + 0x20u));
        c.SP = c.SP + 0x30u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80025290(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x20C0u));
        c.SP = c.SP - 0x50u;
        mem.WriteU32((c.SP + 0x30u), c.S2);
        c.S2 = mem.ReadU32((c.SP + 0x64u));
        mem.WriteU32((c.SP + 0x40u), c.S6);
        c.S6 = mem.ReadU32((c.SP + 0x60u));
        mem.WriteU32((c.SP + 0x38u), c.S4);
        c.S4 = c.A0;
        mem.WriteU32((c.SP + 0x3Cu), c.S5);
        c.S5 = c.A1;
        mem.WriteU32((c.SP + 0x34u), c.S3);
        c.S3 = c.A2;
        mem.WriteU32((c.SP + 0x44u), c.S7);
        c.S7 = c.A3;
        mem.WriteU32((c.SP + 0x48u), c.RA);
        mem.WriteU32((c.SP + 0x2Cu), c.S1);
        c.V0 = (int)c.V1 < 8 ? 1u : 0u;
        if (c.V0 != 0u) {
            mem.WriteU32((c.SP + 0x28u), c.S0);
            goto L800252E8;
        }
        mem.WriteU32((c.SP + 0x28u), c.S0);
        c.V0 = 0xFFFFFFFFu;
        goto L80025534;
        L800252E8: ;
        if (c.V1 != 0u) {
            c.V0 = c.V1 << 1;
            goto L800252F8;
        }
        c.V0 = c.V1 << 1;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x16B8u), 0u);
        L800252F8: ;
        c.V0 = c.V0 + c.V1;
        c.A0 = c.V0 << 4;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x16B8u));
        c.V0 = c.S3 < 0x00000001u ? 1u : 0u;
        c.At = 0x80040000u;
        c.At = c.At - 0x2214u;
        c.At = c.At + c.A0;
        mem.WriteU32(c.At, c.V0);
        c.V0 = c.S2 + c.V1;
        c.V0 = (int)c.V0 < 1025 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.A1 = 0u;
            goto L80025334;
        }
        c.A1 = 0u;
        c.V0 = 0u | 0x0400u;
        c.S2 = c.V0 - c.V1;
        L80025334: ;
        c.S1 = 0x80040000u;
        c.S1 = c.S1 - 0x2230u;
        c.A0 = c.A0 + c.S1;
        c.V0 = 0u | 0x0100u;
        mem.WriteU16((c.SP + 0x1Cu), (ushort)c.V0);
        mem.WriteU16((c.SP + 0x1Eu), (ushort)c.V0);
        c.V0 = c.SP + 0x18u;
        c.A3 = 0x800A0000u;
        c.A3 = mem.ReadU16((c.A3 + 0x21A0u));
        c.A2 = 0u;
        mem.WriteU16((c.SP + 0x18u), (ushort)0u);
        mem.WriteU16((c.SP + 0x1Au), (ushort)0u);
        c.RA = 0x8002536Cu;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDrawMode_movie(c, m);
        if (c.S6 == 0u) {
            c.S0 = c.S1 - 0x10u;
            goto L80025414;
        }
        c.S0 = c.S1 - 0x10u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x20C0u));
        c.A0 = c.V0 << 1;
        c.A0 = c.A0 + c.V0;
        c.A0 = c.A0 << 4;
        c.RA = 0x80025394u;
        c.A0 = c.A0 + c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetTile_movie(c, m);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x20C0u));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 4;
        c.V0 = c.V0 + c.S0;
        mem.WriteU8((c.V0 + 0x4u), (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x20C0u));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 4;
        c.V0 = c.V0 + c.S0;
        mem.WriteU8((c.V0 + 0x5u), (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x20C0u));
        c.A1 = c.S6 ^ 0x0002u;
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 4;
        c.V0 = c.V0 + c.S0;
        mem.WriteU8((c.V0 + 0x6u), (byte)0u);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x20C0u));
        c.A1 = c.A1 < 0x00000001u ? 1u : 0u;
        c.A0 = c.V0 << 1;
        c.A0 = c.A0 + c.V0;
        c.A0 = c.A0 << 4;
        c.RA = 0x80025414u;
        c.A0 = c.A0 + c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetSemiTrans_movie(c, m);
        L80025414: ;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x20C0u));
        c.V0 = c.S1 - 0x10u;
        c.V1 = c.A0 << 1;
        c.V1 = c.V1 + c.A0;
        c.V1 = c.V1 << 4;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x16B8u));
        c.V0 = c.V1 + c.V0;
        mem.WriteU16((c.V0 + 0x8u), (ushort)c.S4);
        mem.WriteU16((c.V0 + 0xAu), (ushort)c.S5);
        mem.WriteU16((c.V0 + 0xCu), (ushort)c.S3);
        mem.WriteU16((c.V0 + 0xEu), (ushort)c.S7);
        c.V0 = 0x800A0000u;
        c.V0 = c.V0 - 0x2260u;
        c.At = 0x80040000u;
        c.At = c.At - 0x2224u;
        c.At = c.At + c.V1;
        mem.WriteU32(c.At, c.S2);
        c.At = 0x80040000u;
        c.At = c.At - 0x2218u;
        c.At = c.At + c.V1;
        mem.WriteU32(c.At, 0u);
        c.V0 = c.A0 + c.V0;
        c.A0 = c.A0 << 4;
        c.At = 0x80040000u;
        c.At = c.At - 0x221Cu;
        c.At = c.At + c.V1;
        mem.WriteU32(c.At, c.V0);
        c.V0 = 0x800A0000u;
        c.V0 = c.V0 - 0x1E60u;
        c.At = 0x80040000u;
        c.At = c.At - 0x221Cu;
        c.At = c.At + c.V1;
        c.A1 = mem.ReadU32(c.At);
        c.A0 = c.A0 + c.V0;
        c.At = 0x80040000u;
        c.At = c.At - 0x2220u;
        c.At = c.At + c.V1;
        mem.WriteU32(c.At, c.A0);
        mem.WriteU8(c.A1, (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x20C0u));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 4;
        c.At = 0x80040000u;
        c.At = c.At - 0x2220u;
        c.At = c.At + c.V0;
        c.S0 = mem.ReadU32(c.At);
        if ((int)c.S2 <= 0) {
            c.S1 = 0u;
            goto L8002550C;
        }
        c.S1 = 0u;
        L800254E8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x800254F0u;
        c.A0 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetSprt8_movie(c, m);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU16((c.V0 + 0x21A4u));
        c.S1 = c.S1 + 0x1u;
        mem.WriteU16((c.S0 + 0xEu), (ushort)c.V0);
        c.V0 = (int)c.S1 < (int)c.S2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S0 = c.S0 + 0x10u;
            goto L800254E8;
        }
        c.S0 = c.S0 + 0x10u;
        L8002550C: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x16B8u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x20C0u));
        c.V1 = c.S2 + c.V1;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x16B8u), c.V1);
        c.V1 = c.V0 + 0x1u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x20C0u), c.V1);
        L80025534: ;
        c.RA = mem.ReadU32((c.SP + 0x48u));
        c.S7 = mem.ReadU32((c.SP + 0x44u));
        c.S6 = mem.ReadU32((c.SP + 0x40u));
        c.S5 = mem.ReadU32((c.SP + 0x3Cu));
        c.S4 = mem.ReadU32((c.SP + 0x38u));
        c.S3 = mem.ReadU32((c.SP + 0x34u));
        c.S2 = mem.ReadU32((c.SP + 0x30u));
        c.S1 = mem.ReadU32((c.SP + 0x2Cu));
        c.S0 = mem.ReadU32((c.SP + 0x28u));
        c.SP = c.SP + 0x50u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80025564_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x68u;
        c.A2 = 0u | 0x0080u;
        mem.WriteU32((c.SP + 0x28u), c.A2);
        mem.WriteU32((c.SP + 0x30u), c.A2);
        mem.WriteU32((c.SP + 0x64u), c.RA);
        mem.WriteU32((c.SP + 0x60u), c.FP);
        mem.WriteU32((c.SP + 0x5Cu), c.S7);
        mem.WriteU32((c.SP + 0x58u), c.S6);
        mem.WriteU32((c.SP + 0x54u), c.S5);
        mem.WriteU32((c.SP + 0x50u), c.S4);
        mem.WriteU32((c.SP + 0x4Cu), c.S3);
        mem.WriteU32((c.SP + 0x48u), c.S2);
        mem.WriteU32((c.SP + 0x44u), c.S1);
        mem.WriteU32((c.SP + 0x40u), c.S0);
        mem.WriteU32((c.SP + 0x18u), 0u);
        if ((int)c.A0 < 0) {
            mem.WriteU32((c.SP + 0x38u), c.A2);
            goto L800255C0;
        }
        mem.WriteU32((c.SP + 0x38u), c.A2);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x20C0u));
        c.V0 = (int)c.A0 < (int)c.V0 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V0 = c.A0 << 1;
            goto L800255FC;
        }
        c.V0 = c.A0 << 1;
        L800255C0: ;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x20BCu));
        c.V0 = c.A0 << 1;
        c.V0 = c.V0 + c.A0;
        c.V0 = c.V0 << 4;
        c.At = 0x80040000u;
        c.At = c.At - 0x221Cu;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        if (c.V0 != 0u) {
            c.V0 = c.A0 << 1;
            goto L800255FC;
        }
        c.V0 = c.A0 << 1;
        c.V0 = 0u;
        goto L80025858;
        L800255FC: ;
        c.V0 = c.V0 + c.A0;
        c.V0 = c.V0 << 4;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x2240u;
        c.S3 = c.V0 + c.V1;
        c.A2 = c.S3 + 0x10u;
        mem.WriteU32((c.SP + 0x10u), c.A2);
        c.A0 = mem.ReadU32((c.SP + 0x10u));
        c.S0 = mem.ReadU32((c.S3 + 0x24u));
        c.FP = mem.ReadU32((c.S3 + 0x1Cu));
        c.S1 = (uint)(short)mem.ReadU16((c.S3 + 0x8u));
        c.S5 = (uint)(short)mem.ReadU16((c.S3 + 0xAu));
        c.V0 = (uint)(short)mem.ReadU16((c.S3 + 0xCu));
        c.V1 = (uint)(short)mem.ReadU16((c.S3 + 0xEu));
        c.V1 = c.S5 + c.V1;
        mem.WriteU32((c.SP + 0x20u), c.V1);
        c.S2 = mem.ReadU32((c.S3 + 0x20u));
        c.S6 = mem.ReadU32((c.S3 + 0x2Cu));
        c.RA = 0x80025650u;
        c.S7 = c.S1 + c.V0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.TermPrim_movie(c, m);
        c.V0 = mem.ReadU8(c.S0);
        if (c.V0 == 0u) {
            goto L800257F8;
        }
        L80025660: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.FP == 0u) {
            c.V0 = 0u | 0x0020u;
            goto L800257F8;
        }
        c.V0 = 0u | 0x0020u;
        c.V1 = mem.ReadU8(c.S0);
        if (c.V1 == c.V0) {
            c.S4 = 0u;
            goto L80025794;
        }
        c.S4 = 0u;
        c.V0 = (int)c.V1 < 33 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0009u;
            goto L8002569C;
        }
        c.V0 = 0u | 0x0009u;
        if (c.V1 == c.V0) {
            c.V0 = 0u | 0x000Au;
            goto L800256FC;
        }
        c.V0 = 0u | 0x000Au;
        if (c.V1 == c.V0) {
            goto L800257AC;
        }
        goto L80025704;
        L8002569C: ;
        c.V0 = 0u | 0x007Eu;
        if (c.V1 != c.V0) {
            c.V0 = 0u | 0x0063u;
            goto L80025704;
        }
        c.V0 = 0u | 0x0063u;
        c.S0 = c.S0 + 0x1u;
        c.V1 = mem.ReadU8(c.S0);
        if (c.V1 != c.V0) {
            goto L800257B0;
        }
        c.S0 = c.S0 + 0x1u;
        c.V0 = mem.ReadU8(c.S0);
        c.S0 = c.S0 + 0x1u;
        c.V1 = mem.ReadU8(c.S0);
        c.S0 = c.S0 + 0x1u;
        c.V0 = c.V0 - 0x30u;
        c.V0 = c.V0 << 4;
        c.V1 = c.V1 - 0x30u;
        mem.WriteU32((c.SP + 0x28u), c.V0);
        c.V0 = mem.ReadU8(c.S0);
        c.V1 = c.V1 << 4;
        mem.WriteU32((c.SP + 0x30u), c.V1);
        c.V0 = c.V0 - 0x30u;
        c.V0 = c.V0 << 4;
        mem.WriteU32((c.SP + 0x38u), c.V0);
        goto L800257B0;
        L800256FC: ;
        c.S1 = c.S1 + 0x20u;
        goto L80025798;
        L80025704: ;
        c.V0 = mem.ReadU8(c.S0);
        c.V0 = c.V0 - 0x61u;
        c.V0 = c.V0 < 0x0000001Au ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80025728;
        }
        c.V0 = mem.ReadU8(c.S0);
        c.V1 = c.V0 - 0x40u;
        goto L80025734;
        L80025728: ;
        c.V0 = mem.ReadU8(c.S0);
        c.V1 = c.V0 - 0x20u;
        L80025734: ;
        if ((int)c.V1 >= 0) {
            c.V0 = c.V1;
            goto L80025740;
        }
        c.V0 = c.V1;
        c.V0 = c.V1 + 0xFu;
        L80025740: ;
        c.A1 = (uint)((int)c.V0 >> 4);
        c.V0 = c.A1 << 4;
        c.V0 = c.V1 - c.V0;
        c.A0 = c.V0 << 3;
        c.V0 = c.A1 << 3;
        mem.WriteU8((c.S2 + 0xCu), (byte)c.A0);
        mem.WriteU8((c.S2 + 0xDu), (byte)c.V0);
        mem.WriteU16((c.S2 + 0x8u), (ushort)c.S1);
        mem.WriteU16((c.S2 + 0xAu), (ushort)c.S5);
        c.A2 = mem.ReadU8((c.SP + 0x28u));
        c.A1 = c.S2;
        mem.WriteU8((c.S2 + 0x4u), (byte)c.A2);
        c.A2 = mem.ReadU8((c.SP + 0x30u));
        mem.WriteU8((c.S2 + 0x5u), (byte)c.A2);
        c.A2 = mem.ReadU8((c.SP + 0x38u));
        mem.WriteU8((c.S2 + 0x6u), (byte)c.A2);
        c.A0 = mem.ReadU32((c.SP + 0x10u));
        c.RA = 0x80025794u;
        c.S2 = c.S2 + 0x10u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.AddPrim_movie(c, m);
        L80025794: ;
        c.S1 = c.S1 + 0x8u;
        L80025798: ;
        c.V0 = (int)c.S1 < (int)c.S7 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L800257B0;
        }
        if (c.S6 != 0u) {
            goto L800257B0;
        }
        L800257AC: ;
        c.S4 = 0u | 0x0001u;
        L800257B0: ;
        if (c.S4 == 0u) {
            goto L800257E4;
        }
        c.A2 = mem.ReadU32((c.SP + 0x18u));
        c.V0 = (int)c.A2 < (int)c.S1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.S5 = c.S5 + 0x8u;
            goto L800257D0;
        }
        c.S5 = c.S5 + 0x8u;
        mem.WriteU32((c.SP + 0x18u), c.S1);
        L800257D0: ;
        c.A2 = mem.ReadU32((c.SP + 0x20u));
        c.S1 = (uint)(short)mem.ReadU16((c.S3 + 0x8u));
        c.V0 = (int)c.S5 < (int)c.A2 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L800257F8;
        }
        L800257E4: ;
        c.S0 = c.S0 + 0x1u;
        c.V0 = mem.ReadU8(c.S0);
        if (c.V0 != 0u) {
            c.FP = c.FP - 0x1u;
            goto L80025660;
        }
        c.FP = c.FP - 0x1u;
        L800257F8: ;
        c.V0 = mem.ReadU8((c.S3 + 0x7u));
        if (c.V0 == 0u) {
            goto L8002583C;
        }
        c.A0 = mem.ReadU32((c.SP + 0x10u));
        c.RA = 0x80025814u;
        c.A1 = c.S3;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.AddPrim_movie(c, m);
        if (c.S6 == 0u) {
            goto L8002583C;
        }
        c.V0 = mem.ReadU16((c.S3 + 0x8u));
        c.A2 = mem.ReadU32((c.SP + 0x18u));
        c.V1 = mem.ReadU16((c.S3 + 0xAu));
        c.V0 = c.A2 - c.V0;
        c.V1 = c.V1 - 0x8u;
        c.V1 = c.S5 - c.V1;
        mem.WriteU16((c.S3 + 0xCu), (ushort)c.V0);
        mem.WriteU16((c.S3 + 0xEu), (ushort)c.V1);
        L8002583C: ;
        c.A0 = mem.ReadU32((c.SP + 0x10u));
        c.RA = 0x80025848u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DrawOTag_movie(c, m);
        c.V1 = mem.ReadU32((c.S3 + 0x24u));
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        mem.WriteU32((c.S3 + 0x28u), 0u);
        mem.WriteU8(c.V1, (byte)0u);
        L80025858: ;
        c.RA = mem.ReadU32((c.SP + 0x64u));
        c.FP = mem.ReadU32((c.SP + 0x60u));
        c.S7 = mem.ReadU32((c.SP + 0x5Cu));
        c.S6 = mem.ReadU32((c.SP + 0x58u));
        c.S5 = mem.ReadU32((c.SP + 0x54u));
        c.S4 = mem.ReadU32((c.SP + 0x50u));
        c.S3 = mem.ReadU32((c.SP + 0x4Cu));
        c.S2 = mem.ReadU32((c.SP + 0x48u));
        c.S1 = mem.ReadU32((c.SP + 0x44u));
        c.S0 = mem.ReadU32((c.SP + 0x40u));
        c.SP = c.SP + 0x68u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002588C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        mem.WriteU32(c.SP, c.A0);
        mem.WriteU32((c.SP + 0x4u), c.A1);
        mem.WriteU32((c.SP + 0x8u), c.A2);
        mem.WriteU32((c.SP + 0xCu), c.A3);
        c.SP = c.SP - 0x238u;
        c.V0 = c.SP + 0x23Cu;
        mem.WriteU32((c.SP + 0x230u), c.RA);
        mem.WriteU32((c.SP + 0x22Cu), c.S5);
        mem.WriteU32((c.SP + 0x228u), c.S4);
        mem.WriteU32((c.SP + 0x224u), c.S3);
        mem.WriteU32((c.SP + 0x220u), c.S2);
        mem.WriteU32((c.SP + 0x21Cu), c.S1);
        mem.WriteU32((c.SP + 0x218u), c.S0);
        mem.WriteU32((c.SP + 0x238u), c.A0);
        if ((int)c.A0 < 0) {
            mem.WriteU32((c.SP + 0x210u), c.V0);
            goto L800258E4;
        }
        mem.WriteU32((c.SP + 0x210u), c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x20C0u));
        c.V0 = (int)c.A0 < (int)c.V0 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V0 = c.SP + 0x240u;
            goto L80025920;
        }
        c.V0 = c.SP + 0x240u;
        L800258E4: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x20BCu));
        c.V1 = c.V0 << 1;
        c.V1 = c.V1 + c.V0;
        c.V1 = c.V1 << 4;
        c.At = 0x80040000u;
        c.At = c.At - 0x221Cu;
        c.At = c.At + c.V1;
        c.V1 = mem.ReadU32(c.At);
        c.S3 = c.A0;
        if (c.V1 != 0u) {
            mem.WriteU32((c.SP + 0x238u), c.V0);
            goto L80025928;
        }
        mem.WriteU32((c.SP + 0x238u), c.V0);
        L80025918: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L80025C4C;
        L80025920: ;
        mem.WriteU32((c.SP + 0x210u), c.V0);
        c.S3 = mem.ReadU32((c.SP + 0x23Cu));
        L80025928: ;
        c.V1 = mem.ReadU32((c.SP + 0x238u));
        c.V0 = c.V1 << 1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 4;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x2240u;
        c.S1 = c.V0 + c.V1;
        c.V1 = mem.ReadU32((c.S1 + 0x28u));
        c.V0 = mem.ReadU32((c.S1 + 0x1Cu));
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80025918;
        }
        c.A1 = mem.ReadU8(c.S3);
        if (c.A1 == 0u) {
            goto L80025C34;
        }
        c.S5 = 0u | 0x0025u;
        c.S4 = 0xCCCC0000u;
        c.S4 = c.S4 | 0xCCCDu;
        L8002597C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.A1 != c.S5) {
            goto L80025998;
        }
        c.S3 = c.S3 + 0x1u;
        c.A1 = mem.ReadU8(c.S3);
        if (c.A1 != c.S5) {
            c.S2 = 0u;
            goto L800259D0;
        }
        c.S2 = 0u;
        L80025998: ;
        c.A0 = mem.ReadU32((c.S1 + 0x28u));
        c.V1 = mem.ReadU32((c.S1 + 0x24u));
        c.V0 = c.A0 + 0x1u;
        c.V1 = c.V1 + c.A0;
        mem.WriteU32((c.S1 + 0x28u), c.V0);
        mem.WriteU8(c.V1, (byte)c.A1);
        c.V1 = mem.ReadU32((c.S1 + 0x28u));
        c.V0 = mem.ReadU32((c.S1 + 0x1Cu));
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.S3 = c.S3 + 0x1u;
            goto L80025C24;
        }
        c.S3 = c.S3 + 0x1u;
        c.V0 = 0xFFFFFFFFu;
        goto L80025C4C;
        L800259D0: ;
        c.V0 = c.A1 ^ 0x0030u;
        c.V0 = c.V0 < 0x00000001u ? 1u : 0u;
        c.A3 = c.V0;
        goto L800259FC;
        L800259E0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = c.S2 << 2;
        c.V0 = c.V0 + c.S2;
        c.V0 = c.V0 << 1;
        c.V0 = c.V0 - 0x30u;
        c.S2 = c.V0 + c.A1;
        c.S3 = c.S3 + 0x1u;
        c.A1 = mem.ReadU8(c.S3);
        L800259FC: ;
        c.V0 = c.A1 - 0x30u;
        c.V0 = c.V0 < 0x0000000Au ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L800259E0;
        }
        if ((int)c.S2 > 0) {
            c.S0 = c.SP + 0x210u;
            goto L80025A1C;
        }
        c.S0 = c.SP + 0x210u;
        c.S2 = 0u | 0x0001u;
        L80025A1C: ;
        c.V1 = c.A1 - 0x58u;
        c.V0 = c.V1 < 0x00000021u ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.V1 << 2;
            goto L80025B80;
        }
        c.V0 = c.V1 << 2;
        c.At = 0x80020000u;
        c.At = c.At + 0x338u;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        switch (c.V0)
        {
            case 0x80025AC8u: goto L80025AC8;
            case 0x80025B80u: goto L80025B80;
            case 0x80025B40u: goto L80025B40;
            case 0x80025A48u: goto L80025A48;
            case 0x80025B60u: goto L80025B60;
            default: Dispatcher.Call(c, m, c.V0); return;
        }
        L80025A48: ;
        c.V1 = mem.ReadU32((c.SP + 0x210u));
        c.V0 = c.V1 + 0x4u;
        mem.WriteU32((c.SP + 0x210u), c.V0);
        c.A0 = mem.ReadU32(c.V1);
        if ((int)c.A0 >= 0) {
            c.A1 = 0u;
            goto L80025A70;
        }
        c.A1 = 0u;
        c.A0 = 0u - c.A0;
        c.A1 = 0u | 0x002Du;
        L80025A70: ;
        c.A2 = 0u;
        L80025A74: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        { var _r = (ulong)c.A0 * c.S4; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.S0 = c.S0 - 0x1u;
        c.A2 = c.A2 + 0x1u;
        c.V1 = c.HI;
        c.V1 = c.V1 >> 3;
        c.V0 = c.V1 << 2;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 1;
        c.V0 = c.A0 - c.V0;
        c.V0 = c.V0 + 0x30u;
        mem.WriteU8(c.S0, (byte)c.V0);
        if (c.A2 == 0u) {
            c.A0 = c.V1;
            goto L80025A74;
        }
        c.A0 = c.V1;
        if (c.A0 != 0u) {
            goto L80025A74;
        }
        if (c.A1 == 0u) {
            c.V0 = (int)c.A2 < (int)c.S2 ? 1u : 0u;
            goto L80025B84;
        }
        c.V0 = (int)c.A2 < (int)c.S2 ? 1u : 0u;
        c.S0 = c.S0 - 0x1u;
        mem.WriteU8(c.S0, (byte)c.A1);
        c.A2 = c.A2 + 0x1u;
        goto L80025B80;
        L80025AC8: ;
        c.V1 = mem.ReadU32((c.SP + 0x210u));
        c.A2 = 0u;
        c.V0 = c.V1 + 0x4u;
        mem.WriteU32((c.SP + 0x210u), c.V0);
        c.A0 = mem.ReadU32(c.V1);
        L80025ADC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.S0 = c.S0 - 0x1u;
        L80025AE0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = c.A0 & 0x000Fu;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x16B4u));
        c.A0 = c.A0 >> 4;
        c.V1 = c.V1 + c.V0;
        c.V0 = mem.ReadU8(c.V1);
        c.A2 = c.A2 + 0x1u;
        if (c.A2 == 0u) {
            mem.WriteU8(c.S0, (byte)c.V0);
            goto L80025ADC;
        }
        mem.WriteU8(c.S0, (byte)c.V0);
        if (c.A0 != 0u) {
            c.S0 = c.S0 - 0x1u;
            goto L80025AE0;
        }
        c.S0 = c.S0 - 0x1u;
        c.S0 = c.S0 + 0x1u;
        c.V0 = c.A3 & 0x00FFu;
        if (c.V0 == 0u) {
            c.V0 = (int)c.A2 < (int)c.S2 ? 1u : 0u;
            goto L80025B80;
        }
        c.V0 = (int)c.A2 < (int)c.S2 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V1 = 0u | 0x0030u;
            goto L80025BCC;
        }
        c.V1 = 0u | 0x0030u;
        L80025B24: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.S0 = c.S0 - 0x1u;
        c.A2 = c.A2 + 0x1u;
        c.V0 = (int)c.A2 < (int)c.S2 ? 1u : 0u;
        if (c.V0 != 0u) {
            mem.WriteU8(c.S0, (byte)c.V1);
            goto L80025B24;
        }
        mem.WriteU8(c.S0, (byte)c.V1);
        goto L80025B84;
        L80025B40: ;
        c.V0 = mem.ReadU32((c.SP + 0x210u));
        c.S0 = c.S0 - 0x1u;
        c.V1 = c.V0 + 0x4u;
        mem.WriteU32((c.SP + 0x210u), c.V1);
        c.V0 = mem.ReadU8(c.V0);
        c.A2 = 0u | 0x0001u;
        mem.WriteU8(c.S0, (byte)c.V0);
        goto L80025B80;
        L80025B60: ;
        c.V1 = mem.ReadU32((c.SP + 0x210u));
        c.V0 = c.V1 + 0x4u;
        mem.WriteU32((c.SP + 0x210u), c.V0);
        c.S0 = mem.ReadU32(c.V1);
        c.RA = 0x80025B7Cu;
        c.A0 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025C84(c, m);
        c.A2 = c.V0;
        L80025B80: ;
        c.V0 = (int)c.A2 < (int)c.S2 ? 1u : 0u;
        L80025B84: ;
        if (c.V0 == 0u) {
            goto L80025BCC;
        }
        c.A1 = 0u | 0x0020u;
        L80025B90: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A0 = mem.ReadU32((c.S1 + 0x28u));
        c.V1 = mem.ReadU32((c.S1 + 0x24u));
        c.V0 = c.A0 + 0x1u;
        c.V1 = c.V1 + c.A0;
        mem.WriteU32((c.S1 + 0x28u), c.V0);
        mem.WriteU8(c.V1, (byte)c.A1);
        c.V1 = mem.ReadU32((c.S1 + 0x28u));
        c.V0 = mem.ReadU32((c.S1 + 0x1Cu));
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S2 = c.S2 - 0x1u;
            goto L80025918;
        }
        c.S2 = c.S2 - 0x1u;
        c.V0 = (int)c.A2 < (int)c.S2 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80025B90;
        }
        L80025BCC: ;
        c.A2 = c.A2 - 0x1u;
        c.V0 = 0xFFFFFFFFu;
        if (c.A2 == c.V0) {
            c.A1 = 0xFFFFFFFFu;
            goto L80025C20;
        }
        c.A1 = 0xFFFFFFFFu;
        L80025BDC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A0 = mem.ReadU32((c.S1 + 0x28u));
        c.V0 = c.A0 + 0x1u;
        mem.WriteU32((c.S1 + 0x28u), c.V0);
        c.V0 = mem.ReadU32((c.S1 + 0x24u));
        c.V1 = mem.ReadU8(c.S0);
        c.V0 = c.V0 + c.A0;
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V1 = mem.ReadU32((c.S1 + 0x28u));
        c.V0 = mem.ReadU32((c.S1 + 0x1Cu));
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S0 = c.S0 + 0x1u;
            goto L80025918;
        }
        c.S0 = c.S0 + 0x1u;
        c.A2 = c.A2 - 0x1u;
        if (c.A2 != c.A1) {
            goto L80025BDC;
        }
        L80025C20: ;
        c.S3 = c.S3 + 0x1u;
        L80025C24: ;
        c.A1 = mem.ReadU8(c.S3);
        if (c.A1 != 0u) {
            goto L8002597C;
        }
        L80025C34: ;
        c.V0 = mem.ReadU32((c.S1 + 0x24u));
        c.V1 = mem.ReadU32((c.S1 + 0x28u));
        c.V0 = c.V0 + c.V1;
        mem.WriteU8(c.V0, (byte)0u);
        c.V0 = mem.ReadU32((c.S1 + 0x28u));
        L80025C4C: ;
        c.RA = mem.ReadU32((c.SP + 0x230u));
        c.S5 = mem.ReadU32((c.SP + 0x22Cu));
        c.S4 = mem.ReadU32((c.SP + 0x228u));
        c.S3 = mem.ReadU32((c.SP + 0x224u));
        c.S2 = mem.ReadU32((c.SP + 0x220u));
        c.S1 = mem.ReadU32((c.SP + 0x21Cu));
        c.S0 = mem.ReadU32((c.SP + 0x218u));
        c.SP = c.SP + 0x238u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80025C74(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t80025C78 = c.T2;
        c.T1 = 0x0000002Bu;
        Dispatcher.Call(c, m, _t80025C78);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80025C84(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t80025C88 = c.T2;
        c.T1 = 0x0000001Bu;
        Dispatcher.Call(c, m, _t80025C88);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void GetTPage_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = c.A1;
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        c.S3 = c.A2;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        mem.WriteU32((c.SP + 0x20u), c.RA);
        c.RA = 0x80025CC0u;
        c.S1 = c.A3;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800228F0(c, m);
        c.V1 = 0u | 0x0001u;
        if (c.V0 == c.V1) {
            c.V1 = c.S0 & 0x0003u;
            goto L80025CE0;
        }
        c.V1 = c.S0 & 0x0003u;
        c.RA = 0x80025CD4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800228F0(c, m);
        c.V1 = 0u | 0x0002u;
        if (c.V0 != c.V1) {
            c.V1 = c.S0 & 0x0003u;
            goto L80025D08;
        }
        c.V1 = c.S0 & 0x0003u;
        L80025CE0: ;
        c.V1 = c.V1 << 9;
        c.V0 = c.S2 & 0x0003u;
        c.V0 = c.V0 << 7;
        c.V1 = c.V1 | c.V0;
        c.V0 = c.S1 & 0x0300u;
        c.V0 = (uint)((int)c.V0 >> 3);
        c.V1 = c.V1 | c.V0;
        c.V0 = c.S3 & 0x03FFu;
        c.V0 = (uint)((int)c.V0 >> 6);
        goto L80025D38;
        L80025D08: ;
        c.V1 = c.V1 << 7;
        c.V0 = c.S2 & 0x0003u;
        c.V0 = c.V0 << 5;
        c.V1 = c.V1 | c.V0;
        c.V0 = c.S1 & 0x0100u;
        c.V0 = (uint)((int)c.V0 >> 4);
        c.V1 = c.V1 | c.V0;
        c.V0 = c.S3 & 0x03FFu;
        c.V0 = (uint)((int)c.V0 >> 6);
        c.V1 = c.V1 | c.V0;
        c.V0 = c.S1 & 0x0200u;
        c.V0 = c.V0 << 2;
        L80025D38: ;
        c.V0 = c.V1 | c.V0;
        c.RA = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void GetClut_movie(CpuContext c, IMemory m)
    {
        c.V0 = c.A1 << 6;
        c.A0 = (uint)((int)c.A0 >> 4);
        c.A0 = c.A0 & 0x003Fu;
        c.V0 = c.V0 | c.A0;
        c.V0 = c.V0 & 0xFFFFu;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DumpTPage_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        c.RA = 0x80025D88u;
        c.S0 = c.A0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800228F0(c, m);
        c.V1 = 0u | 0x0001u;
        if (c.V0 == c.V1) {
            goto L80025DA8;
        }
        c.RA = 0x80025D9Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800228F0(c, m);
        c.V1 = 0u | 0x0002u;
        if (c.V0 != c.V1) {
            c.V0 = c.S0 & 0xFFFFu;
            goto L80025DEC;
        }
        c.V0 = c.S0 & 0xFFFFu;
        L80025DA8: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x3BCu;
        c.V0 = c.S0 & 0xFFFFu;
        c.A1 = c.V0 >> 9;
        c.A1 = c.A1 & 0x0003u;
        c.A2 = c.V0 >> 7;
        c.A2 = c.A2 & 0x0003u;
        c.A3 = c.V0 << 6;
        c.A3 = c.A3 & 0x07C0u;
        c.V0 = c.V0 << 3;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2364u));
        c.V0 = c.V0 & 0x0300u;
        {
        var _t80025DDC = c.V1;
        c.RA = 0x80025DE4u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dispatcher.Call(c, m, _t80025DDC);
        }
        goto L80025E30;
        L80025DEC: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x3BCu;
        c.A1 = c.V0 >> 7;
        c.A1 = c.A1 & 0x0003u;
        c.A2 = c.V0 >> 5;
        c.A2 = c.A2 & 0x0003u;
        c.A3 = c.V0 << 6;
        c.A3 = c.A3 & 0x07C0u;
        c.V1 = c.V0 << 4;
        c.V1 = c.V1 & 0x0100u;
        c.V0 = c.V0 >> 2;
        c.V0 = c.V0 & 0x0200u;
        c.T0 = 0x80040000u;
        c.T0 = mem.ReadU32((c.T0 - 0x2364u));
        c.V1 = c.V1 + c.V0;
        {
        var _t80025E28 = c.T0;
        c.RA = 0x80025E30u;
        mem.WriteU32((c.SP + 0x10u), c.V1);
        Dispatcher.Call(c, m, _t80025E28);
        }
        L80025E30: ;
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DumpClut_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.A2 = c.A0;
        c.A1 = c.A2 & 0x003Fu;
        c.A2 = c.A2 & 0xFFFFu;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x3D4u;
        c.A1 = c.A1 << 4;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        mem.WriteU32((c.SP + 0x10u), c.RA);
        {
        var _t80025E6C = c.V0;
        c.RA = 0x80025E74u;
        c.A2 = c.A2 >> 6;
        Dispatcher.Call(c, m, _t80025E6C);
        }
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void NextPrim_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x00FF0000u;
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = c.V1 | 0xFFFFu;
        c.V0 = c.V0 & c.V1;
        c.V1 = 0x80000000u;
        c.V0 = c.V0 | c.V1;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void IsEndPrim_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x00FF0000u;
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = c.V1 | 0xFFFFu;
        c.V0 = c.V0 & c.V1;
        c.V0 = c.V0 ^ c.V1;
        c.V0 = c.V0 < 0x00000001u ? 1u : 0u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void AddPrim_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A2 = 0x00FF0000u;
        c.A2 = c.A2 | 0xFFFFu;
        c.A3 = 0xFF000000u;
        c.V1 = mem.ReadU32(c.A1);
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = c.V1 & c.A3;
        c.V0 = c.V0 & c.A2;
        c.V1 = c.V1 | c.V0;
        mem.WriteU32(c.A1, c.V1);
        c.V0 = mem.ReadU32(c.A0);
        c.A1 = c.A1 & c.A2;
        c.V0 = c.V0 & c.A3;
        c.V0 = c.V0 | c.A1;
        mem.WriteU32(c.A0, c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void AddPrims_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A3 = 0x00FF0000u;
        c.A3 = c.A3 | 0xFFFFu;
        c.T0 = 0xFF000000u;
        c.V1 = mem.ReadU32(c.A2);
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = c.V1 & c.T0;
        c.V0 = c.V0 & c.A3;
        c.V1 = c.V1 | c.V0;
        mem.WriteU32(c.A2, c.V1);
        c.V0 = mem.ReadU32(c.A0);
        c.A1 = c.A1 & c.A3;
        c.V0 = c.V0 & c.T0;
        c.V0 = c.V0 | c.A1;
        mem.WriteU32(c.A0, c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CatPrim_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A2 = 0x00FF0000u;
        c.A2 = c.A2 | 0xFFFFu;
        c.V1 = 0xFF000000u;
        c.V0 = mem.ReadU32(c.A0);
        c.A1 = c.A1 & c.A2;
        c.V0 = c.V0 & c.V1;
        c.V0 = c.V0 | c.A1;
        mem.WriteU32(c.A0, c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void TermPrim_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x00FF0000u;
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = c.V1 | 0xFFFFu;
        c.V0 = c.V0 | c.V1;
        mem.WriteU32(c.A0, c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetSemiTrans_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        if (c.A1 == 0u) {
            goto L80025F84;
        }
        c.V0 = mem.ReadU8((c.A0 + 0x7u));
        c.V0 = c.V0 | 0x0002u;
        goto L80025F90;
        L80025F84: ;
        c.V0 = mem.ReadU8((c.A0 + 0x7u));
        c.V0 = c.V0 & 0x00FDu;
        L80025F90: ;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetShadeTex_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        if (c.A1 == 0u) {
            goto L80025FAC;
        }
        c.V0 = mem.ReadU8((c.A0 + 0x7u));
        c.V0 = c.V0 | 0x0001u;
        goto L80025FB8;
        L80025FAC: ;
        c.V0 = mem.ReadU8((c.A0 + 0x7u));
        c.V0 = c.V0 & 0x00FEu;
        L80025FB8: ;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetPolyF3_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0004u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0020u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetPolyFT3_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0007u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0024u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetPolyG3_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0006u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0030u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetPolyGT3_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0009u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0034u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetPolyF4_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0005u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0028u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetPolyFT4_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0009u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x002Cu;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetPolyG4_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0008u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0038u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetPolyGT4_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x000Cu;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x003Cu;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetSprt8_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0003u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0074u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetSprt16_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0003u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x007Cu;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetSprt_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0004u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0064u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetTile1_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0002u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0068u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetTile8_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0002u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0070u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetTile16_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0002u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0078u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetTile_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0003u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0060u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetLineF2_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0003u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0040u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetLineG2_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0004u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0050u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetLineF3_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x55550000u;
        c.V1 = c.V1 | 0x5555u;
        c.V0 = 0u | 0x0005u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0048u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        mem.WriteU32((c.A0 + 0x14u), c.V1);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetLineG3_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x55550000u;
        c.V1 = c.V1 | 0x5555u;
        c.V0 = 0u | 0x0007u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0058u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        mem.WriteU32((c.A0 + 0x1Cu), c.V1);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetLineF4_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x55550000u;
        c.V1 = c.V1 | 0x5555u;
        c.V0 = 0u | 0x0006u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x004Cu;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        mem.WriteU32((c.A0 + 0x18u), c.V1);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetLineG4_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x55550000u;
        c.V1 = c.V1 | 0x5555u;
        c.V0 = 0u | 0x0009u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x005Cu;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        mem.WriteU32((c.A0 + 0x24u), c.V1);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetBlockFill_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0003u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0002u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800261A8(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0u | 0x0005u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V0);
        c.V0 = 0u | 0x0001u;
        mem.WriteU8((c.A0 + 0x7u), (byte)c.V0);
        c.V0 = 0x80000000u;
        mem.WriteU32((c.A0 + 0x8u), c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void MargePrim_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = mem.ReadU8((c.A0 + 0x3u));
        c.V1 = mem.ReadU8((c.A1 + 0x3u));
        c.V0 = c.V0 + c.V1;
        c.V1 = c.V0 + 0x1u;
        c.V0 = (int)c.V1 < 33 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = 0u;
            goto L800261F0;
        }
        c.V0 = 0u;
        mem.WriteU8((c.A0 + 0x3u), (byte)c.V1);
        mem.WriteU32(c.A1, 0u);
        goto L800261F4;
        L800261F0: ;
        c.V0 = 0xFFFFFFFFu;
        L800261F4: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DumpDrawEnv_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        c.A1 = (uint)(short)mem.ReadU16(c.S0);
        c.A2 = (uint)(short)mem.ReadU16((c.S0 + 0x2u));
        c.A3 = (uint)(short)mem.ReadU16((c.S0 + 0x4u));
        c.V0 = (uint)(short)mem.ReadU16((c.S0 + 0x6u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x3E4u;
        {
        var _t8002622C = c.V1;
        c.RA = 0x80026234u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dispatcher.Call(c, m, _t8002622C);
        }
        c.A1 = (uint)(short)mem.ReadU16((c.S0 + 0x8u));
        c.A2 = (uint)(short)mem.ReadU16((c.S0 + 0xAu));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x3FCu;
        c.RA = 0x80026254u;
        Dispatcher.Call(c, m, c.V0);
        c.A1 = (uint)(short)mem.ReadU16((c.S0 + 0xCu));
        c.A2 = (uint)(short)mem.ReadU16((c.S0 + 0xEu));
        c.A3 = (uint)(short)mem.ReadU16((c.S0 + 0x10u));
        c.V0 = (uint)(short)mem.ReadU16((c.S0 + 0x12u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x40Cu;
        {
        var _t80026274 = c.V1;
        c.RA = 0x8002627Cu;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dispatcher.Call(c, m, _t80026274);
        }
        c.A1 = mem.ReadU8((c.S0 + 0x16u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x424u;
        c.RA = 0x80026298u;
        Dispatcher.Call(c, m, c.V0);
        c.A1 = mem.ReadU8((c.S0 + 0x17u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x430u;
        c.RA = 0x800262B4u;
        Dispatcher.Call(c, m, c.V0);
        c.RA = 0x800262BCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800228F0(c, m);
        c.V1 = 0u | 0x0001u;
        if (c.V0 == c.V1) {
            goto L800262DC;
        }
        c.RA = 0x800262D0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800228F0(c, m);
        c.V1 = 0u | 0x0002u;
        if (c.V0 != c.V1) {
            goto L80026320;
        }
        L800262DC: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x3BCu;
        c.V0 = mem.ReadU16((c.S0 + 0x14u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2364u));
        c.A1 = c.V0 >> 9;
        c.A1 = c.A1 & 0x0003u;
        c.A2 = c.V0 >> 7;
        c.A2 = c.A2 & 0x0003u;
        c.A3 = c.V0 << 6;
        c.A3 = c.A3 & 0x07C0u;
        c.V0 = c.V0 << 3;
        c.V0 = c.V0 & 0x0300u;
        {
        var _t80026310 = c.V1;
        c.RA = 0x80026318u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dispatcher.Call(c, m, _t80026310);
        }
        goto L80026368;
        L80026320: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x3BCu;
        c.V0 = mem.ReadU16((c.S0 + 0x14u));
        c.T0 = 0x80040000u;
        c.T0 = mem.ReadU32((c.T0 - 0x2364u));
        c.A1 = c.V0 >> 7;
        c.A1 = c.A1 & 0x0003u;
        c.A2 = c.V0 >> 5;
        c.A2 = c.A2 & 0x0003u;
        c.A3 = c.V0 << 6;
        c.A3 = c.A3 & 0x07C0u;
        c.V1 = c.V0 << 4;
        c.V1 = c.V1 & 0x0100u;
        c.V0 = c.V0 >> 2;
        c.V0 = c.V0 & 0x0200u;
        c.V1 = c.V1 + c.V0;
        {
        var _t80026360 = c.T0;
        c.RA = 0x80026368u;
        mem.WriteU32((c.SP + 0x10u), c.V1);
        Dispatcher.Call(c, m, _t80026360);
        }
        L80026368: ;
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DumpDispEnv_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        c.A1 = (uint)(short)mem.ReadU16(c.S0);
        c.A2 = (uint)(short)mem.ReadU16((c.S0 + 0x2u));
        c.A3 = (uint)(short)mem.ReadU16((c.S0 + 0x4u));
        c.V0 = (uint)(short)mem.ReadU16((c.S0 + 0x6u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x43Cu;
        {
        var _t800263AC = c.V1;
        c.RA = 0x800263B4u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dispatcher.Call(c, m, _t800263AC);
        }
        c.A1 = (uint)(short)mem.ReadU16((c.S0 + 0x8u));
        c.A2 = (uint)(short)mem.ReadU16((c.S0 + 0xAu));
        c.A3 = (uint)(short)mem.ReadU16((c.S0 + 0xCu));
        c.V0 = (uint)(short)mem.ReadU16((c.S0 + 0xEu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x458u;
        {
        var _t800263D4 = c.V1;
        c.RA = 0x800263DCu;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dispatcher.Call(c, m, _t800263D4);
        }
        c.A1 = mem.ReadU8((c.S0 + 0x10u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x474u;
        c.RA = 0x800263F8u;
        Dispatcher.Call(c, m, c.V0);
        c.A1 = mem.ReadU8((c.S0 + 0x11u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x2364u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x480u;
        c.RA = 0x80026414u;
        Dispatcher.Call(c, m, c.V0);
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void LoadTPage_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x30u;
        mem.WriteU32((c.SP + 0x24u), c.S3);
        c.S3 = mem.ReadU32((c.SP + 0x40u));
        c.V1 = mem.ReadU32((c.SP + 0x44u));
        c.V0 = mem.ReadU32((c.SP + 0x48u));
        c.T0 = c.A0;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A1;
        mem.WriteU32((c.SP + 0x20u), c.S2);
        c.S2 = c.A2;
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.S1 = c.A3;
        mem.WriteU32((c.SP + 0x28u), c.RA);
        mem.WriteU16((c.SP + 0x10u), (ushort)c.S1);
        mem.WriteU16((c.SP + 0x16u), (ushort)c.V0);
        c.V0 = 0u | 0x0001u;
        if (c.S0 == c.V0) {
            mem.WriteU16((c.SP + 0x12u), (ushort)c.S3);
            goto L800264B8;
        }
        mem.WriteU16((c.SP + 0x12u), (ushort)c.S3);
        c.V0 = (int)c.S0 < 2 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L8002648C;
        }
        if (c.S0 == 0u) {
            c.A0 = c.SP + 0x10u;
            goto L800264A0;
        }
        c.A0 = c.SP + 0x10u;
        goto L800264D4;
        L8002648C: ;
        c.V0 = 0u | 0x0002u;
        if (c.S0 == c.V0) {
            c.A0 = c.SP + 0x10u;
            goto L800264CC;
        }
        c.A0 = c.SP + 0x10u;
        goto L800264D4;
        L800264A0: ;
        if ((int)c.V1 >= 0) {
            c.V0 = c.V1;
            goto L800264AC;
        }
        c.V0 = c.V1;
        c.V0 = c.V1 + 0x3u;
        L800264AC: ;
        c.V0 = (uint)((int)c.V0 >> 2);
        mem.WriteU16((c.SP + 0x14u), (ushort)c.V0);
        goto L800264D0;
        L800264B8: ;
        c.V0 = c.V1 >> 31;
        c.V0 = c.V1 + c.V0;
        c.V0 = (uint)((int)c.V0 >> 1);
        mem.WriteU16((c.SP + 0x14u), (ushort)c.V0);
        goto L800264D0;
        L800264CC: ;
        mem.WriteU16((c.SP + 0x14u), (ushort)c.V1);
        L800264D0: ;
        c.A0 = c.SP + 0x10u;
        L800264D4: ;
        c.RA = 0x800264DCu;
        c.A1 = c.T0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.LoadImage_movie(c, m);
        c.A0 = c.S0;
        c.A1 = c.S2;
        c.A2 = c.S1;
        c.RA = 0x800264F0u;
        c.A3 = c.S3;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.GetTPage_movie(c, m);
        c.V0 = c.V0 & 0xFFFFu;
        c.RA = mem.ReadU32((c.SP + 0x28u));
        c.S3 = mem.ReadU32((c.SP + 0x24u));
        c.S2 = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x30u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void LoadClut_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        c.V0 = c.A0;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A1;
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.S1 = c.A2;
        c.A0 = c.SP + 0x10u;
        c.A1 = c.V0;
        c.V0 = 0u | 0x0100u;
        mem.WriteU16((c.SP + 0x14u), (ushort)c.V0);
        c.V0 = 0u | 0x0001u;
        mem.WriteU32((c.SP + 0x20u), c.RA);
        mem.WriteU16((c.SP + 0x10u), (ushort)c.S0);
        mem.WriteU16((c.SP + 0x12u), (ushort)c.S1);
        c.RA = 0x80026554u;
        mem.WriteU16((c.SP + 0x16u), (ushort)c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.LoadImage_movie(c, m);
        c.A0 = c.S0;
        c.RA = 0x80026560u;
        c.A1 = c.S1;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.GetClut_movie(c, m);
        c.V0 = c.V0 & 0xFFFFu;
        c.RA = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002657C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        c.S3 = mem.ReadU32((c.SP + 0x38u));
        mem.WriteU32((c.SP + 0x20u), c.S4);
        c.S4 = c.A0;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A1;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = c.A2;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        mem.WriteU32((c.SP + 0x24u), c.RA);
        c.RA = 0x800265B0u;
        c.S0 = c.A3;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B38C(c, m);
        c.V0 = 0u | 0x0001u;
        mem.WriteU16(c.S4, (ushort)c.S1);
        mem.WriteU16((c.S4 + 0x2u), (ushort)c.S2);
        mem.WriteU16((c.S4 + 0x4u), (ushort)c.S0);
        mem.WriteU16((c.S4 + 0xCu), (ushort)0u);
        mem.WriteU16((c.S4 + 0xEu), (ushort)0u);
        mem.WriteU16((c.S4 + 0x10u), (ushort)0u);
        mem.WriteU16((c.S4 + 0x12u), (ushort)0u);
        mem.WriteU8((c.S4 + 0x19u), (byte)0u);
        mem.WriteU8((c.S4 + 0x1Au), (byte)0u);
        mem.WriteU8((c.S4 + 0x1Bu), (byte)0u);
        mem.WriteU8((c.S4 + 0x16u), (byte)c.V0);
        mem.WriteU8((c.S4 + 0x17u), (byte)0u);
        mem.WriteU16((c.S4 + 0x8u), (ushort)c.S1);
        mem.WriteU16((c.S4 + 0xAu), (ushort)c.S2);
        c.RA = 0x800265F4u;
        mem.WriteU16((c.S4 + 0x6u), (ushort)c.S3);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800228F0(c, m);
        c.V1 = 0u | 0x0001u;
        if (c.V0 == c.V1) {
            c.V0 = c.S4;
            goto L8002660C;
        }
        c.V0 = c.S4;
        c.RA = 0x80026608u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800228F0(c, m);
        c.V0 = c.S4;
        L8002660C: ;
        c.V1 = 0u | 0x000Au;
        mem.WriteU16((c.V0 + 0x14u), (ushort)c.V1);
        mem.WriteU8((c.V0 + 0x18u), (byte)0u);
        c.RA = mem.ReadU32((c.SP + 0x24u));
        c.S4 = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetDefDispEnv_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = mem.ReadU32((c.SP + 0x10u));
        c.V0 = c.A0;
        mem.WriteU16(c.V0, (ushort)c.A1);
        mem.WriteU16((c.V0 + 0x2u), (ushort)c.A2);
        mem.WriteU16((c.V0 + 0x4u), (ushort)c.A3);
        mem.WriteU16((c.V0 + 0x8u), (ushort)0u);
        mem.WriteU16((c.V0 + 0xAu), (ushort)0u);
        mem.WriteU16((c.V0 + 0xCu), (ushort)0u);
        mem.WriteU16((c.V0 + 0xEu), (ushort)0u);
        mem.WriteU8((c.V0 + 0x11u), (byte)0u);
        mem.WriteU8((c.V0 + 0x10u), (byte)0u);
        mem.WriteU8((c.V0 + 0x13u), (byte)0u);
        mem.WriteU8((c.V0 + 0x12u), (byte)0u);
        mem.WriteU16((c.V0 + 0x6u), (ushort)c.V1);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdInit_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0u | 0x0004u;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        L80026688: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80026690u;
        c.A0 = 0u | 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdReset_movie(c, m);
        c.V1 = 0u | 0x0001u;
        if (c.V0 != c.V1) {
            c.S0 = c.S0 - 0x1u;
            goto L800266D4;
        }
        c.S0 = c.S0 - 0x1u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x6708u;
        c.RA = 0x800266ACu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027448(c, m);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x6730u;
        c.RA = 0x800266BCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027460(c, m);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x6758u;
        c.RA = 0x800266CCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027478(c, m);
        c.V0 = 0u | 0x0001u;
        goto L800266F4;
        L800266D4: ;
        c.V0 = 0xFFFFFFFFu;
        if (c.S0 != c.V0) {
            goto L80026688;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x48Cu;
        c.RA = 0x800266F0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0u;
        L800266F4: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80026708(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.A0 = 0xF0000000u;
        c.A0 = c.A0 | 0x0003u;
        c.RA = 0x80026720u;
        c.A1 = 0u | 0x0020u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026780(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80026730(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.A0 = 0xF0000000u;
        c.A0 = c.A0 | 0x0003u;
        c.RA = 0x80026748u;
        c.A1 = 0u | 0x0040u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026780(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80026758(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.A0 = 0xF0000000u;
        c.A0 = c.A0 | 0x0003u;
        c.RA = 0x80026770u;
        c.A1 = 0u | 0x0040u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026780(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80026780(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t80026784 = c.T2;
        c.T1 = 0x00000007u;
        Dispatcher.Call(c, m, _t80026784);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdRead2_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A0;
        c.A0 = 0u | 0x000Eu;
        c.A1 = c.SP + 0x10u;
        c.A2 = 0u;
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        c.RA = 0x800267B4u;
        mem.WriteU8((c.SP + 0x10u), (byte)c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027490(c, m);
        c.V0 = c.S0 & 0x0100u;
        if (c.V0 == 0u) {
            c.V0 = c.S0 & 0x0020u;
            goto L80026800;
        }
        c.V0 = c.S0 & 0x0020u;
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0001u;
            goto L800267D8;
        }
        c.V0 = 0u | 0x0001u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E4u), 0u);
        goto L800267E0;
        L800267D8: ;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E4u), c.V0);
        L800267E0: ;
        c.A0 = 0x80030000u;
        c.A0 = c.A0 - 0x5624u;
        c.RA = 0x800267F0u;
        Dispatcher.Call(c, m, 0x800278B0u);
        c.A0 = 0x80030000u;
        c.A0 = c.A0 - 0x6310u;
        c.RA = 0x80026800u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027460(c, m);
        L80026800: ;
        c.A0 = 0u | 0x001Bu;
        c.A1 = 0u;
        c.RA = 0x80026810u;
        c.A2 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027490(c, m);
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void StSetStream_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A3;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = mem.ReadU32((c.SP + 0x30u));
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        c.RA = 0x8002684Cu;
        c.A0 = 0u | 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StSetMask_movie(c, m);
        c.S0 = c.S0 & 0x0001u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E44u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45ECu), c.S1);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45E0u), c.S0);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4620u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45F8u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU16((c.At + 0x45DCu), (ushort)0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45D8u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45F0u), c.S2);
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800268AC(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x169Cu));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1600u));
        c.SP = c.SP - 0x50u;
        mem.WriteU32((c.SP + 0x44u), c.S5);
        c.S5 = c.A0;
        mem.WriteU32((c.SP + 0x3Cu), c.S3);
        c.S3 = c.A1;
        mem.WriteU32((c.SP + 0x48u), c.RA);
        mem.WriteU32((c.SP + 0x40u), c.S4);
        mem.WriteU32((c.SP + 0x38u), c.S2);
        mem.WriteU32((c.SP + 0x34u), c.S1);
        if (c.V1 == c.V0) {
            mem.WriteU32((c.SP + 0x30u), c.S0);
            goto L8002690C;
        }
        mem.WriteU32((c.SP + 0x30u), c.S0);
        c.RA = 0x800268F0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026BB8(c, m);
        if (c.V0 == 0u) {
            c.V0 = 0u;
            goto L80026B6C;
        }
        c.V0 = 0u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1600u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x169Cu), c.V0);
        L8002690C: ;
        c.V1 = mem.ReadU8(c.S3);
        c.V0 = 0u | 0x005Cu;
        if (c.V1 == c.V0) {
            c.A0 = 0u | 0x0001u;
            goto L8002692C;
        }
        c.A0 = 0u | 0x0001u;
        c.V0 = 0u;
        goto L80026B6C;
        L80026924: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU8((c.SP + 0x10u), (byte)0u);
        goto L800269BC;
        L8002692C: ;
        mem.WriteU8((c.SP + 0x10u), (byte)0u);
        c.S0 = c.S3;
        c.S2 = 0u;
        c.S4 = 0u | 0x005Cu;
        L8002693C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.S0);
        if (c.V0 == c.S4) {
            c.S1 = c.SP + 0x10u;
            goto L80026980;
        }
        c.S1 = c.SP + 0x10u;
        c.V1 = 0u | 0x005Cu;
        c.V0 = mem.ReadU8(c.S0);
        L80026954: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.V0 == 0u) {
            c.V0 = (int)c.S2 < 8 ? 1u : 0u;
            goto L800269C0;
        }
        c.V0 = (int)c.S2 < 8 ? 1u : 0u;
        c.V0 = mem.ReadU8(c.S0);
        c.S0 = c.S0 + 0x1u;
        mem.WriteU8(c.S1, (byte)c.V0);
        c.V0 = mem.ReadU8(c.S0);
        if (c.V0 != c.V1) {
            c.S1 = c.S1 + 0x1u;
            goto L80026954;
        }
        c.S1 = c.S1 + 0x1u;
        c.V0 = mem.ReadU8(c.S0);
        L80026980: ;
        if (c.V0 == 0u) {
            c.V0 = (int)c.S2 < 8 ? 1u : 0u;
            goto L800269C0;
        }
        c.V0 = (int)c.S2 < 8 ? 1u : 0u;
        c.S0 = c.S0 + 0x1u;
        mem.WriteU8(c.S1, (byte)0u);
        c.RA = 0x8002699Cu;
        c.A1 = c.SP + 0x10u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026EAC(c, m);
        c.A0 = c.V0;
        c.V0 = 0xFFFFFFFFu;
        if (c.A0 == c.V0) {
            goto L80026924;
        }
        c.S2 = c.S2 + 0x1u;
        c.V0 = (int)c.S2 < 8 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L8002693C;
        }
        L800269BC: ;
        c.V0 = (int)c.S2 < 8 ? 1u : 0u;
        L800269C0: ;
        if (c.V0 != 0u) {
            goto L800269F4;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            c.A1 = c.S3;
            goto L80026B68;
        }
        c.A1 = c.S3;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x4A4u;
        c.RA = 0x800269ECu;
        c.A2 = c.S2;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0u;
        goto L80026B6C;
        L800269F4: ;
        c.V0 = mem.ReadU8((c.SP + 0x10u));
        if (c.V0 != 0u) {
            goto L80026A28;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            c.A1 = c.S3;
            goto L80026B68;
        }
        c.A1 = c.S3;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x4C0u;
        goto L80026B60;
        L80026A28: ;
        c.RA = 0x80026A30u;
        mem.WriteU8(c.S1, (byte)0u);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026F58(c, m);
        if (c.V0 != 0u) {
            goto L80026A64;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            c.V0 = 0u;
            goto L80026B6C;
        }
        c.V0 = 0u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x4D8u;
        c.RA = 0x80026A5Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0u;
        goto L80026B6C;
        L80026A64: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S2 = 0u;
            goto L80026A8C;
        }
        c.S2 = 0u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x4F4u;
        c.RA = 0x80026A8Cu;
        c.A1 = c.SP + 0x10u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L80026A8C: ;
        c.V0 = 0x800A0000u;
        c.V0 = c.V0 + 0x21B0u;
        c.S0 = c.V0 - 0x8u;
        c.S3 = c.V0;
        c.S1 = 0u;
        L80026AA0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.At = 0x800A0000u;
        c.At = c.At + 0x21B0u;
        c.At = c.At + c.S1;
        c.V0 = mem.ReadU8(c.At);
        if (c.V0 == 0u) {
            c.A0 = c.S3;
            goto L80026B44;
        }
        c.A0 = c.S3;
        c.RA = 0x80026AC4u;
        c.A1 = c.SP + 0x10u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026B94(c, m);
        if (c.V0 == 0u) {
            goto L80026B2C;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80026AF4;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x514u;
        c.RA = 0x80026AF4u;
        c.A1 = c.SP + 0x10u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L80026AF4: ;
        c.V0 = mem.ReadU32(c.S0);
        c.V1 = mem.ReadU32((c.S0 + 0x4u));
        c.A0 = mem.ReadU32((c.S0 + 0x8u));
        c.A1 = mem.ReadU32((c.S0 + 0xCu));
        mem.WriteU32(c.S5, c.V0);
        mem.WriteU32((c.S5 + 0x4u), c.V1);
        mem.WriteU32((c.S5 + 0x8u), c.A0);
        mem.WriteU32((c.S5 + 0xCu), c.A1);
        c.V0 = mem.ReadU32((c.S0 + 0x10u));
        c.V1 = mem.ReadU32((c.S0 + 0x14u));
        mem.WriteU32((c.S5 + 0x10u), c.V0);
        mem.WriteU32((c.S5 + 0x14u), c.V1);
        c.V0 = c.S0;
        goto L80026B6C;
        L80026B2C: ;
        c.S0 = c.S0 + 0x18u;
        c.S3 = c.S3 + 0x18u;
        c.S2 = c.S2 + 0x1u;
        c.V0 = (int)c.S2 < 64 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S1 = c.S1 + 0x18u;
            goto L80026AA0;
        }
        c.S1 = c.S1 + 0x18u;
        L80026B44: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            c.A1 = c.SP + 0x10u;
            goto L80026B68;
        }
        c.A1 = c.SP + 0x10u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x520u;
        L80026B60: ;
        c.RA = 0x80026B68u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L80026B68: ;
        c.V0 = 0u;
        L80026B6C: ;
        c.RA = mem.ReadU32((c.SP + 0x48u));
        c.S5 = mem.ReadU32((c.SP + 0x44u));
        c.S4 = mem.ReadU32((c.SP + 0x40u));
        c.S3 = mem.ReadU32((c.SP + 0x3Cu));
        c.S2 = mem.ReadU32((c.SP + 0x38u));
        c.S1 = mem.ReadU32((c.SP + 0x34u));
        c.S0 = mem.ReadU32((c.SP + 0x30u));
        c.SP = c.SP + 0x50u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80026B94(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x80026BA4u;
        c.A2 = 0u | 0x000Cu;
        Dispatcher.Call(c, m, 0x800272C4u);
        c.V0 = c.V0 < 0x00000001u ? 1u : 0u;
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80026BB8(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x40u;
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u | 0x0010u;
        mem.WriteU32((c.SP + 0x20u), c.S0);
        c.S0 = 0x800A0000u;
        c.S0 = c.S0 + 0x3DA8u;
        c.A2 = c.S0;
        mem.WriteU32((c.SP + 0x38u), c.RA);
        mem.WriteU32((c.SP + 0x34u), c.S5);
        mem.WriteU32((c.SP + 0x30u), c.S4);
        mem.WriteU32((c.SP + 0x2Cu), c.S3);
        mem.WriteU32((c.SP + 0x28u), c.S2);
        c.RA = 0x80026BF0u;
        mem.WriteU32((c.SP + 0x24u), c.S1);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027214(c, m);
        c.S1 = c.V0;
        c.V0 = 0u | 0x0001u;
        if (c.S1 == c.V0) {
            c.A0 = c.S0 + 0x1u;
            goto L80026C2C;
        }
        c.A0 = c.S0 + 0x1u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            c.V0 = 0u;
            goto L80026E84;
        }
        c.V0 = 0u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x530u;
        c.RA = 0x80026C24u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0u;
        goto L80026E84;
        L80026C2C: ;
        c.A1 = 0x80020000u;
        c.A1 = c.A1 + 0x55Cu;
        c.RA = 0x80026C3Cu;
        c.A2 = 0u | 0x0005u;
        Dispatcher.Call(c, m, 0x800272C4u);
        if (c.V0 == 0u) {
            goto L80026C70;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            c.V0 = 0u;
            goto L80026E84;
        }
        c.V0 = 0u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x564u;
        c.RA = 0x80026C68u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0u;
        goto L80026E84;
        L80026C70: ;
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x3E34u;
        c.V0 = mem.ReadWordLeft(c.V0, (c.A1 + 0x3u));
        c.V0 = mem.ReadWordRight(c.V0, c.A1);
        mem.WriteWordLeft((c.SP + 0x1Bu), c.V0);
        mem.WriteWordRight((c.SP + 0x18u), c.V0);
        c.A0 = 0u | 0x0001u;
        c.A1 = mem.ReadU32((c.SP + 0x18u));
        c.RA = 0x80026C9Cu;
        c.A2 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027214(c, m);
        if (c.V0 == c.S1) {
            goto L80026CD4;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            c.V0 = 0u;
            goto L80026E84;
        }
        c.V0 = 0u;
        c.A1 = mem.ReadU32((c.SP + 0x18u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x594u;
        c.RA = 0x80026CCCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0u;
        goto L80026E84;
        L80026CD4: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S1 = c.S0;
            goto L80026CFC;
        }
        c.S1 = c.S0;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x5B8u;
        c.RA = 0x80026CFCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L80026CFC: ;
        c.V0 = 0u | 0x0001u;
        if (c.V0 == 0u) {
            c.A3 = 0u;
            goto L80026E28;
        }
        c.A3 = 0u;
        c.S4 = 0x800A0000u;
        c.S4 = c.S4 + 0x27B0u;
        c.S5 = c.S4 + 0x4u;
        L80026D14: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.S1);
        if (c.V0 == 0u) {
            c.V0 = c.A3 << 1;
            goto L80026E28;
        }
        c.V0 = c.A3 << 1;
        c.V0 = c.V0 + c.A3;
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 - c.A3;
        c.S0 = c.V0 << 2;
        c.V0 = c.S0 + c.S4;
        c.V1 = mem.ReadWordLeft(c.V1, (c.S1 + 0x5u));
        c.V1 = mem.ReadWordRight(c.V1, (c.S1 + 0x2u));
        mem.WriteWordLeft((c.V0 + 0x3u), c.V1);
        mem.WriteWordRight(c.V0, c.V1);
        c.S2 = c.S0 + c.S5;
        c.A0 = c.S2;
        c.V0 = mem.ReadU8((c.S1 + 0x6u));
        c.S3 = c.A3 + 0x1u;
        c.At = 0x800A0000u;
        c.At = c.At + 0x27A8u;
        c.At = c.At + c.S0;
        mem.WriteU32(c.At, c.S3);
        c.At = 0x800A0000u;
        c.At = c.At + 0x27ACu;
        c.At = c.At + c.S0;
        mem.WriteU32(c.At, c.V0);
        c.A2 = mem.ReadU8(c.S1);
        c.RA = 0x80026D88u;
        c.A1 = c.S1 + 0x8u;
        Dispatcher.Call(c, m, 0x80027280u);
        c.V0 = mem.ReadU8(c.S1);
        c.V0 = c.S2 + c.V0;
        mem.WriteU8(c.V0, (byte)0u);
        c.V1 = mem.ReadU8(c.S1);
        c.V0 = c.V1 & 0x0001u;
        c.V0 = c.V0 + 0x8u;
        c.V1 = c.V1 + c.V0;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S1 = c.S1 + c.V1;
            goto L80026E04;
        }
        c.S1 = c.S1 + c.V1;
        c.At = 0x800A0000u;
        c.At = c.At + 0x27B0u;
        c.At = c.At + c.S0;
        c.A1 = mem.ReadU32(c.At);
        c.At = 0x800A0000u;
        c.At = c.At + 0x27A8u;
        c.At = c.At + c.S0;
        c.A2 = mem.ReadU32(c.At);
        c.At = 0x800A0000u;
        c.At = c.At + 0x27ACu;
        c.At = c.At + c.S0;
        c.A3 = mem.ReadU32(c.At);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x5D8u;
        c.RA = 0x80026E04u;
        mem.WriteU32((c.SP + 0x10u), c.S2);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L80026E04: ;
        c.A3 = c.S3;
        c.V0 = (int)c.A3 < 128 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80026E54;
        }
        c.V0 = 0x800A0000u;
        c.V0 = c.V0 + 0x45A8u;
        c.V0 = c.S1 < c.V0 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80026D14;
        }
        L80026E28: ;
        c.V0 = (int)c.A3 < 128 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.A3 << 1;
            goto L80026E54;
        }
        c.V0 = c.A3 << 1;
        c.V0 = c.V0 + c.A3;
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 - c.A3;
        c.V0 = c.V0 << 2;
        c.At = 0x800A0000u;
        c.At = c.At + 0x27ACu;
        c.At = c.At + c.V0;
        mem.WriteU32(c.At, 0u);
        L80026E54: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x16A0u), 0u);
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x0001u;
            goto L80026E84;
        }
        c.V0 = 0u | 0x0001u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x5ECu;
        c.RA = 0x80026E80u;
        c.A1 = c.A3;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0u | 0x0001u;
        L80026E84: ;
        c.RA = mem.ReadU32((c.SP + 0x38u));
        c.S5 = mem.ReadU32((c.SP + 0x34u));
        c.S4 = mem.ReadU32((c.SP + 0x30u));
        c.S3 = mem.ReadU32((c.SP + 0x2Cu));
        c.S2 = mem.ReadU32((c.SP + 0x28u));
        c.S1 = mem.ReadU32((c.SP + 0x24u));
        c.S0 = mem.ReadU32((c.SP + 0x20u));
        c.SP = c.SP + 0x40u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80026EAC(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        c.S3 = c.A0;
        mem.WriteU32((c.SP + 0x20u), c.S4);
        c.S4 = c.A1;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0u;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = 0x800A0000u;
        c.S2 = c.S2 + 0x27B4u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = 0u;
        mem.WriteU32((c.SP + 0x24u), c.RA);
        L80026EE0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.At = 0x800A0000u;
        c.At = c.At + 0x27ACu;
        c.At = c.At + c.S1;
        c.V0 = mem.ReadU32(c.At);
        if (c.V0 == 0u) {
            goto L80026F30;
        }
        if (c.V0 != c.S3) {
            c.A0 = c.S4;
            goto L80026F1C;
        }
        c.A0 = c.S4;
        c.RA = 0x80026F0Cu;
        c.A1 = c.S2;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800272B4(c, m);
        if (c.V0 != 0u) {
            c.S2 = c.S2 + 0x2Cu;
            goto L80026F20;
        }
        c.S2 = c.S2 + 0x2Cu;
        c.V0 = c.S0 + 0x1u;
        goto L80026F34;
        L80026F1C: ;
        c.S2 = c.S2 + 0x2Cu;
        L80026F20: ;
        c.S0 = c.S0 + 0x1u;
        c.V0 = (int)c.S0 < 128 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S1 = c.S1 + 0x2Cu;
            goto L80026EE0;
        }
        c.S1 = c.S1 + 0x2Cu;
        L80026F30: ;
        c.V0 = 0xFFFFFFFFu;
        L80026F34: ;
        c.RA = mem.ReadU32((c.SP + 0x24u));
        c.S4 = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80026F58(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x16A0u));
        c.SP = c.SP - 0x40u;
        mem.WriteU32((c.SP + 0x38u), c.S6);
        c.S6 = c.A0;
        mem.WriteU32((c.SP + 0x3Cu), c.RA);
        mem.WriteU32((c.SP + 0x34u), c.S5);
        mem.WriteU32((c.SP + 0x30u), c.S4);
        mem.WriteU32((c.SP + 0x2Cu), c.S3);
        mem.WriteU32((c.SP + 0x28u), c.S2);
        mem.WriteU32((c.SP + 0x24u), c.S1);
        if (c.S6 == c.V0) {
            mem.WriteU32((c.SP + 0x20u), c.S0);
            goto L800271E4;
        }
        mem.WriteU32((c.SP + 0x20u), c.S0);
        c.A0 = 0u | 0x0001u;
        c.V0 = c.S6 << 1;
        c.V0 = c.V0 + c.S6;
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 - c.S6;
        c.V0 = c.V0 << 2;
        c.At = 0x800A0000u;
        c.At = c.At + 0x2784u;
        c.At = c.At + c.V0;
        c.A1 = mem.ReadU32(c.At);
        c.S0 = 0x800A0000u;
        c.S0 = c.S0 + 0x3DA8u;
        c.RA = 0x80026FC4u;
        c.A2 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027214(c, m);
        c.V1 = 0u | 0x0001u;
        if (c.V0 == c.V1) {
            goto L80026FFC;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            c.V0 = 0xFFFFFFFFu;
            goto L800271E8;
        }
        c.V0 = 0xFFFFFFFFu;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x610u;
        c.RA = 0x80026FF4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L800271E8;
        L80026FFC: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S2 = 0u;
            goto L80027024;
        }
        c.S2 = 0u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x630u;
        c.RA = 0x80027024u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L80027024: ;
        c.V0 = 0u | 0x0001u;
        if (c.V0 == 0u) {
            goto L80027190;
        }
        c.S5 = 0x800A0000u;
        c.S5 = c.S5 + 0x21A8u;
        c.S3 = c.S5 + 0x8u;
        c.S1 = 0u;
        c.S4 = c.S5;
        L80027044: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.S0);
        if (c.V0 == 0u) {
            goto L80027190;
        }
        c.V0 = mem.ReadWordLeft(c.V0, (c.S0 + 0x5u));
        c.V0 = mem.ReadWordRight(c.V0, (c.S0 + 0x2u));
        mem.WriteWordLeft((c.SP + 0x1Bu), c.V0);
        mem.WriteWordRight((c.SP + 0x18u), c.V0);
        c.A0 = mem.ReadU32((c.SP + 0x18u));
        c.RA = 0x80027074u;
        c.A1 = c.S4;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdIntToPos_movie(c, m);
        c.V0 = c.S5 + 0x4u;
        c.V0 = c.S1 + c.V0;
        c.V1 = mem.ReadWordLeft(c.V1, (c.S0 + 0xDu));
        c.V1 = mem.ReadWordRight(c.V1, (c.S0 + 0xAu));
        mem.WriteWordLeft((c.V0 + 0x3u), c.V1);
        mem.WriteWordRight(c.V0, c.V1);
        if (c.S2 == 0u) {
            c.V0 = 0u | 0x0001u;
            goto L800270A8;
        }
        c.V0 = 0u | 0x0001u;
        if (c.S2 == c.V0) {
            c.A0 = c.S3;
            goto L800270B8;
        }
        c.A0 = c.S3;
        goto L800270D8;
        L800270A8: ;
        c.V0 = 0x80020000u;
        c.V0 = mem.ReadU16((c.V0 + 0x64Cu));
        mem.WriteU16((c.S5 + 0x8u), (ushort)c.V0);
        goto L800270F4;
        L800270B8: ;
        c.V0 = 0x80020000u;
        c.V0 = (uint)(short)mem.ReadU16((c.V0 + 0x650u));
        c.V1 = 0x80020000u;
        c.V1 = (uint)(sbyte)mem.ReadU8((c.V1 + 0x652u));
        mem.WriteU16((c.S5 + 0x20u), (ushort)c.V0);
        mem.WriteU8((c.S5 + 0x22u), (byte)c.V1);
        goto L800270F4;
        L800270D8: ;
        c.A2 = mem.ReadU8((c.S0 + 0x20u));
        c.RA = 0x800270E4u;
        c.A1 = c.S0 + 0x21u;
        Dispatcher.Call(c, m, 0x80027280u);
        c.V0 = mem.ReadU8((c.S0 + 0x20u));
        c.V0 = c.S3 + c.V0;
        mem.WriteU8(c.V0, (byte)0u);
        L800270F4: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.S4 = c.S4 + 0x18u;
            goto L80027160;
        }
        c.S4 = c.S4 + 0x18u;
        c.At = 0x800A0000u;
        c.At = c.At + 0x21A8u;
        c.At = c.At + c.S1;
        c.A1 = mem.ReadU8(c.At);
        c.At = 0x800A0000u;
        c.At = c.At + 0x21A9u;
        c.At = c.At + c.S1;
        c.A2 = mem.ReadU8(c.At);
        c.At = 0x800A0000u;
        c.At = c.At + 0x21AAu;
        c.At = c.At + c.S1;
        c.A3 = mem.ReadU8(c.At);
        c.At = 0x800A0000u;
        c.At = c.At + 0x21ACu;
        c.At = c.At + c.S1;
        c.V0 = mem.ReadU32(c.At);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x654u;
        mem.WriteU32((c.SP + 0x14u), c.S3);
        c.RA = 0x80027160u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L80027160: ;
        c.S3 = c.S3 + 0x18u;
        c.V0 = mem.ReadU8(c.S0);
        c.S2 = c.S2 + 0x1u;
        c.S0 = c.S0 + c.V0;
        c.V0 = (int)c.S2 < 64 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.S1 = c.S1 + 0x18u;
            goto L80027190;
        }
        c.S1 = c.S1 + 0x18u;
        c.V0 = 0x800A0000u;
        c.V0 = c.V0 + 0x45A8u;
        c.V0 = c.S0 < c.V0 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80027044;
        }
        L80027190: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x16A0u), c.S6);
        c.V0 = (int)c.S2 < 64 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.S2 << 1;
            goto L800271BC;
        }
        c.V0 = c.S2 << 1;
        c.V0 = c.V0 + c.S2;
        c.V0 = c.V0 << 3;
        c.At = 0x800A0000u;
        c.At = c.At + 0x21B0u;
        c.At = c.At + c.V0;
        mem.WriteU8(c.At, (byte)0u);
        L800271BC: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x0001u;
            goto L800271E8;
        }
        c.V0 = 0u | 0x0001u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x670u;
        c.RA = 0x800271E4u;
        c.A1 = c.S2;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L800271E4: ;
        c.V0 = 0u | 0x0001u;
        L800271E8: ;
        c.RA = mem.ReadU32((c.SP + 0x3Cu));
        c.S6 = mem.ReadU32((c.SP + 0x38u));
        c.S5 = mem.ReadU32((c.SP + 0x34u));
        c.S4 = mem.ReadU32((c.SP + 0x30u));
        c.S3 = mem.ReadU32((c.SP + 0x2Cu));
        c.S2 = mem.ReadU32((c.SP + 0x28u));
        c.S1 = mem.ReadU32((c.SP + 0x24u));
        c.S0 = mem.ReadU32((c.SP + 0x20u));
        c.SP = c.SP + 0x40u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027214(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.S1 = c.A0;
        c.A0 = c.A1;
        c.A1 = c.SP + 0x10u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        mem.WriteU32((c.SP + 0x20u), c.RA);
        c.RA = 0x80027238u;
        c.S0 = c.A2;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdIntToPos_movie(c, m);
        c.A0 = 0u | 0x0002u;
        c.A1 = c.SP + 0x10u;
        c.RA = 0x80027248u;
        c.A2 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027490(c, m);
        c.A0 = c.S1;
        c.A1 = c.S0;
        c.RA = 0x80027258u;
        c.A2 = 0u | 0x0080u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027914(c, m);
        c.A0 = 0u;
        c.RA = 0x80027264u;
        c.A1 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800278F4(c, m);
        c.V0 = c.V0 < 0x00000001u ? 1u : 0u;
        c.RA = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027280_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x8u;
        if (c.A2 == 0u) {
            c.V1 = c.A2 - 0x1u;
            goto L800272A8;
        }
        c.V1 = c.A2 - 0x1u;
        c.A2 = 0xFFFFFFFFu;
        L80027290: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU8(c.A0, (byte)c.V0);
        if (c.V1 != c.A2) {
            c.A0 = c.A0 + 0x1u;
            goto L80027290;
        }
        c.A0 = c.A0 + 0x1u;
        L800272A8: ;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800272B4(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t800272B8 = c.T2;
        c.T1 = 0x00000017u;
        Dispatcher.Call(c, m, _t800272B8);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800272C4_movie(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t800272C8 = c.T2;
        c.T1 = 0x00000018u;
        Dispatcher.Call(c, m, _t800272C8);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800272D0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x1608u));
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800272E4(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15F7u));
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdReset_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = c.A0;
        c.V0 = 0u | 0x0002u;
        if (c.S0 != c.V0) {
            mem.WriteU32((c.SP + 0x14u), c.RA);
            goto L8002731C;
        }
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.RA = 0x80027314u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028D8C(c, m);
        c.V0 = 0u | 0x0001u;
        goto L8002734C;
        L8002731C: ;
        c.RA = 0x80027324u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028DFC(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0u;
            goto L8002734C;
        }
        c.V0 = 0u;
        c.V0 = 0u | 0x0001u;
        if (c.S0 != c.V0) {
            goto L8002734C;
        }
        c.RA = 0x80027340u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CD_initvol_movie(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0u;
            goto L8002734C;
        }
        c.V0 = 0u;
        c.V0 = 0u | 0x0001u;
        L8002734C: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdFlush_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x80027370u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028BB0(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdSetDebug_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x160Cu), c.A0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdComstr_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A0 = c.A0 & 0x00FFu;
        c.V0 = c.A0 < 0x0000001Cu ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.A0 << 2;
            goto L800273C0;
        }
        c.V0 = c.A0 << 2;
        c.At = 0x80040000u;
        c.At = c.At - 0x15F4u;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        goto L800273C8;
        L800273C0: ;
        c.V0 = 0x80020000u;
        c.V0 = c.V0 + 0x690u;
        L800273C8: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdIntstr_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A0 = c.A0 & 0x00FFu;
        c.V0 = c.A0 < 0x00000007u ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.A0 << 2;
            goto L800273F8;
        }
        c.V0 = c.A0 << 2;
        c.At = 0x80040000u;
        c.At = c.At - 0x1574u;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        goto L80027400;
        L800273F8: ;
        c.V0 = 0x80020000u;
        c.V0 = c.V0 + 0x690u;
        L80027400: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027408(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x80027418u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002805C(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027428(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x80027438u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800282E0(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027448(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1618u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.A0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027460(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1614u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1614u), c.A0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027478(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1610u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1610u), c.A0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027490(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x38u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A1;
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        c.S3 = c.A2;
        mem.WriteU32((c.SP + 0x20u), c.S4);
        c.S4 = c.A0;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0u | 0x0003u;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = c.S4 & 0x00FFu;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x1698u;
        mem.WriteU32((c.SP + 0x24u), c.S5);
        c.S5 = 0x80040000u;
        c.S5 = mem.ReadU32((c.S5 - 0x1618u));
        c.V0 = c.S2 << 2;
        mem.WriteU32((c.SP + 0x28u), c.S6);
        c.S6 = c.V0 + c.V1;
        mem.WriteU32((c.SP + 0x2Cu), c.S7);
        c.S7 = 0u;
        mem.WriteU32((c.SP + 0x30u), c.RA);
        c.V0 = 0u | 0x0010u;
        L800274EC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.S2 != c.V0) {
            c.V0 = 0u | 0x0001u;
            goto L8002751C;
        }
        c.V0 = 0u | 0x0001u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x1608u));
        c.V0 = c.V0 & 0x0020u;
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x0001u;
            goto L8002751C;
        }
        c.V0 = 0u | 0x0001u;
        c.RA = 0x80027514u;
        c.S0 = c.S0 - 0x1u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028AA0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L80027590;
        L8002751C: ;
        if (c.S2 == c.V0) {
            c.A0 = c.S4 & 0x00FFu;
            goto L80027570;
        }
        c.A0 = c.S4 & 0x00FFu;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), 0u);
        c.RA = 0x80027534u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028AA0(c, m);
        if (c.S1 == 0u) {
            goto L80027564;
        }
        c.V0 = mem.ReadU32(c.S6);
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0002u;
            goto L80027564;
        }
        c.A0 = 0u | 0x0002u;
        c.A1 = c.S1;
        c.A2 = c.S3;
        c.RA = 0x8002755Cu;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 != 0u) {
            goto L80027588;
        }
        L80027564: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.S5);
        c.A0 = c.S4 & 0x00FFu;
        L80027570: ;
        c.A1 = c.S1;
        c.A2 = c.S3;
        c.RA = 0x80027580u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 == 0u) {
            c.V0 = c.S7 + 0x1u;
            goto L800275A8;
        }
        c.V0 = c.S7 + 0x1u;
        L80027588: ;
        c.S0 = c.S0 - 0x1u;
        c.V0 = 0xFFFFFFFFu;
        L80027590: ;
        if (c.S0 != c.V0) {
            c.V0 = 0u | 0x0010u;
            goto L800274EC;
        }
        c.V0 = 0u | 0x0010u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.S5);
        c.S7 = 0xFFFFFFFFu;
        c.V0 = c.S7 + 0x1u;
        L800275A8: ;
        c.RA = mem.ReadU32((c.SP + 0x30u));
        c.S7 = mem.ReadU32((c.SP + 0x2Cu));
        c.S6 = mem.ReadU32((c.SP + 0x28u));
        c.S5 = mem.ReadU32((c.SP + 0x24u));
        c.S4 = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x38u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800275D8(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x30u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A1;
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        c.S3 = c.A0;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0u | 0x0003u;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = c.S3 & 0x00FFu;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x1698u;
        mem.WriteU32((c.SP + 0x20u), c.S4);
        c.S4 = 0x80040000u;
        c.S4 = mem.ReadU32((c.S4 - 0x1618u));
        c.V0 = c.S2 << 2;
        mem.WriteU32((c.SP + 0x24u), c.S5);
        c.S5 = c.V0 + c.V1;
        mem.WriteU32((c.SP + 0x28u), c.S6);
        c.S6 = 0u;
        mem.WriteU32((c.SP + 0x2Cu), c.RA);
        c.V0 = 0u | 0x0010u;
        L8002762C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.S2 != c.V0) {
            c.V0 = 0u | 0x0001u;
            goto L8002765C;
        }
        c.V0 = 0u | 0x0001u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x1608u));
        c.V0 = c.V0 & 0x0020u;
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x0001u;
            goto L8002765C;
        }
        c.V0 = 0u | 0x0001u;
        c.RA = 0x80027654u;
        c.S0 = c.S0 - 0x1u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028AA0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L800276D0;
        L8002765C: ;
        if (c.S2 == c.V0) {
            c.A0 = c.S3 & 0x00FFu;
            goto L800276B0;
        }
        c.A0 = c.S3 & 0x00FFu;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), 0u);
        c.RA = 0x80027674u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028AA0(c, m);
        if (c.S1 == 0u) {
            goto L800276A4;
        }
        c.V0 = mem.ReadU32(c.S5);
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0002u;
            goto L800276A4;
        }
        c.A0 = 0u | 0x0002u;
        c.A1 = c.S1;
        c.A2 = 0u;
        c.RA = 0x8002769Cu;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 != 0u) {
            goto L800276C8;
        }
        L800276A4: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.S4);
        c.A0 = c.S3 & 0x00FFu;
        L800276B0: ;
        c.A1 = c.S1;
        c.A2 = 0u;
        c.RA = 0x800276C0u;
        c.A3 = 0u | 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 == 0u) {
            c.V0 = c.S6 + 0x1u;
            goto L800276E8;
        }
        c.V0 = c.S6 + 0x1u;
        L800276C8: ;
        c.S0 = c.S0 - 0x1u;
        c.V0 = 0xFFFFFFFFu;
        L800276D0: ;
        if (c.S0 != c.V0) {
            c.V0 = 0u | 0x0010u;
            goto L8002762C;
        }
        c.V0 = 0u | 0x0010u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.S4);
        c.S6 = 0xFFFFFFFFu;
        c.V0 = c.S6 + 0x1u;
        L800276E8: ;
        c.RA = mem.ReadU32((c.SP + 0x2Cu));
        c.S6 = mem.ReadU32((c.SP + 0x28u));
        c.S5 = mem.ReadU32((c.SP + 0x24u));
        c.S4 = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x30u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027714(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x30u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A1;
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        c.S3 = c.A2;
        mem.WriteU32((c.SP + 0x20u), c.S4);
        c.S4 = c.A0;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0u | 0x0003u;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = c.S4 & 0x00FFu;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x1698u;
        mem.WriteU32((c.SP + 0x24u), c.S5);
        c.S5 = 0x80040000u;
        c.S5 = mem.ReadU32((c.S5 - 0x1618u));
        c.V0 = c.S2 << 2;
        mem.WriteU32((c.SP + 0x28u), c.S6);
        c.S6 = c.V0 + c.V1;
        mem.WriteU32((c.SP + 0x2Cu), c.RA);
        L80027764: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0u | 0x0010u;
        if (c.S2 != c.V0) {
            c.V0 = 0u | 0x0001u;
            goto L80027798;
        }
        c.V0 = 0u | 0x0001u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x1608u));
        c.V0 = c.V0 & 0x0020u;
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x0001u;
            goto L80027798;
        }
        c.V0 = 0u | 0x0001u;
        c.RA = 0x80027790u;
        c.S0 = c.S0 - 0x1u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028AA0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L8002780C;
        L80027798: ;
        if (c.S2 == c.V0) {
            c.A0 = c.S4 & 0x00FFu;
            goto L800277EC;
        }
        c.A0 = c.S4 & 0x00FFu;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), 0u);
        c.RA = 0x800277B0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028AA0(c, m);
        if (c.S1 == 0u) {
            goto L800277E0;
        }
        c.V0 = mem.ReadU32(c.S6);
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0002u;
            goto L800277E0;
        }
        c.A0 = 0u | 0x0002u;
        c.A1 = c.S1;
        c.A2 = c.S3;
        c.RA = 0x800277D8u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 != 0u) {
            goto L80027804;
        }
        L800277E0: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.S5);
        c.A0 = c.S4 & 0x00FFu;
        L800277EC: ;
        c.A1 = c.S1;
        c.A2 = c.S3;
        c.RA = 0x800277FCu;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 == 0u) {
            c.V0 = 0u;
            goto L8002781C;
        }
        c.V0 = 0u;
        L80027804: ;
        c.S0 = c.S0 - 0x1u;
        c.V0 = 0xFFFFFFFFu;
        L8002780C: ;
        if (c.S0 != c.V0) {
            goto L80027764;
        }
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.S5);
        L8002781C: ;
        if (c.V0 != 0u) {
            c.A0 = 0u;
            goto L80027838;
        }
        c.A0 = 0u;
        c.RA = 0x8002782Cu;
        c.A1 = c.S3;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002805C(c, m);
        c.V0 = c.V0 ^ 0x0002u;
        c.V0 = c.V0 < 0x00000001u ? 1u : 0u;
        goto L8002783C;
        L80027838: ;
        c.V0 = 0u;
        L8002783C: ;
        c.RA = mem.ReadU32((c.SP + 0x2Cu));
        c.S6 = mem.ReadU32((c.SP + 0x28u));
        c.S5 = mem.ReadU32((c.SP + 0x24u));
        c.S4 = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x30u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdMix_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x80027878u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CD_vol_movie(c, m);
        c.V0 = 0u | 0x0001u;
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdGetSector_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x8002789Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800299A4(c, m);
        c.V0 = c.V0 < 0x00000001u ? 1u : 0u;
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdDataCallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.A1 = c.A0;
        c.RA = 0x800278C4u;
        c.A0 = 0u | 0x0003u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DMACallback_movie(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdDataSync_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x800278E4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029838(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800278F4(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x80027904u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029580(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027914(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = c.A1;
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        c.S3 = c.A2;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0u | 0x0003u;
        mem.WriteU32((c.SP + 0x20u), c.S4);
        c.S4 = 0xFFFFFFFFu;
        mem.WriteU32((c.SP + 0x24u), c.RA);
        c.A0 = c.S2;
        L80027948: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A1 = c.S1;
        c.RA = 0x80027954u;
        c.A2 = c.S3;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029488(c, m);
        if (c.V0 != 0u) {
            c.S0 = c.S0 - 0x1u;
            goto L80027964;
        }
        c.S0 = c.S0 - 0x1u;
        c.V0 = 0u | 0x0001u;
        goto L80027970;
        L80027964: ;
        if (c.S0 != c.S4) {
            c.A0 = c.S2;
            goto L80027948;
        }
        c.A0 = c.S2;
        c.V0 = 0u;
        L80027970: ;
        c.RA = mem.ReadU32((c.SP + 0x24u));
        c.S4 = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CdIntToPos_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x1B4E0000u;
        c.V1 = c.V1 | 0x81B5u;
        c.A0 = c.A0 + 0x96u;
        { var _r = (long)(int)c.A0 * (int)c.V1; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.V0 = c.A1;
        c.A3 = 0x66660000u;
        c.A3 = c.A3 | 0x6667u;
        c.V1 = (uint)((int)c.A0 >> 31);
        c.A2 = c.HI;
        c.A2 = (uint)((int)c.A2 >> 3);
        c.A2 = c.A2 - c.V1;
        c.A1 = c.A2 << 2;
        c.A1 = c.A1 + c.A2;
        c.V1 = c.A1 << 4;
        c.V1 = c.V1 - c.A1;
        c.A0 = c.A0 - c.V1;
        { var _r = (long)(int)c.A0 * (int)c.A3; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.T0 = c.HI;
        c.V1 = 0x88880000u;
        c.V1 = c.V1 | 0x8889u;
        { var _r = (long)(int)c.A2 * (int)c.V1; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.V1 = (uint)((int)c.A2 >> 31);
        c.T1 = c.HI;
        c.T1 = c.T1 + c.A2;
        c.T1 = (uint)((int)c.T1 >> 5);
        c.T1 = c.T1 - c.V1;
        c.V1 = c.T1 << 4;
        c.V1 = c.V1 - c.T1;
        c.V1 = c.V1 << 2;
        c.A2 = c.A2 - c.V1;
        { var _r = (long)(int)c.A2 * (int)c.A3; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.T0 = (uint)((int)c.T0 >> 2);
        c.V1 = (uint)((int)c.A0 >> 31);
        c.T0 = c.T0 - c.V1;
        c.V1 = c.T0 << 2;
        c.V1 = c.V1 + c.T0;
        c.V1 = c.V1 << 1;
        c.A1 = c.HI;
        c.A0 = c.A0 - c.V1;
        c.V1 = (uint)((int)c.A2 >> 31);
        { var _r = (long)(int)c.T1 * (int)c.A3; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.A3 = c.T0 << 4;
        c.A3 = c.A3 + c.A0;
        c.A1 = (uint)((int)c.A1 >> 2);
        c.A1 = c.A1 - c.V1;
        c.A0 = c.A1 << 4;
        c.V1 = c.A1 << 2;
        c.V1 = c.V1 + c.A1;
        c.V1 = c.V1 << 1;
        c.A2 = c.A2 - c.V1;
        c.A0 = c.A0 + c.A2;
        mem.WriteU8((c.V0 + 0x1u), (byte)c.A0);
        c.A0 = (uint)((int)c.T1 >> 31);
        mem.WriteU8((c.V0 + 0x2u), (byte)c.A3);
        c.V1 = c.HI;
        c.V1 = (uint)((int)c.V1 >> 2);
        c.V1 = c.V1 - c.A0;
        c.A1 = c.V1 << 4;
        c.A0 = c.V1 << 2;
        c.A0 = c.A0 + c.V1;
        c.A0 = c.A0 << 1;
        c.T1 = c.T1 - c.A0;
        c.A1 = c.A1 + c.T1;
        mem.WriteU8(c.V0, (byte)c.A1);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027A98(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = mem.ReadU8(c.A0);
        c.A2 = mem.ReadU8((c.A0 + 0x1u));
        c.A1 = c.V1 >> 4;
        c.V0 = c.A1 << 2;
        c.V0 = c.V0 + c.A1;
        c.V0 = c.V0 << 1;
        c.V1 = c.V1 & 0x000Fu;
        c.V0 = c.V0 + c.V1;
        c.A1 = c.V0 << 4;
        c.A1 = c.A1 - c.V0;
        c.A1 = c.A1 << 2;
        c.V1 = c.A2 >> 4;
        c.V0 = c.V1 << 2;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 << 1;
        c.A2 = c.A2 & 0x000Fu;
        c.V0 = c.V0 + c.A2;
        c.A1 = c.A1 + c.V0;
        c.V1 = c.A1 << 2;
        c.V1 = c.V1 + c.A1;
        c.V0 = c.V1 << 4;
        c.A1 = mem.ReadU8((c.A0 + 0x2u));
        c.V0 = c.V0 - c.V1;
        c.A0 = c.A1 >> 4;
        c.V1 = c.A0 << 2;
        c.V1 = c.V1 + c.A0;
        c.V1 = c.V1 << 1;
        c.A1 = c.A1 & 0x000Fu;
        c.V1 = c.V1 + c.A1;
        c.V0 = c.V0 + c.V1;
        c.V0 = c.V0 - 0x96u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80027B18(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0001u;
        mem.WriteU32((c.SP + 0x24u), c.RA);
        mem.WriteU32((c.SP + 0x20u), c.S0);
        mem.WriteU8(c.V1, (byte)c.V0);
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x1348u));
        c.V0 = mem.ReadU8(c.A0);
        c.V0 = c.V0 & 0x0007u;
        mem.WriteU8((c.SP + 0x10u), (byte)c.V0);
        c.V0 = mem.ReadU8((c.SP + 0x10u));
        if (c.V0 != 0u) {
            c.S0 = 0u;
            goto L80027B78;
        }
        c.S0 = 0u;
        c.V0 = 0u;
        goto L80028048;
        L80027B68: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A0);
        c.V0 = c.V0 & 0x0007u;
        mem.WriteU8((c.SP + 0x10u), (byte)c.V0);
        L80027B78: ;
        c.V0 = mem.ReadU8(c.A0);
        c.V1 = mem.ReadU8((c.SP + 0x10u));
        c.V0 = c.V0 & 0x0007u;
        if (c.V1 != c.V0) {
            c.V1 = c.SP + 0x18u;
            goto L80027B68;
        }
        c.V1 = c.SP + 0x18u;
        c.A0 = 0u;
        L80027B90: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 & 0x0020u;
        if (c.V0 == 0u) {
            c.V0 = (int)c.A0 < 8 ? 1u : 0u;
            goto L80027BD8;
        }
        c.V0 = (int)c.A0 < 8 ? 1u : 0u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1350u));
        c.V0 = mem.ReadU8(c.V0);
        c.A0 = c.A0 + 0x1u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V0 = (int)c.A0 < 8 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V1 = c.V1 + 0x1u;
            goto L80027B90;
        }
        c.V1 = c.V1 + 0x1u;
        c.V0 = (int)c.A0 < 8 ? 1u : 0u;
        L80027BD8: ;
        if (c.V0 == 0u) {
            c.V0 = c.SP + 0x18u;
            goto L80027BF8;
        }
        c.V0 = c.SP + 0x18u;
        c.V1 = c.A0 + c.V0;
        L80027BE4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU8(c.V1, (byte)0u);
        c.A0 = c.A0 + 0x1u;
        c.V0 = (int)c.A0 < 8 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V1 = c.V1 + 0x1u;
            goto L80027BE4;
        }
        c.V1 = c.V1 + 0x1u;
        L80027BF8: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0001u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        c.V1 = 0u | 0x0007u;
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x134Cu));
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V0 = mem.ReadU8((c.SP + 0x10u));
        c.V1 = 0u | 0x0003u;
        c.V0 = c.V0 & 0x00FFu;
        if (c.V0 != c.V1) {
            goto L80027C68;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15F7u));
        c.V0 = c.V0 << 2;
        c.At = 0x80040000u;
        c.At = c.At - 0x1454u;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        if (c.V0 == 0u) {
            goto L80027CCC;
        }
        L80027C68: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1608u));
        c.V0 = c.V0 & 0x0010u;
        if (c.V0 != 0u) {
            goto L80027CAC;
        }
        c.V0 = mem.ReadU8((c.SP + 0x18u));
        c.V0 = c.V0 & 0x0010u;
        if (c.V0 == 0u) {
            goto L80027CAC;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1600u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1600u), c.V0);
        L80027CAC: ;
        c.V0 = mem.ReadU8((c.SP + 0x18u));
        c.V1 = mem.ReadU8((c.SP + 0x19u));
        c.V0 = c.V0 & 0x00FFu;
        c.S0 = c.V0 & 0x001Du;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1608u), c.V0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1604u), c.V1);
        L80027CCC: ;
        c.V0 = mem.ReadU8((c.SP + 0x10u));
        c.V1 = 0u | 0x0005u;
        c.V0 = c.V0 & 0x00FFu;
        if (c.V0 != c.V1) {
            goto L80027D40;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x800u;
        c.RA = 0x80027CF0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            goto L80027D40;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15F7u));
        c.A2 = 0x80040000u;
        c.A2 = mem.ReadU32((c.A2 - 0x1608u));
        c.A3 = 0x80040000u;
        c.A3 = mem.ReadU32((c.A3 - 0x1604u));
        c.V0 = c.V0 << 2;
        c.At = 0x80040000u;
        c.At = c.At - 0x15F4u;
        c.At = c.At + c.V0;
        c.A1 = mem.ReadU32(c.At);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x80Cu;
        c.RA = 0x80027D40u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L80027D40: ;
        c.V0 = mem.ReadU8((c.SP + 0x10u));
        c.V1 = c.V0 - 0x1u;
        c.V0 = c.V1 < 0x00000005u ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.V1 << 2;
            goto L80028020;
        }
        c.V0 = c.V1 << 2;
        c.At = 0x80020000u;
        c.At = c.At + 0x848u;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        switch (c.V0)
        {
            case 0x80027EC4u: goto L80027EC4;
            case 0x80027E78u: goto L80027E78;
            case 0x80027D74u: goto L80027D74;
            case 0x80027F10u: goto L80027F10;
            case 0x80027F98u: goto L80027F98;
            default: Dispatcher.Call(c, m, c.V0); return;
        }
        L80027D74: ;
        if (c.S0 == 0u) {
            c.V0 = 0u | 0x0005u;
            goto L80027DC0;
        }
        c.V0 = 0u | 0x0005u;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x133Cu;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x800A0000u;
        c.V1 = c.V1 + 0x45A8u;
        if (c.V1 == 0u) {
            c.A1 = c.SP + 0x18u;
            goto L80027EBC;
        }
        c.A1 = c.SP + 0x18u;
        c.A0 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80027DA0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.A0 = c.A0 - 0x1u;
        mem.WriteU8(c.V1, (byte)c.V0);
        if (c.A0 != c.A2) {
            c.V1 = c.V1 + 0x1u;
            goto L80027DA0;
        }
        c.V1 = c.V1 + 0x1u;
        c.V0 = 0u | 0x0002u;
        goto L80028048;
        L80027DC0: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15F7u));
        c.V0 = c.V0 << 2;
        c.At = 0x80040000u;
        c.At = c.At - 0x1554u;
        c.At = c.At + c.V0;
        c.V0 = mem.ReadU32(c.At);
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0003u;
            goto L80027E30;
        }
        c.V0 = 0u | 0x0003u;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x133Cu;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x800A0000u;
        c.V1 = c.V1 + 0x45A8u;
        if (c.V1 == 0u) {
            c.A1 = c.SP + 0x18u;
            goto L80027E28;
        }
        c.A1 = c.SP + 0x18u;
        c.A0 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80027E10: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.A0 = c.A0 - 0x1u;
        mem.WriteU8(c.V1, (byte)c.V0);
        if (c.A0 != c.A2) {
            c.V1 = c.V1 + 0x1u;
            goto L80027E10;
        }
        c.V1 = c.V1 + 0x1u;
        L80027E28: ;
        c.V0 = 0u | 0x0001u;
        goto L80028048;
        L80027E30: ;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x133Cu;
        c.V0 = 0u | 0x0002u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x800A0000u;
        c.V1 = c.V1 + 0x45A8u;
        if (c.V1 == 0u) {
            c.A1 = c.SP + 0x18u;
            goto L80027EBC;
        }
        c.A1 = c.SP + 0x18u;
        c.A0 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80027E58: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.A0 = c.A0 - 0x1u;
        mem.WriteU8(c.V1, (byte)c.V0);
        if (c.A0 != c.A2) {
            c.V1 = c.V1 + 0x1u;
            goto L80027E58;
        }
        c.V1 = c.V1 + 0x1u;
        c.V0 = 0u | 0x0002u;
        goto L80028048;
        L80027E78: ;
        if (c.S0 == 0u) {
            c.V0 = 0u | 0x0002u;
            goto L80027E84;
        }
        c.V0 = 0u | 0x0002u;
        c.V0 = 0u | 0x0005u;
        L80027E84: ;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Cu), (byte)c.V0);
        c.V1 = 0x800A0000u;
        c.V1 = c.V1 + 0x45A8u;
        if (c.V1 == 0u) {
            c.A1 = c.SP + 0x18u;
            goto L80027EBC;
        }
        c.A1 = c.SP + 0x18u;
        c.A0 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80027EA4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.A0 = c.A0 - 0x1u;
        mem.WriteU8(c.V1, (byte)c.V0);
        if (c.A0 != c.A2) {
            c.V1 = c.V1 + 0x1u;
            goto L80027EA4;
        }
        c.V1 = c.V1 + 0x1u;
        L80027EBC: ;
        c.V0 = 0u | 0x0002u;
        goto L80028048;
        L80027EC4: ;
        if (c.S0 == 0u) {
            c.V0 = 0u | 0x0001u;
            goto L80027ED0;
        }
        c.V0 = 0u | 0x0001u;
        c.V0 = 0u | 0x0005u;
        L80027ED0: ;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Bu), (byte)c.V0);
        c.V1 = 0x800A0000u;
        c.V1 = c.V1 + 0x45B0u;
        if (c.V1 == 0u) {
            c.A1 = c.SP + 0x18u;
            goto L80027F90;
        }
        c.A1 = c.SP + 0x18u;
        c.A0 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80027EF0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.A0 = c.A0 - 0x1u;
        mem.WriteU8(c.V1, (byte)c.V0);
        if (c.A0 != c.A2) {
            c.V1 = c.V1 + 0x1u;
            goto L80027EF0;
        }
        c.V1 = c.V1 + 0x1u;
        c.V0 = 0u | 0x0004u;
        goto L80028048;
        L80027F10: ;
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 + 0x45B8u;
        c.A1 = c.SP + 0x18u;
        c.V0 = 0u | 0x0004u;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Au), (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU8((c.V1 - 0x133Au));
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x133Bu;
        mem.WriteU8(c.V0, (byte)c.V1);
        if (c.A0 == 0u) {
            c.V1 = 0u | 0x0007u;
            goto L80027F60;
        }
        c.V1 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80027F48: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU8(c.A0, (byte)c.V0);
        if (c.V1 != c.A2) {
            c.A0 = c.A0 + 0x1u;
            goto L80027F48;
        }
        c.A0 = c.A0 + 0x1u;
        L80027F60: ;
        c.V1 = 0x800A0000u;
        c.V1 = c.V1 + 0x45B0u;
        if (c.V1 == 0u) {
            c.A1 = c.SP + 0x18u;
            goto L80027F90;
        }
        c.A1 = c.SP + 0x18u;
        c.A0 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80027F78: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.A0 = c.A0 - 0x1u;
        mem.WriteU8(c.V1, (byte)c.V0);
        if (c.A0 != c.A2) {
            c.V1 = c.V1 + 0x1u;
            goto L80027F78;
        }
        c.V1 = c.V1 + 0x1u;
        L80027F90: ;
        c.V0 = 0u | 0x0004u;
        goto L80028048;
        L80027F98: ;
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 + 0x45A8u;
        c.A1 = c.SP + 0x18u;
        c.V0 = 0u | 0x0005u;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Bu), (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU8((c.V1 - 0x133Bu));
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x133Cu;
        mem.WriteU8(c.V0, (byte)c.V1);
        if (c.A0 == 0u) {
            c.V1 = 0u | 0x0007u;
            goto L80027FE8;
        }
        c.V1 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80027FD0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU8(c.A0, (byte)c.V0);
        if (c.V1 != c.A2) {
            c.A0 = c.A0 + 0x1u;
            goto L80027FD0;
        }
        c.A0 = c.A0 + 0x1u;
        L80027FE8: ;
        c.V1 = 0x800A0000u;
        c.V1 = c.V1 + 0x45B0u;
        if (c.V1 == 0u) {
            c.A1 = c.SP + 0x18u;
            goto L80028018;
        }
        c.A1 = c.SP + 0x18u;
        c.A0 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80028000: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.A0 = c.A0 - 0x1u;
        mem.WriteU8(c.V1, (byte)c.V0);
        if (c.A0 != c.A2) {
            c.V1 = c.V1 + 0x1u;
            goto L80028000;
        }
        c.V1 = c.V1 + 0x1u;
        L80028018: ;
        c.V0 = 0u | 0x0006u;
        goto L80028048;
        L80028020: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x828u;
        c.RA = 0x80028030u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A1 = mem.ReadU8((c.SP + 0x10u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x83Cu;
        c.RA = 0x80028044u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0xFFFFFFFFu;
        L80028048: ;
        c.RA = mem.ReadU32((c.SP + 0x24u));
        c.S0 = mem.ReadU32((c.SP + 0x20u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002805C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x38u;
        mem.WriteU32((c.SP + 0x2Cu), c.S5);
        c.S5 = c.A0;
        mem.WriteU32((c.SP + 0x30u), c.S6);
        c.S6 = c.A1;
        c.A0 = 0xFFFFFFFFu;
        mem.WriteU32((c.SP + 0x34u), c.RA);
        mem.WriteU32((c.SP + 0x28u), c.S4);
        mem.WriteU32((c.SP + 0x24u), c.S3);
        mem.WriteU32((c.SP + 0x20u), c.S2);
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.RA = 0x80028090u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.S3 = 0x80040000u;
        c.S3 = c.S3 - 0x1574u;
        c.S2 = 0x80040000u;
        c.S2 = c.S2 - 0x133Cu;
        c.S4 = c.S2 + 0x1u;
        c.V0 = c.V0 + 0x1E0u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C0u), c.V0);
        c.V0 = 0x80020000u;
        c.V0 = c.V0 + 0x85Cu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C8u), c.V0);
        L800280C8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x800280D0u;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C0u));
        c.V1 = (int)c.V1 < (int)c.V0 ? 1u : 0u;
        if (c.V1 != 0u) {
            goto L80028110;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C4u));
        c.V0 = c.V1 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), c.V0);
        c.V0 = 0x001E0000u;
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80028188;
        }
        L80028110: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7D4u;
        c.RA = 0x80028120u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A0 = mem.ReadU8(c.S2);
        c.V0 = mem.ReadU8((c.S2 + 0x1u));
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x45C8u));
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 + c.S3;
        c.A0 = c.A0 << 2;
        c.V1 = mem.ReadU32(c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15F7u));
        c.A0 = c.A0 + c.S3;
        c.V0 = c.V0 << 2;
        mem.WriteU32((c.SP + 0x10u), c.V1);
        c.At = 0x80040000u;
        c.At = c.At - 0x15F4u;
        c.At = c.At + c.V0;
        c.A2 = mem.ReadU32(c.At);
        c.A3 = mem.ReadU32(c.A0);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7E4u;
        c.RA = 0x80028178u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.RA = 0x80028180u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028BB0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L8002818C;
        L80028188: ;
        c.V0 = 0u;
        L8002818C: ;
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L800282B4;
        }
        c.V0 = 0xFFFFFFFFu;
        c.RA = 0x8002819Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CheckCallback_movie(c, m);
        if (c.V0 == 0u) {
            goto L8002824C;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        c.V0 = mem.ReadU8(c.V0);
        c.S1 = c.V0 & 0x0003u;
        L800281BC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x800281C4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027B18(c, m);
        c.S0 = c.V0;
        if (c.S0 == 0u) {
            c.V0 = c.S0 & 0x0004u;
            goto L8002823C;
        }
        c.V0 = c.S0 & 0x0004u;
        if (c.V0 == 0u) {
            c.V0 = c.S0 & 0x0002u;
            goto L80028204;
        }
        c.V0 = c.S0 & 0x0002u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1614u));
        if (c.V0 == 0u) {
            goto L80028200;
        }
        c.A0 = mem.ReadU8(c.S4);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45B0u;
        c.RA = 0x80028200u;
        Dispatcher.Call(c, m, c.V0);
        L80028200: ;
        c.V0 = c.S0 & 0x0002u;
        L80028204: ;
        if (c.V0 == 0u) {
            goto L800281BC;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1618u));
        if (c.V0 == 0u) {
            goto L800281BC;
        }
        c.A0 = mem.ReadU8(c.S2);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45A8u;
        c.RA = 0x80028234u;
        Dispatcher.Call(c, m, c.V0);
        goto L800281BC;
        L8002823C: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)c.S1);
        L8002824C: ;
        c.V0 = mem.ReadU8(c.S2);
        c.A2 = c.V0 & 0x00FFu;
        c.V0 = 0u | 0x0002u;
        if (c.A2 == c.V0) {
            c.V0 = 0u | 0x0005u;
            goto L8002826C;
        }
        c.V0 = 0u | 0x0005u;
        if (c.A2 != c.V0) {
            goto L800282AC;
        }
        L8002826C: ;
        c.V0 = 0u | 0x0002u;
        mem.WriteU8(c.S2, (byte)c.V0);
        c.A1 = c.S6;
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 + 0x45A8u;
        if (c.A1 == 0u) {
            c.V1 = 0u | 0x0007u;
            goto L800282A4;
        }
        c.V1 = 0u | 0x0007u;
        c.A3 = 0xFFFFFFFFu;
        L8002828C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A0);
        c.A0 = c.A0 + 0x1u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU8(c.A1, (byte)c.V0);
        if (c.V1 != c.A3) {
            c.A1 = c.A1 + 0x1u;
            goto L8002828C;
        }
        c.A1 = c.A1 + 0x1u;
        L800282A4: ;
        c.V0 = c.A2;
        goto L800282B4;
        L800282AC: ;
        if (c.S5 == 0u) {
            c.V0 = 0u;
            goto L800280C8;
        }
        c.V0 = 0u;
        L800282B4: ;
        c.RA = mem.ReadU32((c.SP + 0x34u));
        c.S6 = mem.ReadU32((c.SP + 0x30u));
        c.S5 = mem.ReadU32((c.SP + 0x2Cu));
        c.S4 = mem.ReadU32((c.SP + 0x28u));
        c.S3 = mem.ReadU32((c.SP + 0x24u));
        c.S2 = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x38u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800282E0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x40u;
        mem.WriteU32((c.SP + 0x34u), c.S7);
        c.S7 = c.A0;
        mem.WriteU32((c.SP + 0x28u), c.S4);
        c.S4 = c.A1;
        c.A0 = 0xFFFFFFFFu;
        mem.WriteU32((c.SP + 0x38u), c.RA);
        mem.WriteU32((c.SP + 0x30u), c.S6);
        mem.WriteU32((c.SP + 0x2Cu), c.S5);
        mem.WriteU32((c.SP + 0x24u), c.S3);
        mem.WriteU32((c.SP + 0x20u), c.S2);
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.RA = 0x80028318u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.S5 = 0x80040000u;
        c.S5 = c.S5 - 0x1574u;
        c.S2 = 0x80040000u;
        c.S2 = c.S2 - 0x133Cu;
        c.S6 = c.S2 + 0x1u;
        c.S3 = c.S2 + 0x2u;
        c.V0 = c.V0 + 0x1E0u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C0u), c.V0);
        c.V0 = 0x80020000u;
        c.V0 = c.V0 + 0x864u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C8u), c.V0);
        L80028354: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x8002835Cu;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C0u));
        c.V1 = (int)c.V1 < (int)c.V0 ? 1u : 0u;
        if (c.V1 != 0u) {
            goto L8002839C;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C4u));
        c.V0 = c.V1 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), c.V0);
        c.V0 = 0x001E0000u;
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80028414;
        }
        L8002839C: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7D4u;
        c.RA = 0x800283ACu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A0 = mem.ReadU8(c.S2);
        c.V0 = mem.ReadU8((c.S2 + 0x1u));
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x45C8u));
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 + c.S5;
        c.A0 = c.A0 << 2;
        c.V1 = mem.ReadU32(c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15F7u));
        c.A0 = c.A0 + c.S5;
        c.V0 = c.V0 << 2;
        mem.WriteU32((c.SP + 0x10u), c.V1);
        c.At = 0x80040000u;
        c.At = c.At - 0x15F4u;
        c.At = c.At + c.V0;
        c.A2 = mem.ReadU32(c.At);
        c.A3 = mem.ReadU32(c.A0);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7E4u;
        c.RA = 0x80028404u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.RA = 0x8002840Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028BB0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L80028418;
        L80028414: ;
        c.V0 = 0u;
        L80028418: ;
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L80028580;
        }
        c.V0 = 0xFFFFFFFFu;
        c.RA = 0x80028428u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CheckCallback_movie(c, m);
        if (c.V0 == 0u) {
            goto L800284D8;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        c.V0 = mem.ReadU8(c.V0);
        c.S1 = c.V0 & 0x0003u;
        L80028448: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80028450u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027B18(c, m);
        c.S0 = c.V0;
        if (c.S0 == 0u) {
            c.V0 = c.S0 & 0x0004u;
            goto L800284C8;
        }
        c.V0 = c.S0 & 0x0004u;
        if (c.V0 == 0u) {
            c.V0 = c.S0 & 0x0002u;
            goto L80028490;
        }
        c.V0 = c.S0 & 0x0002u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1614u));
        if (c.V0 == 0u) {
            goto L8002848C;
        }
        c.A0 = mem.ReadU8(c.S6);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45B0u;
        c.RA = 0x8002848Cu;
        Dispatcher.Call(c, m, c.V0);
        L8002848C: ;
        c.V0 = c.S0 & 0x0002u;
        L80028490: ;
        if (c.V0 == 0u) {
            goto L80028448;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1618u));
        if (c.V0 == 0u) {
            goto L80028448;
        }
        c.A0 = mem.ReadU8(c.S2);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45A8u;
        c.RA = 0x800284C0u;
        Dispatcher.Call(c, m, c.V0);
        goto L80028448;
        L800284C8: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)c.S1);
        L800284D8: ;
        c.V0 = mem.ReadU8(c.S3);
        c.A2 = c.V0 & 0x00FFu;
        if (c.A2 == 0u) {
            goto L80028528;
        }
        mem.WriteU8(c.S3, (byte)0u);
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 + 0x45B8u;
        if (c.S4 == 0u) {
            c.A1 = c.S4;
            goto L80028570;
        }
        c.A1 = c.S4;
        c.V1 = 0u | 0x0007u;
        c.A3 = 0xFFFFFFFFu;
        L80028508: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A0);
        c.A0 = c.A0 + 0x1u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU8(c.A1, (byte)c.V0);
        if (c.V1 != c.A3) {
            c.A1 = c.A1 + 0x1u;
            goto L80028508;
        }
        c.A1 = c.A1 + 0x1u;
        c.V0 = c.A2;
        goto L80028580;
        L80028528: ;
        c.V0 = mem.ReadU8((c.S3 - 0x1u));
        c.A2 = c.V0 & 0x00FFu;
        if (c.A2 == 0u) {
            goto L80028578;
        }
        mem.WriteU8((c.S3 - 0x1u), (byte)0u);
        c.A1 = c.S4;
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 + 0x45B0u;
        if (c.A1 == 0u) {
            c.V1 = 0u | 0x0007u;
            goto L80028570;
        }
        c.V1 = 0u | 0x0007u;
        c.A3 = 0xFFFFFFFFu;
        L80028558: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A0);
        c.A0 = c.A0 + 0x1u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU8(c.A1, (byte)c.V0);
        if (c.V1 != c.A3) {
            c.A1 = c.A1 + 0x1u;
            goto L80028558;
        }
        c.A1 = c.A1 + 0x1u;
        L80028570: ;
        c.V0 = c.A2;
        goto L80028580;
        L80028578: ;
        if (c.S7 == 0u) {
            c.V0 = 0u;
            goto L80028354;
        }
        c.V0 = 0u;
        L80028580: ;
        c.RA = mem.ReadU32((c.SP + 0x38u));
        c.S7 = mem.ReadU32((c.SP + 0x34u));
        c.S6 = mem.ReadU32((c.SP + 0x30u));
        c.S5 = mem.ReadU32((c.SP + 0x2Cu));
        c.S4 = mem.ReadU32((c.SP + 0x28u));
        c.S3 = mem.ReadU32((c.SP + 0x24u));
        c.S2 = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x40u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800285B0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        c.SP = c.SP - 0x50u;
        mem.WriteU32((c.SP + 0x3Cu), c.S5);
        c.S5 = c.A1;
        mem.WriteU32((c.SP + 0x44u), c.S7);
        c.S7 = c.A2;
        mem.WriteU32((c.SP + 0x28u), c.S0);
        c.S0 = c.A3;
        mem.WriteU32((c.SP + 0x34u), c.S3);
        c.S3 = c.A0;
        mem.WriteU32((c.SP + 0x48u), c.RA);
        mem.WriteU32((c.SP + 0x40u), c.S6);
        mem.WriteU32((c.SP + 0x38u), c.S4);
        mem.WriteU32((c.SP + 0x30u), c.S2);
        c.V0 = (int)c.V0 < 2 ? 1u : 0u;
        if (c.V0 != 0u) {
            mem.WriteU32((c.SP + 0x2Cu), c.S1);
            goto L80028620;
        }
        mem.WriteU32((c.SP + 0x2Cu), c.S1);
        c.V0 = c.S3 & 0x00FFu;
        c.V0 = c.V0 << 2;
        c.At = 0x80040000u;
        c.At = c.At - 0x15F4u;
        c.At = c.At + c.V0;
        c.A1 = mem.ReadU32(c.At);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x870u;
        c.RA = 0x80028620u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L80028620: ;
        c.V0 = c.S3 & 0x00FFu;
        c.V1 = c.V0 << 2;
        c.At = 0x80040000u;
        c.At = c.At - 0x13D4u;
        c.At = c.At + c.V1;
        c.V0 = mem.ReadU32(c.At);
        if (c.V0 == 0u) {
            c.A0 = 0u;
            goto L80028688;
        }
        c.A0 = 0u;
        if (c.S5 != 0u) {
            goto L80028688;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x160Cu));
        if ((int)c.V0 <= 0) {
            c.V0 = 0xFFFFFFFEu;
            goto L800289E8;
        }
        c.V0 = 0xFFFFFFFEu;
        c.At = 0x80040000u;
        c.At = c.At - 0x15F4u;
        c.At = c.At + c.V1;
        c.A1 = mem.ReadU32(c.At);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x878u;
        c.RA = 0x80028680u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0xFFFFFFFEu;
        goto L800289E8;
        L80028688: ;
        c.RA = 0x80028690u;
        c.A1 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002805C(c, m);
        c.V1 = c.S3 & 0x00FFu;
        c.V0 = 0u | 0x0002u;
        if (c.V1 != c.V0) {
            c.A0 = 0u;
            goto L800286CC;
        }
        c.A0 = 0u;
        c.V1 = c.S5;
        L800286A4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.V1);
        c.At = 0x80040000u;
        c.At = c.At - 0x15FCu;
        c.At = c.At + c.A0;
        mem.WriteU8(c.At, (byte)c.V0);
        c.A0 = c.A0 + 0x1u;
        c.V0 = (int)c.A0 < 4 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V1 = c.V1 + 0x1u;
            goto L800286A4;
        }
        c.V1 = c.V1 + 0x1u;
        L800286CC: ;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x133Cu;
        mem.WriteU8(c.V0, (byte)0u);
        c.V0 = c.S3 & 0x00FFu;
        c.A0 = c.V0 << 2;
        c.At = 0x80040000u;
        c.At = c.At - 0x14D4u;
        c.At = c.At + c.A0;
        c.V0 = mem.ReadU32(c.At);
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x14D4u;
        if (c.V0 == 0u) {
            goto L80028708;
        }
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Bu), (byte)0u);
        L80028708: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)0u);
        c.V0 = c.V1 + 0x100u;
        c.V1 = c.A0 + c.V0;
        c.V0 = mem.ReadU32(c.V1);
        if ((int)c.V0 <= 0) {
            c.A0 = 0u;
            goto L80028760;
        }
        c.A0 = 0u;
        c.A2 = c.V1;
        c.A1 = c.S5;
        L80028738: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x134Cu));
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V0 = mem.ReadU32(c.A2);
        c.A0 = c.A0 + 0x1u;
        c.V0 = (int)c.A0 < (int)c.V0 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80028738;
        }
        L80028760: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1350u));
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x15F7u), (byte)c.S3);
        mem.WriteU8(c.V0, (byte)c.S3);
        if (c.S0 != 0u) {
            c.V0 = 0u;
            goto L800289E8;
        }
        c.V0 = 0u;
        c.RA = 0x80028784u;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V0 = c.V0 + 0x1E0u;
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0x133Cu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C0u), c.V0);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), 0u);
        c.V1 = mem.ReadU8(c.A0);
        c.V0 = 0x80020000u;
        c.V0 = c.V0 + 0x888u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C8u), c.V0);
        if (c.V1 != 0u) {
            goto L80028960;
        }
        c.S4 = 0x80040000u;
        c.S4 = c.S4 - 0x1574u;
        c.S2 = c.A0;
        c.S6 = c.A0 + 0x1u;
        L800287CC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x800287D4u;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C0u));
        c.V1 = (int)c.V1 < (int)c.V0 ? 1u : 0u;
        if (c.V1 != 0u) {
            goto L80028814;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C4u));
        c.V0 = c.V1 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), c.V0);
        c.V0 = 0x001E0000u;
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L8002888C;
        }
        L80028814: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7D4u;
        c.RA = 0x80028824u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A0 = mem.ReadU8(c.S2);
        c.V0 = mem.ReadU8((c.S2 + 0x1u));
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x45C8u));
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 + c.S4;
        c.A0 = c.A0 << 2;
        c.V1 = mem.ReadU32(c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15F7u));
        c.A0 = c.A0 + c.S4;
        c.V0 = c.V0 << 2;
        mem.WriteU32((c.SP + 0x10u), c.V1);
        c.At = 0x80040000u;
        c.At = c.At - 0x15F4u;
        c.At = c.At + c.V0;
        c.A2 = mem.ReadU32(c.At);
        c.A3 = mem.ReadU32(c.A0);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7E4u;
        c.RA = 0x8002887Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.RA = 0x80028884u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028BB0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L80028890;
        L8002888C: ;
        c.V0 = 0u;
        L80028890: ;
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L800289E8;
        }
        c.V0 = 0xFFFFFFFFu;
        c.RA = 0x800288A0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CheckCallback_movie(c, m);
        if (c.V0 == 0u) {
            goto L80028950;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        c.V0 = mem.ReadU8(c.V0);
        c.S1 = c.V0 & 0x0003u;
        L800288C0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x800288C8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027B18(c, m);
        c.S0 = c.V0;
        if (c.S0 == 0u) {
            c.V0 = c.S0 & 0x0004u;
            goto L80028940;
        }
        c.V0 = c.S0 & 0x0004u;
        if (c.V0 == 0u) {
            c.V0 = c.S0 & 0x0002u;
            goto L80028908;
        }
        c.V0 = c.S0 & 0x0002u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1614u));
        if (c.V0 == 0u) {
            goto L80028904;
        }
        c.A0 = mem.ReadU8(c.S6);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45B0u;
        c.RA = 0x80028904u;
        Dispatcher.Call(c, m, c.V0);
        L80028904: ;
        c.V0 = c.S0 & 0x0002u;
        L80028908: ;
        if (c.V0 == 0u) {
            goto L800288C0;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1618u));
        if (c.V0 == 0u) {
            goto L800288C0;
        }
        c.A0 = mem.ReadU8(c.S2);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45A8u;
        c.RA = 0x80028938u;
        Dispatcher.Call(c, m, c.V0);
        goto L800288C0;
        L80028940: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)c.S1);
        L80028950: ;
        c.V0 = mem.ReadU8(c.S2);
        if (c.V0 == 0u) {
            goto L800287CC;
        }
        L80028960: ;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x133Cu;
        c.V0 = mem.ReadU8(c.V0);
        c.V1 = 0u | 0x0002u;
        c.V0 = c.V0 & 0x00FFu;
        if (c.V0 != c.V1) {
            c.A2 = c.S7;
            goto L8002899C;
        }
        c.A2 = c.S7;
        c.V1 = c.S3 & 0x00FFu;
        c.V0 = 0u | 0x000Eu;
        if (c.V1 != c.V0) {
            goto L8002899C;
        }
        c.V0 = mem.ReadU8(c.S5);
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x15F8u), (byte)c.V0);
        L8002899C: ;
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 + 0x45A8u;
        if (c.A2 == 0u) {
            goto L800289CC;
        }
        c.V1 = 0u | 0x0007u;
        c.A1 = 0xFFFFFFFFu;
        L800289B4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A0);
        c.A0 = c.A0 + 0x1u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU8(c.A2, (byte)c.V0);
        if (c.V1 != c.A1) {
            c.A2 = c.A2 + 0x1u;
            goto L800289B4;
        }
        c.A2 = c.A2 + 0x1u;
        L800289CC: ;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x133Cu;
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 ^ 0x0005u;
        c.V0 = c.V0 < 0x00000001u ? 1u : 0u;
        c.V0 = 0u - c.V0;
        L800289E8: ;
        c.RA = mem.ReadU32((c.SP + 0x48u));
        c.S7 = mem.ReadU32((c.SP + 0x44u));
        c.S6 = mem.ReadU32((c.SP + 0x40u));
        c.S5 = mem.ReadU32((c.SP + 0x3Cu));
        c.S4 = mem.ReadU32((c.SP + 0x38u));
        c.S3 = mem.ReadU32((c.SP + 0x34u));
        c.S2 = mem.ReadU32((c.SP + 0x30u));
        c.S1 = mem.ReadU32((c.SP + 0x2Cu));
        c.S0 = mem.ReadU32((c.SP + 0x28u));
        c.SP = c.SP + 0x50u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CD_vol_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0002u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x134Cu));
        c.V0 = mem.ReadU8(c.A0);
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1348u));
        c.V0 = mem.ReadU8((c.A0 + 0x1u));
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0003u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1350u));
        c.V0 = mem.ReadU8((c.A0 + 0x2u));
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x134Cu));
        c.V0 = mem.ReadU8((c.A0 + 0x3u));
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1348u));
        c.V0 = 0u | 0x0020u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V0 = 0u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80028AA0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1310u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1600u));
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            mem.WriteU32((c.SP + 0x14u), c.S1);
            goto L80028B98;
        }
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = 0x80040000u;
        c.S1 = mem.ReadU32((c.S1 - 0x1618u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1608u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), 0u);
        c.V0 = c.V0 & 0x0010u;
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0016u;
            goto L80028B3C;
        }
        c.A0 = 0u | 0x0016u;
        c.V0 = c.S0 & 0x00FFu;
        L80028AF4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.V0 != 0u) {
            c.S0 = c.S0 + 0x1u;
            goto L80028B0C;
        }
        c.S0 = c.S0 + 0x1u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x890u;
        c.RA = 0x80028B0Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        L80028B0C: ;
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x80028B20u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1608u));
        c.V0 = c.V0 & 0x0010u;
        if (c.V0 != 0u) {
            c.V0 = c.S0 & 0x00FFu;
            goto L80028AF4;
        }
        c.V0 = c.S0 & 0x00FFu;
        c.A0 = 0u | 0x0016u;
        L80028B3C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x130Cu;
        c.A2 = 0u;
        c.RA = 0x80028B50u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0001u;
            goto L80028B80;
        }
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x80028B68u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x8A0u;
        c.RA = 0x80028B78u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A0 = 0u | 0x0016u;
        goto L80028B3C;
        L80028B80: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1600u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.S1);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1310u), c.V0);
        L80028B98: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80028BB0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0001u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 & 0x0007u;
        if (c.V0 == 0u) {
            c.V1 = 0u | 0x0007u;
            goto L80028C34;
        }
        c.V1 = 0u | 0x0007u;
        c.A0 = 0u | 0x0001u;
        L80028BE4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)c.A0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x134Cu));
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 & 0x0007u;
        if (c.V0 != 0u) {
            goto L80028BE4;
        }
        L80028C34: ;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Au), (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU8((c.V1 - 0x133Au));
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x133Bu;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x15F8u), (byte)0u);
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0002u;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Cu), (byte)c.V0);
        mem.WriteU8(c.V1, (byte)0u);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        mem.WriteU8(c.V0, (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1344u));
        c.V0 = 0u | 0x1325u;
        mem.WriteU32(c.V1, c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CD_initvol_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1340u));
        c.V0 = mem.ReadU16((c.V1 + 0x1B8u));
        if (c.V0 != 0u) {
            c.SP = c.SP - 0x8u;
            goto L80028CD4;
        }
        c.SP = c.SP - 0x8u;
        c.V0 = mem.ReadU16((c.V1 + 0x1BAu));
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x3FFFu;
            goto L80028CD8;
        }
        c.V0 = 0u | 0x3FFFu;
        mem.WriteU16((c.V1 + 0x180u), (ushort)c.V0);
        mem.WriteU16((c.V1 + 0x182u), (ushort)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1340u));
        L80028CD4: ;
        c.V0 = 0u | 0x3FFFu;
        L80028CD8: ;
        mem.WriteU16((c.V1 + 0x1B0u), (ushort)c.V0);
        mem.WriteU16((c.V1 + 0x1B2u), (ushort)c.V0);
        c.V0 = 0u | 0xC001u;
        mem.WriteU16((c.V1 + 0x1AAu), (ushort)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0080u;
        mem.WriteU8((c.SP + 0x2u), (byte)c.V0);
        mem.WriteU8(c.SP, (byte)c.V0);
        c.V0 = 0u | 0x0002u;
        mem.WriteU8((c.SP + 0x3u), (byte)0u);
        mem.WriteU8((c.SP + 0x1u), (byte)0u);
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x134Cu));
        c.V0 = mem.ReadU8(c.SP);
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1348u));
        c.V0 = mem.ReadU8((c.SP + 0x1u));
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0003u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1350u));
        c.V0 = mem.ReadU8((c.SP + 0x2u));
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x134Cu));
        c.V0 = mem.ReadU8((c.SP + 0x3u));
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1348u));
        c.V0 = 0u | 0x0020u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V0 = 0u;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80028D8C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x1338u;
        c.V0 = 0u | 0x0009u;
        c.A0 = 0xFFFFFFFFu;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1614u), 0u);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), 0u);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1604u), 0u);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1608u), 0u);
        L80028DC4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU32(c.V1, 0u);
        c.V0 = c.V0 - 0x1u;
        if (c.V0 != c.A0) {
            c.V1 = c.V1 + 0x4u;
            goto L80028DC4;
        }
        c.V1 = c.V1 + 0x4u;
        c.RA = 0x80028DDCu;
        Dispatcher.Call(c, m, 0x8002AB00u);
        c.A1 = 0x80030000u;
        c.A1 = c.A1 - 0x656Cu;
        c.RA = 0x80028DECu;
        c.A0 = 0u | 0x0002u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.InterruptCallback_movie(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80028DFC(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x8E4u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.RA = 0x80028E18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x8F0u;
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x1308u;
        c.RA = 0x80028E30u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x1338u;
        c.V0 = 0u | 0x0009u;
        c.A0 = 0xFFFFFFFFu;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x15F7u), (byte)0u);
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x15F8u), (byte)0u);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1614u), 0u);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), 0u);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1604u), 0u);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1608u), 0u);
        L80028E70: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU32(c.V1, 0u);
        c.V0 = c.V0 - 0x1u;
        if (c.V0 != c.A0) {
            c.V1 = c.V1 + 0x4u;
            goto L80028E70;
        }
        c.V1 = c.V1 + 0x4u;
        c.RA = 0x80028E88u;
        Dispatcher.Call(c, m, 0x8002AB00u);
        c.A1 = 0x80030000u;
        c.A1 = c.A1 - 0x656Cu;
        c.RA = 0x80028E98u;
        c.A0 = 0u | 0x0002u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.InterruptCallback_movie(c, m);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0001u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 & 0x0007u;
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0001u;
            goto L80028F1C;
        }
        c.A0 = 0u | 0x0001u;
        c.V1 = 0u | 0x0007u;
        L80028ECC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)c.A0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x134Cu));
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 & 0x0007u;
        if (c.V0 != 0u) {
            goto L80028ECC;
        }
        L80028F1C: ;
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Au), (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU8((c.V1 - 0x133Au));
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x133Bu;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x15F8u), (byte)0u);
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0002u;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Cu), (byte)c.V0);
        mem.WriteU8(c.V1, (byte)0u);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        c.A3 = 0u;
        mem.WriteU8(c.V0, (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1344u));
        c.V0 = 0u | 0x1325u;
        mem.WriteU32(c.V1, c.V0);
        c.RA = 0x80028F8Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1608u));
        c.V0 = c.V0 & 0x0010u;
        if (c.V0 == 0u) {
            c.S0 = 0u;
            goto L80028FB8;
        }
        c.S0 = 0u;
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x80028FB8u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        L80028FB8: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1310u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1600u));
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x000Au;
            goto L800290A8;
        }
        c.A0 = 0u | 0x000Au;
        c.S1 = 0x80040000u;
        c.S1 = mem.ReadU32((c.S1 - 0x1618u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1608u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), 0u);
        c.V0 = c.V0 & 0x0010u;
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0016u;
            goto L80029048;
        }
        c.A0 = 0u | 0x0016u;
        c.V0 = c.S0 & 0x00FFu;
        L80029000: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.V0 != 0u) {
            c.S0 = c.S0 + 0x1u;
            goto L80029018;
        }
        c.S0 = c.S0 + 0x1u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x890u;
        c.RA = 0x80029018u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        L80029018: ;
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x8002902Cu;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1608u));
        c.V0 = c.V0 & 0x0010u;
        if (c.V0 != 0u) {
            c.V0 = c.S0 & 0x00FFu;
            goto L80029000;
        }
        c.V0 = c.S0 & 0x00FFu;
        c.A0 = 0u | 0x0016u;
        L80029048: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x130Cu;
        c.A2 = 0u;
        c.RA = 0x8002905Cu;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0001u;
            goto L8002908C;
        }
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x80029074u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x8A0u;
        c.RA = 0x80029084u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A0 = 0u | 0x0016u;
        goto L80029048;
        L8002908C: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1600u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.S1);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1310u), c.V0);
        c.A0 = 0u | 0x000Au;
        L800290A8: ;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x800290B8u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L800290F4;
        }
        c.V0 = 0xFFFFFFFFu;
        c.A0 = 0u | 0x000Cu;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x800290D4u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L800290F4;
        }
        c.V0 = 0xFFFFFFFFu;
        c.A0 = 0u;
        c.RA = 0x800290E8u;
        c.A1 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002805C(c, m);
        c.V0 = c.V0 ^ 0x0002u;
        c.V0 = 0u < c.V0 ? 1u : 0u;
        c.V0 = 0u - c.V0;
        L800290F4: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002910C_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x40u;
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0x1338u;
        mem.WriteU32((c.SP + 0x38u), c.RA);
        mem.WriteU32((c.SP + 0x34u), c.S5);
        mem.WriteU32((c.SP + 0x30u), c.S4);
        mem.WriteU32((c.SP + 0x2Cu), c.S3);
        mem.WriteU32((c.SP + 0x28u), c.S2);
        mem.WriteU32((c.SP + 0x24u), c.S1);
        mem.WriteU32((c.SP + 0x20u), c.S0);
        c.V1 = mem.ReadU32(c.A0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1614u), 0u);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), 0u);
        c.V0 = c.V1 - 0x1u;
        mem.WriteU32(c.A0, c.V0);
        if ((int)c.V1 <= 0) {
            goto L8002944C;
        }
        c.S5 = c.A0;
        c.S4 = 0u | 0x0001u;
        c.S3 = 0u | 0x0007u;
        c.S2 = c.S5 + 0x10u;
        L80029168: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.S5);
        c.V0 = (int)c.V0 < 7 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L800292DC;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x8FCu;
        c.RA = 0x8002918Cu;
        c.S0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A2 = 0x80040000u;
        c.A2 = mem.ReadU8((c.A2 - 0x15FCu));
        c.A1 = mem.ReadU32(c.S5);
        c.A3 = 0x80040000u;
        c.A3 = mem.ReadU8((c.A3 - 0x15FBu));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15FAu));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x90Cu;
        c.RA = 0x800291B8u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1310u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1600u));
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0009u;
            goto L800292A8;
        }
        c.A0 = 0u | 0x0009u;
        c.S1 = 0x80040000u;
        c.S1 = mem.ReadU32((c.S1 - 0x1618u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1608u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), 0u);
        c.V0 = c.V0 & 0x0010u;
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0016u;
            goto L80029248;
        }
        c.A0 = 0u | 0x0016u;
        c.V0 = c.S0 & 0x00FFu;
        L80029200: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.V0 != 0u) {
            c.S0 = c.S0 + 0x1u;
            goto L80029218;
        }
        c.S0 = c.S0 + 0x1u;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x890u;
        c.RA = 0x80029218u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        L80029218: ;
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x8002922Cu;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1608u));
        c.V0 = c.V0 & 0x0010u;
        if (c.V0 != 0u) {
            c.V0 = c.S0 & 0x00FFu;
            goto L80029200;
        }
        c.V0 = c.S0 & 0x00FFu;
        c.A0 = 0u | 0x0016u;
        L80029248: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x130Cu;
        c.A2 = 0u;
        c.RA = 0x8002925Cu;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 == 0u) {
            c.A0 = 0u | 0x0001u;
            goto L8002928C;
        }
        c.A0 = 0u | 0x0001u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x80029274u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x8A0u;
        c.RA = 0x80029284u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A0 = 0u | 0x0016u;
        goto L80029248;
        L8002928C: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1600u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.S1);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1310u), c.V0);
        c.A0 = 0u | 0x0009u;
        L800292A8: ;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x800292B8u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 != 0u) {
            c.A0 = 0u | 0x0002u;
            goto L8002942C;
        }
        c.A0 = 0u | 0x0002u;
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x15FCu;
        c.A2 = 0u;
        c.RA = 0x800292D4u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 != 0u) {
            goto L8002942C;
        }
        L800292DC: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)c.S4);
        goto L80029324;
        L800292F4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)c.S4);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        mem.WriteU8(c.V0, (byte)c.S3);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x134Cu));
        mem.WriteU8(c.V0, (byte)c.S3);
        L80029324: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        c.V0 = mem.ReadU8(c.V0);
        c.V0 = c.V0 & 0x0007u;
        if (c.V0 != 0u) {
            goto L800292F4;
        }
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Au), (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU8((c.V1 - 0x133Au));
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x133Bu;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x15F8u), (byte)0u);
        mem.WriteU8(c.V0, (byte)c.V1);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1354u));
        c.V0 = 0u | 0x0002u;
        c.At = 0x80040000u;
        mem.WriteU8((c.At - 0x133Cu), (byte)c.V0);
        mem.WriteU8(c.V1, (byte)0u);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1348u));
        mem.WriteU8(c.V0, (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1344u));
        c.V0 = 0u | 0x1325u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = mem.ReadU32(c.S2);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU8((c.V1 - 0x15F8u));
        mem.WriteU8((c.SP + 0x18u), (byte)c.V0);
        c.V0 = c.V0 & 0x00FFu;
        if (c.V0 == c.V1) {
            c.A0 = 0u | 0x000Eu;
            goto L800293D4;
        }
        c.A0 = 0u | 0x000Eu;
        c.A1 = c.SP + 0x18u;
        c.A2 = 0u;
        c.RA = 0x800293CCu;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        if (c.V0 != 0u) {
            goto L8002942C;
        }
        L800293D4: ;
        c.A0 = 0u | 0x0006u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.A3 = 0u | 0x0001u;
        c.V1 = mem.ReadU32((c.S2 - 0x8u));
        c.V0 = 0x80030000u;
        c.V0 = c.V0 - 0x648Cu;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1614u), c.V0);
        mem.WriteU32((c.S2 - 0x4u), c.V1);
        c.RA = 0x80029404u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        c.V0 = mem.ReadU32((c.S2 - 0xCu));
        c.A0 = 0xFFFFFFFFu;
        mem.WriteU32((c.S2 + 0x8u), c.V0);
        c.RA = 0x80029418u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V0 = c.V0 + 0x1E0u;
        mem.WriteU32((c.S2 + 0xCu), c.V0);
        c.V0 = mem.ReadU32((c.S2 + 0x8u));
        goto L80029460;
        L8002942C: ;
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0x1338u;
        c.V1 = mem.ReadU32(c.A0);
        c.V0 = c.V1 - 0x1u;
        mem.WriteU32(c.A0, c.V0);
        if ((int)c.V1 > 0) {
            goto L80029168;
        }
        L8002944C: ;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x1320u;
        c.V1 = 0xFFFFFFFFu;
        mem.WriteU32(c.V0, c.V1);
        c.V0 = mem.ReadU32(c.V0);
        L80029460: ;
        c.RA = mem.ReadU32((c.SP + 0x38u));
        c.S5 = mem.ReadU32((c.SP + 0x34u));
        c.S4 = mem.ReadU32((c.SP + 0x30u));
        c.S3 = mem.ReadU32((c.SP + 0x2Cu));
        c.S2 = mem.ReadU32((c.SP + 0x28u));
        c.S1 = mem.ReadU32((c.SP + 0x24u));
        c.S0 = mem.ReadU32((c.SP + 0x20u));
        c.SP = c.SP + 0x40u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80029488(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x1328u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        mem.WriteU32(c.V0, c.A2);
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = c.V0 & 0x0030u;
        if (c.V1 == 0u) {
            c.V0 = 0u | 0x0020u;
            goto L800294C0;
        }
        c.V0 = 0u | 0x0020u;
        if (c.V1 == c.V0) {
            c.V0 = 0u | 0x0249u;
            goto L800294D4;
        }
        c.V0 = 0u | 0x0249u;
        c.V0 = 0u | 0x0246u;
        goto L800294E4;
        L800294C0: ;
        c.V0 = 0u | 0x0200u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1324u), c.V0);
        goto L800294F0;
        L800294D4: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1324u), c.V0);
        goto L800294F0;
        L800294E4: ;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x1324u;
        mem.WriteU32(c.V1, c.V0);
        L800294F0: ;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x1330u;
        mem.WriteU32(c.V0, c.A0);
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x1618u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1334u), c.A1);
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x1614u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1608u));
        c.V0 = 0u | 0x0008u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1338u), c.V0);
        c.V1 = c.V1 & 0x00E0u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1318u), c.A0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1314u), c.A1);
        if (c.V1 == 0u) {
            c.A0 = 0u | 0x0009u;
            goto L80029554;
        }
        c.A0 = 0u | 0x0009u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.RA = 0x80029554u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        L80029554: ;
        c.A0 = 0u;
        c.RA = 0x80029560u;
        c.A1 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002805C(c, m);
        c.RA = 0x80029568u;
        Dispatcher.Call(c, m, 0x8002910Cu);
        c.V0 = (int)c.V0 < 1 ? 1u : 0u;
        c.V0 = 0u - c.V0;
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80029580(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x40u;
        mem.WriteU32((c.SP + 0x30u), c.S6);
        c.S6 = c.A0;
        mem.WriteU32((c.SP + 0x34u), c.S7);
        c.S7 = c.A1;
        c.A0 = 0xFFFFFFFFu;
        mem.WriteU32((c.SP + 0x38u), c.RA);
        mem.WriteU32((c.SP + 0x2Cu), c.S5);
        mem.WriteU32((c.SP + 0x28u), c.S4);
        mem.WriteU32((c.SP + 0x24u), c.S3);
        mem.WriteU32((c.SP + 0x20u), c.S2);
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.RA = 0x800295B8u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.S4 = 0x80040000u;
        c.S4 = c.S4 - 0x1574u;
        c.S3 = 0x80040000u;
        c.S3 = c.S3 - 0x133Cu;
        c.S5 = c.S3 + 0x1u;
        c.S2 = 0x80040000u;
        c.S2 = c.S2 - 0x131Cu;
        c.V0 = c.V0 + 0x1E0u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C0u), c.V0);
        c.V0 = 0x80020000u;
        c.V0 = c.V0 + 0x928u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C8u), c.V0);
        L800295F8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80029600u;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C0u));
        c.V1 = (int)c.V1 < (int)c.V0 ? 1u : 0u;
        if (c.V1 != 0u) {
            goto L80029640;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C4u));
        c.V0 = c.V1 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), c.V0);
        c.V0 = 0x001E0000u;
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L800296B8;
        }
        L80029640: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7D4u;
        c.RA = 0x80029650u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A0 = mem.ReadU8(c.S3);
        c.V0 = mem.ReadU8((c.S3 + 0x1u));
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x45C8u));
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 + c.S4;
        c.A0 = c.A0 << 2;
        c.V1 = mem.ReadU32(c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15F7u));
        c.A0 = c.A0 + c.S4;
        c.V0 = c.V0 << 2;
        mem.WriteU32((c.SP + 0x10u), c.V1);
        c.At = 0x80040000u;
        c.At = c.At - 0x15F4u;
        c.At = c.At + c.V0;
        c.A2 = mem.ReadU32(c.At);
        c.A3 = mem.ReadU32(c.A0);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7E4u;
        c.RA = 0x800296A8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.RA = 0x800296B0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028BB0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L800296BC;
        L800296B8: ;
        c.V0 = 0u;
        L800296BC: ;
        if (c.V0 != 0u) {
            goto L80029808;
        }
        c.RA = 0x800296CCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CheckCallback_movie(c, m);
        if (c.V0 == 0u) {
            c.A0 = c.S7;
            goto L80029780;
        }
        c.A0 = c.S7;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        c.V0 = mem.ReadU8(c.V0);
        c.S1 = c.V0 & 0x0003u;
        L800296EC: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x800296F4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027B18(c, m);
        c.S0 = c.V0;
        if (c.S0 == 0u) {
            c.V0 = c.S0 & 0x0004u;
            goto L8002976C;
        }
        c.V0 = c.S0 & 0x0004u;
        if (c.V0 == 0u) {
            c.V0 = c.S0 & 0x0002u;
            goto L80029734;
        }
        c.V0 = c.S0 & 0x0002u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1614u));
        if (c.V0 == 0u) {
            goto L80029730;
        }
        c.A0 = mem.ReadU8(c.S5);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45B0u;
        c.RA = 0x80029730u;
        Dispatcher.Call(c, m, c.V0);
        L80029730: ;
        c.V0 = c.S0 & 0x0002u;
        L80029734: ;
        if (c.V0 == 0u) {
            goto L800296EC;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1618u));
        if (c.V0 == 0u) {
            goto L800296EC;
        }
        c.A0 = mem.ReadU8(c.S3);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45A8u;
        c.RA = 0x80029764u;
        Dispatcher.Call(c, m, c.V0);
        goto L800296EC;
        L8002976C: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)c.S1);
        c.A0 = c.S7;
        L80029780: ;
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45B0u;
        if (c.A0 == 0u) {
            c.V1 = 0u | 0x0007u;
            goto L800297AC;
        }
        c.V1 = 0u | 0x0007u;
        c.A2 = 0xFFFFFFFFu;
        L80029794: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A1);
        c.A1 = c.A1 + 0x1u;
        c.V1 = c.V1 - 0x1u;
        mem.WriteU8(c.A0, (byte)c.V0);
        if (c.V1 != c.A2) {
            c.A0 = c.A0 + 0x1u;
            goto L80029794;
        }
        c.A0 = c.A0 + 0x1u;
        L800297AC: ;
        c.RA = 0x800297B4u;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V1 = mem.ReadU32(c.S2);
        c.V1 = c.V1 + 0x3Cu;
        c.V1 = (int)c.V1 < (int)c.V0 ? 1u : 0u;
        if (c.V1 == 0u) {
            goto L800297D4;
        }
        c.RA = 0x800297D4u;
        Dispatcher.Call(c, m, 0x8002910Cu);
        L800297D4: ;
        c.V0 = mem.ReadU32((c.S2 - 0x4u));
        if (c.V0 != 0u) {
            goto L800297EC;
        }
        c.RA = 0x800297ECu;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029838(c, m);
        L800297EC: ;
        if (c.S6 != 0u) {
            goto L80029804;
        }
        c.V0 = mem.ReadU32((c.S2 - 0x4u));
        if ((int)c.V0 > 0) {
            goto L800295F8;
        }
        L80029804: ;
        c.V0 = mem.ReadU32((c.S2 - 0x4u));
        L80029808: ;
        c.RA = mem.ReadU32((c.SP + 0x38u));
        c.S7 = mem.ReadU32((c.SP + 0x34u));
        c.S6 = mem.ReadU32((c.SP + 0x30u));
        c.S5 = mem.ReadU32((c.SP + 0x2Cu));
        c.S4 = mem.ReadU32((c.SP + 0x28u));
        c.S3 = mem.ReadU32((c.SP + 0x24u));
        c.S2 = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x40u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80029838(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x30u;
        mem.WriteU32((c.SP + 0x20u), c.S2);
        c.S2 = c.A0;
        c.A0 = 0xFFFFFFFFu;
        mem.WriteU32((c.SP + 0x28u), c.RA);
        mem.WriteU32((c.SP + 0x24u), c.S3);
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.RA = 0x8002985Cu;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.S3 = 0x80040000u;
        c.S3 = c.S3 - 0x15F4u;
        c.S1 = 0x80040000u;
        c.S1 = c.S1 - 0x133Cu;
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x1574u;
        c.V0 = c.V0 + 0x1E0u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C0u), c.V0);
        c.V0 = 0x80020000u;
        c.V0 = c.V0 + 0x930u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C8u), c.V0);
        L80029898: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x800298A0u;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C0u));
        c.V1 = (int)c.V1 < (int)c.V0 ? 1u : 0u;
        if (c.V1 != 0u) {
            goto L800298E0;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45C4u));
        c.V0 = c.V1 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45C4u), c.V0);
        c.V0 = 0x001E0000u;
        c.V0 = (int)c.V0 < (int)c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L80029950;
        }
        L800298E0: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7D4u;
        c.RA = 0x800298F0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.A0 = mem.ReadU8(c.S1);
        c.V0 = mem.ReadU8((c.S1 + 0x1u));
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x45C8u));
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 + c.S0;
        c.A0 = c.A0 << 2;
        c.V1 = mem.ReadU32(c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU8((c.V0 - 0x15F7u));
        c.A0 = c.A0 + c.S0;
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 + c.S3;
        mem.WriteU32((c.SP + 0x10u), c.V1);
        c.A2 = mem.ReadU32(c.V0);
        c.A3 = mem.ReadU32(c.A0);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x7E4u;
        c.RA = 0x80029940u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.RA = 0x80029948u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028BB0(c, m);
        c.V0 = 0xFFFFFFFFu;
        goto L80029954;
        L80029950: ;
        c.V0 = 0u;
        L80029954: ;
        if (c.V0 != 0u) {
            c.V0 = 0xFFFFFFFFu;
            goto L80029984;
        }
        c.V0 = 0xFFFFFFFFu;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12E0u));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            c.V0 = 0u;
            goto L80029984;
        }
        c.V0 = 0u;
        if (c.S2 == 0u) {
            c.V0 = 0u | 0x0001u;
            goto L80029898;
        }
        c.V0 = 0u | 0x0001u;
        L80029984: ;
        c.RA = mem.ReadU32((c.SP + 0x28u));
        c.S3 = mem.ReadU32((c.SP + 0x24u));
        c.S2 = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x30u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_800299A4(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        c.A2 = 0x00020000u;
        mem.WriteU8(c.V0, (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1348u));
        c.V0 = 0u | 0x0080u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12F0u));
        c.A2 = c.A2 | 0x0943u;
        mem.WriteU32(c.V0, c.A2);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1344u));
        c.V0 = 0u | 0x1323u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12ECu));
        c.V0 = mem.ReadU32(c.V1);
        c.V0 = c.V0 | 0x8000u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12E8u));
        mem.WriteU32(c.V0, c.A0);
        c.V0 = 0x00010000u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12E4u));
        c.A1 = c.A1 | c.V0;
        mem.WriteU32(c.V1, c.A1);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12E0u));
        c.V0 = 0x11000000u;
        mem.WriteU32(c.V1, c.V0);
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x12E0u));
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            c.V1 = c.A0;
            goto L80029A6C;
        }
        c.V1 = c.A0;
        c.A0 = 0x01000000u;
        L80029A58: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.V1);
        c.V0 = c.V0 & c.A0;
        if (c.V0 != 0u) {
            goto L80029A58;
        }
        L80029A6C: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1344u));
        c.V0 = 0u | 0x1325u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80029A84(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1370u), c.A0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80029A94(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x1Cu), c.RA);
        mem.WriteU32((c.SP + 0x18u), c.S2);
        mem.WriteU32((c.SP + 0x14u), c.S1);
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.V0 = mem.ReadU8(c.V0);
        c.S2 = 0x80040000u;
        c.S2 = c.S2 - 0x133Bu;
        c.S1 = c.V0 & 0x0003u;
        L80029AC0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.RA = 0x80029AC8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027B18(c, m);
        c.S0 = c.V0;
        if (c.S0 == 0u) {
            c.V0 = c.S0 & 0x0004u;
            goto L80029B48;
        }
        c.V0 = c.S0 & 0x0004u;
        if (c.V0 == 0u) {
            c.V0 = c.S0 & 0x0002u;
            goto L80029B08;
        }
        c.V0 = c.S0 & 0x0002u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1614u));
        if (c.V0 == 0u) {
            goto L80029B04;
        }
        c.A0 = mem.ReadU8(c.S2);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45B0u;
        c.RA = 0x80029B04u;
        Dispatcher.Call(c, m, c.V0);
        L80029B04: ;
        c.V0 = c.S0 & 0x0002u;
        L80029B08: ;
        if (c.V0 == 0u) {
            goto L80029AC0;
        }
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1618u));
        if (c.V1 == 0u) {
            goto L80029AC0;
        }
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x133Cu;
        c.A0 = mem.ReadU8(c.V0);
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45A8u;
        c.RA = 0x80029B40u;
        Dispatcher.Call(c, m, c.V1);
        goto L80029AC0;
        L80029B48: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1354u));
        mem.WriteU8(c.V0, (byte)c.S1);
        c.RA = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80029B74(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A1;
        c.V0 = 0u | 0x0001u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        if (c.A0 != c.V0) {
            mem.WriteU32((c.SP + 0x10u), c.S0);
            goto L80029BFC;
        }
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x1320u;
        c.V0 = mem.ReadU32(c.S0);
        if ((int)c.V0 <= 0) {
            goto L80029C0C;
        }
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x132Cu));
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x1324u));
        c.RA = 0x80029BC0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800299A4(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1324u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x132Cu));
        c.V0 = c.V0 << 2;
        c.V0 = c.V0 + c.V1;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x132Cu), c.V0);
        c.V0 = mem.ReadU32(c.S0);
        c.V0 = c.V0 - 0x1u;
        mem.WriteU32(c.S0, c.V0);
        c.V0 = mem.ReadU32(c.S0);
        goto L80029C0C;
        L80029BFC: ;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x1320u;
        c.V0 = 0xFFFFFFFFu;
        mem.WriteU32(c.V1, c.V0);
        L80029C0C: ;
        c.RA = 0x80029C14u;
        c.A0 = 0xFFFFFFFFu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie(c, m);
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x131Cu;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1320u));
        if ((int)c.V0 >= 0) {
            goto L80029C50;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1338u));
        if ((int)c.V0 <= 0) {
            goto L80029C50;
        }
        c.RA = 0x80029C50u;
        Dispatcher.Call(c, m, 0x8002910Cu);
        L80029C50: ;
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x1320u;
        c.V0 = mem.ReadU32(c.S0);
        if ((int)c.V0 > 0) {
            c.A0 = 0u | 0x0009u;
            goto L80029CC8;
        }
        c.A0 = 0u | 0x0009u;
        c.A1 = 0u;
        c.A2 = 0u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x1318u));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1314u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1618u), c.V0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1614u), c.V1);
        c.RA = 0x80029C98u;
        c.A3 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0(c, m);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x1610u));
        if (c.V1 == 0u) {
            goto L80029CC8;
        }
        c.V0 = mem.ReadU32(c.S0);
        if (c.V0 != 0u) {
            c.A0 = 0u | 0x0005u;
            goto L80029CC0;
        }
        c.A0 = 0u | 0x0005u;
        c.A0 = 0u | 0x0002u;
        L80029CC0: ;
        {
        var _t80029CC0 = c.V1;
        c.RA = 0x80029CC8u;
        c.A1 = c.S1;
        Dispatcher.Call(c, m, _t80029CC0);
        }
        L80029CC8: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80029CE0(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t80029CE4 = c.T2;
        c.T1 = 0x0000003Fu;
        Dispatcher.Call(c, m, _t80029CE4);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_80029CF0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x40u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4628u));
        c.A0 = 0u | 0x0001u;
        if (c.V0 == c.A0) {
            mem.WriteU32((c.SP + 0x38u), c.RA);
            goto L8002A658;
        }
        mem.WriteU32((c.SP + 0x38u), c.RA);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x45E0u));
        if (c.V0 == 0u) {
            goto L80029D7C;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12BCu));
        c.V0 = mem.ReadU32(c.V0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            goto L80029D7C;
        }
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45F4u), c.A0);
        if (c.V0 == 0u) {
            goto L80029D6C;
        }
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4630u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), c.V0);
        L80029D6C: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1294u), c.A0);
        goto L8002A658;
        L80029D7C: ;
        c.RA = 0x80029D84u;
        c.A1 = c.SP + 0x30u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027428(c, m);
        c.V1 = 0u | 0x0005u;
        if (c.V0 == c.V1) {
            goto L8002A658;
        }
        c.V0 = mem.ReadU8((c.SP + 0x30u));
        c.V1 = mem.ReadU8((c.SP + 0x31u));
        mem.WriteU16((c.SP + 0x22u), (ushort)c.V0);
        mem.WriteU16((c.SP + 0x24u), (ushort)c.V1);
        c.V0 = mem.ReadU16((c.SP + 0x22u));
        c.V0 = c.V0 & 0x0004u;
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0003u;
            goto L80029DC4;
        }
        c.V0 = 0u | 0x0003u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1294u), c.V0);
        goto L8002A658;
        L80029DC4: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E38u));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E54u));
        c.V0 = c.V0 << 5;
        c.V0 = c.V0 + c.V1;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45CCu), c.V0);
        c.V0 = mem.ReadU16(c.V0);
        if (c.V0 == 0u) {
            goto L80029E34;
        }
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0004u;
            goto L80029E24;
        }
        c.V0 = 0u | 0x0004u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4630u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), c.V0);
        c.V0 = 0u | 0x0004u;
        L80029E24: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1294u), c.V0);
        goto L8002A658;
        L80029E34: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12DCu));
        mem.WriteU8(c.V0, (byte)0u);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12D0u));
        mem.WriteU8(c.V0, (byte)0u);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12DCu));
        c.A0 = 0x00020000u;
        mem.WriteU8(c.V0, (byte)0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12D0u));
        c.V0 = 0u | 0x0080u;
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12CCu));
        c.A0 = c.A0 | 0x0943u;
        mem.WriteU32(c.V0, c.A0);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12C8u));
        c.V0 = 0u | 0x1323u;
        mem.WriteU32(c.V1, c.V0);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x45E4u));
        if (c.V0 != 0u) {
            goto L80029EFC;
        }
        c.V1 = c.SP + 0x28u;
        c.A0 = c.SP + 0x2Cu;
        L80029EB0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12D4u));
        c.V0 = mem.ReadU8(c.V0);
        mem.WriteU8(c.V1, (byte)c.V0);
        c.V1 = c.V1 + 0x1u;
        c.V0 = c.V1 < c.A0 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80029EB0;
        }
        c.V1 = 0u;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x12D4u));
        L80029EE4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU8(c.A0);
        c.V1 = c.V1 + 0x1u;
        c.V0 = c.V1 < 0x00000008u ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L80029EE4;
        }
        L80029EFC: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        if (c.V0 == 0u) {
            c.T0 = 0x11000000u;
            goto L80029F3C;
        }
        c.T0 = 0x11000000u;
        c.A2 = 0u | 0x0008u;
        c.A3 = 0u;
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x4630u));
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x45CCu));
        c.A1 = c.A1 << 11;
        c.RA = 0x80029F34u;
        c.A1 = c.A1 + c.V0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A668(c, m);
        goto L80029F60;
        L80029F3C: ;
        c.A0 = 0u | 0x0003u;
        c.A2 = 0u;
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x45CCu));
        c.A3 = 0u | 0x0008u;
        mem.WriteU32((c.SP + 0x10u), c.T0);
        mem.WriteU32((c.SP + 0x14u), 0u);
        c.RA = 0x80029F60u;
        mem.WriteU32((c.SP + 0x18u), 0u);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A69C(c, m);
        L80029F60: ;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x12ACu));
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = 0x01000000u;
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            c.V1 = c.A0;
            goto L80029F98;
        }
        c.V1 = c.A0;
        c.A0 = 0x01000000u;
        L80029F84: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.V1);
        c.V0 = c.V0 & c.A0;
        if (c.V0 != 0u) {
            goto L80029F84;
        }
        L80029F98: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x45CCu));
        c.V1 = 0x00020000u;
        c.A0 = mem.ReadWordLeft(c.A0, (c.SP + 0x2Bu));
        c.A0 = mem.ReadWordRight(c.A0, (c.SP + 0x28u));
        mem.WriteWordLeft((c.V0 + 0x1Fu), c.A0);
        mem.WriteWordRight((c.V0 + 0x1Cu), c.A0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12CCu));
        c.V1 = c.V1 | 0x0843u;
        mem.WriteU32(c.V0, c.V1);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12C8u));
        c.V0 = 0u | 0x1325u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E4Cu));
        c.V0 = 0u | 0x0001u;
        if (c.V1 != c.V0) {
            goto L8002A05C;
        }
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x45FCu));
        if (c.A0 == 0u) {
            goto L8002A05C;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45CCu));
        c.V0 = mem.ReadU16((c.V1 + 0x8u));
        if (c.A0 == c.V0) {
            goto L8002A054;
        }
        mem.WriteU16(c.V1, (ushort)0u);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        if (c.V0 == 0u) {
            goto L8002A658;
        }
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4630u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), c.V0);
        goto L8002A658;
        L8002A054: ;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E4Cu), 0u);
        L8002A05C: ;
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x45CCu));
        c.V0 = mem.ReadU16(c.A0);
        c.V1 = 0u | 0x0160u;
        c.V0 = c.V0 & 0xFFFFu;
        if (c.V0 != c.V1) {
            goto L8002A098;
        }
        c.V0 = mem.ReadU16((c.A0 + 0x2u));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x4620u));
        c.V0 = c.V0 >> 10;
        c.V0 = c.V0 & 0x001Fu;
        if (c.V0 == c.V1) {
            goto L8002A0E0;
        }
        L8002A098: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        if (c.V0 == 0u) {
            goto L8002A0BC;
        }
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), 0u);
        goto L8002A0C0;
        L8002A0BC: ;
        c.V0 = mem.ReadU16(c.A0);
        L8002A0C0: ;
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45CCu));
        c.V0 = 0u | 0x0005u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1294u), c.V0);
        mem.WriteU16(c.V1, (ushort)0u);
        goto L8002A658;
        L8002A0E0: ;
        c.V1 = 0x800A0000u;
        c.V1 = (uint)(short)mem.ReadU16((c.V1 + 0x45DCu));
        c.V0 = mem.ReadU16((c.A0 + 0x4u));
        if (c.V1 != c.V0) {
            goto L8002A11C;
        }
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45D8u));
        if (c.V1 == 0u) {
            goto L8002A1A0;
        }
        c.V0 = mem.ReadU16((c.A0 + 0x8u));
        if (c.V1 == c.V0) {
            goto L8002A1A0;
        }
        L8002A11C: ;
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x5E3Cu));
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x5E38u));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45D8u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU16((c.At + 0x45DCu), (ushort)0u);
        c.RA = 0x8002A144u;
        c.A1 = c.A1 - c.A0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.init_ring_status_movie(c, m);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E3Cu));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45CCu));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E38u), c.V0);
        mem.WriteU16(c.V1, (ushort)0u);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0006u;
            goto L8002A190;
        }
        c.V0 = 0u | 0x0006u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4630u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), c.V0);
        c.V0 = 0u | 0x0006u;
        L8002A190: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1294u), c.V0);
        goto L8002A658;
        L8002A1A0: ;
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45CCu));
        c.V0 = mem.ReadU16((c.V1 + 0x4u));
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x000Au;
            goto L8002A408;
        }
        c.V0 = 0u | 0x000Au;
        c.V0 = mem.ReadU16((c.V1 + 0x8u));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E48u));
        c.At = 0x800A0000u;
        mem.WriteU16((c.At + 0x45DCu), (ushort)0u);
        c.V0 = c.V0 & 0xFFFFu;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45D8u), c.V0);
        if (c.V1 == 0u) {
            c.V0 = c.V0 < c.V1 ? 1u : 0u;
            goto L8002A294;
        }
        c.V0 = c.V0 < c.V1 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L8002A294;
        }
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x5E3Cu));
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x5E38u));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45D8u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU16((c.At + 0x45DCu), (ushort)0u);
        c.RA = 0x8002A214u;
        c.A1 = c.A1 - c.A0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.init_ring_status_movie(c, m);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E3Cu));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45CCu));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E38u), c.V0);
        mem.WriteU16(c.V1, (ushort)0u);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45F0u));
        c.V0 = 0u | 0x0001u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E4Cu), c.V0);
        if (c.V1 == 0u) {
            goto L8002A254;
        }
        c.RA = 0x8002A254u;
        Dispatcher.Call(c, m, c.V1);
        L8002A254: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0007u;
            goto L8002A284;
        }
        c.V0 = 0u | 0x0007u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4630u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), c.V0);
        c.V0 = 0u | 0x0007u;
        L8002A284: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1294u), c.V0);
        goto L8002A658;
        L8002A294: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E5Cu));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E38u));
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x45CCu));
        c.V0 = c.V0 - c.V1;
        c.V1 = mem.ReadU16((c.A0 + 0x6u));
        c.V0 = c.V0 - 0x1u;
        c.V0 = c.V0 < c.V1 ? 1u : 0u;
        if (c.V0 == 0u) {
            goto L8002A3F0;
        }
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E48u));
        if (c.V0 != 0u) {
            c.V0 = 0u | 0x0001u;
            goto L8002A340;
        }
        c.V0 = 0u | 0x0001u;
        mem.WriteU16(c.A0, (ushort)c.V0);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45F0u));
        c.V0 = 0u | 0x0001u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E4Cu), c.V0);
        if (c.V1 == 0u) {
            goto L8002A300;
        }
        c.RA = 0x8002A300u;
        Dispatcher.Call(c, m, c.V1);
        L8002A300: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0008u;
            goto L8002A330;
        }
        c.V0 = 0u | 0x0008u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4630u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), c.V0);
        c.V0 = 0u | 0x0008u;
        L8002A330: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1294u), c.V0);
        goto L8002A658;
        L8002A340: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E54u));
        c.V0 = (uint)(short)mem.ReadU16(c.V0);
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0001u;
            goto L8002A3A0;
        }
        c.V0 = 0u | 0x0001u;
        mem.WriteU16(c.A0, (ushort)0u);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        if (c.V0 == 0u) {
            c.V0 = 0u | 0x0009u;
            goto L8002A390;
        }
        c.V0 = 0u | 0x0009u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4630u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), c.V0);
        c.V0 = 0u | 0x0009u;
        L8002A390: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1294u), c.V0);
        goto L8002A658;
        L8002A3A0: ;
        mem.WriteU16(c.A0, (ushort)c.V0);
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x5E54u));
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x45CCu));
        c.V1 = 0u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E38u), 0u);
        L8002A3C0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.A0);
        c.A0 = c.A0 + 0x4u;
        c.V1 = c.V1 + 0x1u;
        mem.WriteU32(c.A1, c.V0);
        c.V0 = c.V1 < 0x00000008u ? 1u : 0u;
        if (c.V0 != 0u) {
            c.A1 = c.A1 + 0x4u;
            goto L8002A3C0;
        }
        c.A1 = c.A1 + 0x4u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E54u));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45CCu), c.V0);
        L8002A3F0: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E38u));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E3Cu), c.V0);
        c.V0 = 0u | 0x000Au;
        L8002A408: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x1294u), c.V0);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU16((c.V0 + 0x45DCu));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E5Cu));
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x5E38u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU16((c.At + 0x45DCu), (ushort)c.V0);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E54u));
        c.V1 = c.V1 << 5;
        c.V1 = c.V1 + c.V0;
        c.V0 = c.A0 << 6;
        c.V0 = c.V0 - c.A0;
        c.V0 = c.V0 << 5;
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x45E0u));
        c.V1 = c.V1 + c.V0;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E50u), c.V1);
        if (c.A0 == 0u) {
            c.T0 = 0x11000000u;
            goto L8002A498;
        }
        c.T0 = 0x11000000u;
        c.V1 = 0x00020000u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12CCu));
        c.V1 = c.V1 | 0x0943u;
        mem.WriteU32(c.V0, c.V1);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12C8u));
        c.V0 = 0u | 0x1323u;
        mem.WriteU32(c.V1, c.V0);
        goto L8002A4B4;
        L8002A498: ;
        c.V1 = 0x21020000u;
        c.V1 = c.V1 | 0x0843u;
        c.T0 = 0x11400000u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12CCu));
        c.T0 = c.T0 | 0x0100u;
        mem.WriteU32(c.V0, c.V1);
        L8002A4B4: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x45CCu));
        c.V1 = mem.ReadU16((c.V0 + 0x6u));
        c.V0 = mem.ReadU16((c.V0 + 0x4u));
        c.V1 = c.V1 - 0x1u;
        if (c.V1 != c.V0) {
            c.V1 = 0u | 0x0001u;
            goto L8002A57C;
        }
        c.V1 = 0u | 0x0001u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4628u), c.V1);
        if (c.V0 == 0u) {
            c.A2 = 0u | 0x01F8u;
            goto L8002A530;
        }
        c.A2 = 0u | 0x01F8u;
        c.A3 = 0u | 0x0001u;
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x4630u));
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x5E50u));
        c.A1 = c.A1 << 11;
        c.A1 = c.A1 + c.V0;
        c.RA = 0x8002A510u;
        c.A1 = c.A1 + 0x20u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A668(c, m);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4630u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), c.V0);
        goto L8002A554;
        L8002A530: ;
        c.A0 = 0u | 0x0003u;
        c.A2 = 0u;
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x5E50u));
        c.A3 = 0u | 0x01F8u;
        mem.WriteU32((c.SP + 0x10u), c.T0);
        mem.WriteU32((c.SP + 0x14u), c.V1);
        c.RA = 0x8002A554u;
        mem.WriteU32((c.SP + 0x18u), 0u);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A69C(c, m);
        L8002A554: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x45F8u));
        c.At = 0x800A0000u;
        mem.WriteU16((c.At + 0x45DCu), (ushort)0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45D8u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4620u), c.V0);
        goto L8002A5F8;
        L8002A57C: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E44u));
        if (c.V0 == 0u) {
            c.A2 = 0u | 0x01F8u;
            goto L8002A5D4;
        }
        c.A2 = 0u | 0x01F8u;
        c.A3 = 0u;
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x4630u));
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x5E50u));
        c.A1 = c.A1 << 11;
        c.A1 = c.A1 + c.V0;
        c.RA = 0x8002A5B4u;
        c.A1 = c.A1 + 0x20u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A668(c, m);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4630u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4630u), c.V0);
        goto L8002A5F8;
        L8002A5D4: ;
        c.A0 = 0u | 0x0003u;
        c.A2 = 0u;
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x5E50u));
        c.A3 = 0u | 0x01F8u;
        mem.WriteU32((c.SP + 0x10u), c.T0);
        mem.WriteU32((c.SP + 0x14u), 0u);
        c.RA = 0x8002A5F8u;
        mem.WriteU32((c.SP + 0x18u), 0u);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A69C(c, m);
        L8002A5F8: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12C8u));
        c.V0 = 0u | 0x1325u;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45CCu));
        c.V0 = 0u | 0x0003u;
        mem.WriteU16(c.V1, (ushort)c.V0);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E38u));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E44u));
        c.V0 = c.V0 + 0x1u;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E38u), c.V0);
        if (c.V1 == 0u) {
            goto L8002A658;
        }
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x4628u));
        if (c.V0 == 0u) {
            goto L8002A658;
        }
        c.RA = 0x8002A658u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A9DC(c, m);
        L8002A658: ;
        c.RA = mem.ReadU32((c.SP + 0x38u));
        c.SP = c.SP + 0x40u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002A668(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x8u;
        if (c.A2 == 0u) {
            c.V1 = 0u;
            goto L8002A690;
        }
        c.V1 = 0u;
        L8002A674: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.A1);
        c.A1 = c.A1 + 0x4u;
        c.V1 = c.V1 + 0x1u;
        mem.WriteU32(c.A0, c.V0);
        c.V0 = c.V1 < c.A2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.A0 = c.A0 + 0x4u;
            goto L8002A674;
        }
        c.A0 = c.A0 + 0x4u;
        L8002A690: ;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002A69C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x38u;
        mem.WriteU32((c.SP + 0x18u), c.S0);
        c.S0 = c.A0;
        mem.WriteU32((c.SP + 0x20u), c.S2);
        c.S2 = c.A1;
        mem.WriteU32((c.SP + 0x24u), c.S3);
        c.S3 = c.A2;
        mem.WriteU32((c.SP + 0x28u), c.S4);
        c.S4 = c.A3;
        c.A0 = 0u;
        c.A1 = c.S0 << 4;
        c.V0 = 0x01000000u;
        mem.WriteU32((c.SP + 0x30u), c.RA);
        mem.WriteU32((c.SP + 0x2Cu), c.S5);
        mem.WriteU32((c.SP + 0x1Cu), c.S1);
        c.At = 0x1F800000u;
        c.At = c.A1 + c.At;
        c.V1 = mem.ReadU32((c.At + 0x1088u));
        c.S5 = mem.ReadU32((c.SP + 0x48u));
        c.S1 = mem.ReadU8((c.SP + 0x4Cu));
        c.V1 = c.V1 & c.V0;
        if (c.V1 == 0u) {
            c.V0 = c.S1 & 0x00FFu;
            goto L8002A728;
        }
        c.V0 = c.S1 & 0x00FFu;
        c.A2 = 0x00010000u;
        c.V1 = 0x01000000u;
        L8002A700: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.A0 == c.A2) {
            goto L8002A74C;
        }
        c.At = 0x1F800000u;
        c.At = c.A1 + c.At;
        c.V0 = mem.ReadU32((c.At + 0x1088u));
        c.V0 = c.V0 & c.V1;
        if (c.V0 != 0u) {
            c.A0 = c.A0 + 0x1u;
            goto L8002A700;
        }
        c.A0 = c.A0 + 0x1u;
        c.V0 = c.S1 & 0x00FFu;
        L8002A728: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A1 = 0u | 0x0001u;
        if (c.V0 != c.A1) {
            c.V0 = c.A1 << (int)(c.S0 & 31u);
            goto L8002A770;
        }
        c.V0 = c.A1 << (int)(c.S0 & 31u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12C0u));
        c.A0 = mem.ReadU8((c.V1 + 0x2u));
        c.A0 = c.A0 | c.V0;
        goto L8002A788;
        L8002A74C: ;
        c.At = 0x1F800000u;
        c.At = c.A1 + c.At;
        c.A1 = mem.ReadU32((c.At + 0x1088u));
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x93Cu;
        c.RA = 0x8002A768u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = c.S1 & 0x00FFu;
        goto L8002A728;
        L8002A770: ;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x12C0u));
        c.A0 = mem.ReadU8((c.V1 + 0x2u));
        c.V0 = ~(0u | c.V0);
        c.A0 = c.A0 & c.V0;
        L8002A788: ;
        mem.WriteU8((c.V1 + 0x2u), (byte)c.A0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x12C0u));
        c.V0 = mem.ReadU32(c.V0);
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.A2 = c.S0 << 2;
        c.A2 = c.A2 + 0x3u;
        c.V0 = 0u | 0x0001u;
        c.V0 = c.V0 << (int)(c.A2 & 31u);
        c.A1 = 0x1F800000u;
        c.A1 = c.A1 | 0x1080u;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x12C4u));
        c.V1 = c.S0 << 4;
        c.A2 = mem.ReadU32(c.A0);
        c.V1 = c.V1 + c.A1;
        c.A2 = c.A2 | c.V0;
        mem.WriteU32(c.A0, c.A2);
        mem.WriteU32(c.V1, c.S2);
        c.V1 = c.V1 + 0x4u;
        c.V0 = c.S3 << 16;
        c.V0 = c.V0 | c.S4;
        mem.WriteU32(c.V1, c.V0);
        c.V1 = c.V1 + 0x4u;
        mem.WriteU32(c.V1, c.S5);
        c.V0 = mem.ReadU32(c.V1);
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.RA = mem.ReadU32((c.SP + 0x30u));
        c.S5 = mem.ReadU32((c.SP + 0x2Cu));
        c.S4 = mem.ReadU32((c.SP + 0x28u));
        c.S3 = mem.ReadU32((c.SP + 0x24u));
        c.S2 = mem.ReadU32((c.SP + 0x20u));
        c.S1 = mem.ReadU32((c.SP + 0x1Cu));
        c.S0 = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x38u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void init_ring_status_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x8u;
        if (c.A1 == 0u) {
            c.A2 = 0u;
            goto L8002A85C;
        }
        c.A2 = 0u;
        L8002A834: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = c.A2 + c.A0;
        c.A2 = c.A2 + 0x1u;
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E54u));
        c.V0 = c.V0 << 5;
        c.V0 = c.V0 + c.V1;
        mem.WriteU32(c.V0, 0u);
        c.V0 = c.A2 < c.A1 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L8002A834;
        }
        L8002A85C: ;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void StSetMask_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E4Cu), c.A0);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45FCu), c.A1);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E48u), c.A2);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void StSetRing_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E54u), c.A0);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E5Cu), c.A1);
        c.RA = 0x8002A8A8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StClearRing_movie(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void StClearRing_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x5E5Cu));
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E40u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E3Cu), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E38u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4628u), 0u);
        c.RA = 0x8002A8F0u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.init_ring_status_movie(c, m);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45F4u), 0u);
        c.At = 0x800A0000u;
        mem.WriteU16((c.At + 0x45DCu), (ushort)0u);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45D8u), 0u);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void StGetNext_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A3 = c.A0;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E40u));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E54u));
        c.V0 = c.V0 << 5;
        c.A2 = c.V0 + c.V1;
        c.V0 = mem.ReadU16(c.A2);
        c.V1 = 0u | 0x0001u;
        c.V0 = c.V0 & 0xFFFFu;
        if (c.V0 != c.V1) {
            c.T0 = c.A1;
            goto L8002A97C;
        }
        c.T0 = c.A1;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E48u));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E40u), 0u);
        if (c.V0 == 0u) {
            goto L8002A964;
        }
        mem.WriteU16(c.A2, (ushort)0u);
        L8002A964: ;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E40u));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E54u));
        c.V0 = c.V0 << 5;
        c.A2 = c.V0 + c.V1;
        L8002A97C: ;
        c.V0 = mem.ReadU16(c.A2);
        c.V1 = 0u | 0x0002u;
        c.V0 = c.V0 & 0xFFFFu;
        if (c.V0 != c.V1) {
            c.V0 = 0u | 0x0001u;
            goto L8002A9D4;
        }
        c.V0 = 0u | 0x0001u;
        c.V0 = 0u | 0x0004u;
        mem.WriteU16(c.A2, (ushort)c.V0);
        c.V0 = 0u;
        c.A0 = 0x800A0000u;
        c.A0 = mem.ReadU32((c.A0 + 0x5E5Cu));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E54u));
        c.A1 = 0x800A0000u;
        c.A1 = mem.ReadU32((c.A1 + 0x5E40u));
        c.A0 = c.A0 << 5;
        c.A0 = c.A0 + c.V1;
        c.V1 = c.A1 << 6;
        c.V1 = c.V1 - c.A1;
        c.V1 = c.V1 << 5;
        c.A0 = c.A0 + c.V1;
        mem.WriteU32(c.A3, c.A0);
        mem.WriteU32(c.T0, c.A2);
        Recompiled.IntroTrace128.Note("movie", "ring-acquired", mem, c, c.A0);
        L8002A9D4: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002A9DC(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E3Cu));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E54u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = c.V0 << 5;
        c.V0 = c.V0 + c.V1;
        c.V1 = 0u | 0x0002u;
        mem.WriteU16(c.V0, (ushort)c.V1);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E38u));
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x45ECu));
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E3Cu), c.V0);
        if (c.V1 == 0u) {
            goto L8002AA2C;
        }
        c.RA = 0x8002AA2Cu;
        Dispatcher.Call(c, m, c.V1);
        L8002AA2C: ;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4628u), 0u);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void StFreeRing_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A1 = 0x82080000u;
        c.A1 = c.A1 | 0x2083u;
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x5E5Cu));
        c.A2 = 0x800A0000u;
        c.A2 = mem.ReadU32((c.A2 + 0x5E54u));
        c.V0 = c.V0 << 5;
        c.V0 = c.V0 + c.A2;
        c.A0 = c.A0 - c.V0;
        c.V1 = (uint)((int)c.A0 >> 2);
        { var _r = (long)(int)c.V1 * (int)c.A1; c.LO = (uint)_r; c.HI = (uint)(_r >> 32); }
        c.A0 = (uint)((int)c.A0 >> 31);
        c.V0 = c.HI;
        c.V0 = c.V0 + c.V1;
        c.V0 = (uint)((int)c.V0 >> 8);
        c.A1 = c.V0 - c.A0;
        c.V0 = c.A1 << 5;
        c.V0 = c.V0 + c.A2;
        c.A0 = 0u | 0x0004u;
        c.V1 = (uint)(short)mem.ReadU16(c.V0);
        c.V0 = mem.ReadU16((c.V0 + 0x6u));
        if (c.V1 == c.A0) {
            c.SP = c.SP - 0x8u;
            goto L8002AAA8;
        }
        c.SP = c.SP - 0x8u;
        c.V0 = 0u | 0x0001u;
        goto L8002AAF4;
        L8002AAA8: ;
        c.V0 = c.V0 << 16;
        c.V0 = (uint)((int)c.V0 >> 16);
        if ((int)c.V0 <= 0) {
            c.A0 = 0u;
            goto L8002AAE4;
        }
        c.A0 = 0u;
        c.A2 = c.V0;
        c.V0 = c.A0 + c.A1;
        L8002AAC0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A0 = c.A0 + 0x1u;
        c.V1 = 0x800A0000u;
        c.V1 = mem.ReadU32((c.V1 + 0x5E54u));
        c.V0 = c.V0 << 5;
        c.V0 = c.V0 + c.V1;
        mem.WriteU16(c.V0, (ushort)0u);
        c.V0 = (int)c.A0 < (int)c.A2 ? 1u : 0u;
        if (c.V0 != 0u) {
            c.V0 = c.A0 + c.A1;
            goto L8002AAC0;
        }
        c.V0 = c.A0 + c.A1;
        L8002AAE4: ;
        c.V0 = c.A0 + c.A1;
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x5E40u), c.V0);
        c.V0 = 0u;
        L8002AAF4: ;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void ResetCallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x194u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = mem.ReadU32((c.V0 + 0xCu));
        c.RA = 0x8002AB20u;
        Dispatcher.Call(c, m, c.V0);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void InterruptCallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x194u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = mem.ReadU32((c.V0 + 0x8u));
        c.RA = 0x8002AB50u;
        Dispatcher.Call(c, m, c.V0);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void DMACallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x194u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = mem.ReadU32((c.V0 + 0x4u));
        c.RA = 0x8002AB80u;
        Dispatcher.Call(c, m, c.V0);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void VSyncCallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x194u));
        c.A1 = c.A0;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = mem.ReadU32((c.V0 + 0x14u));
        {
        var _t8002ABAC = c.V0;
        c.RA = 0x8002ABB4u;
        c.A0 = 0u;
        Dispatcher.Call(c, m, _t8002ABAC);
        }
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void VSyncCallbacks_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x194u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = mem.ReadU32((c.V0 + 0x14u));
        c.RA = 0x8002ABE4u;
        Dispatcher.Call(c, m, c.V0);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void StopCallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x194u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = mem.ReadU32((c.V0 + 0x10u));
        c.RA = 0x8002AC14u;
        Dispatcher.Call(c, m, c.V0);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void RestartCallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x194u));
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.V0 = mem.ReadU32((c.V0 + 0x18u));
        c.RA = 0x8002AC44u;
        Dispatcher.Call(c, m, c.V0);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void CheckCallback_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU16((c.V0 - 0x121Au));
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void GetIntrMask_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x18Cu));
        c.V0 = mem.ReadU16(c.V0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void SetIntrMask_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x18Cu));
        c.V0 = mem.ReadU16(c.V1);
        mem.WriteU16(c.V1, (ushort)c.A0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002AC98(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x121Cu;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.V0 = mem.ReadU16(c.S0);
        if (c.V0 != 0u) {
            c.V0 = 0u;
            goto L8002AD60;
        }
        c.V0 = 0u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x190u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x18Cu));
        c.A1 = 0x33330000u;
        mem.WriteU16(c.V0, (ushort)0u);
        c.V0 = mem.ReadU16(c.V0);
        c.A1 = c.A1 | 0x3333u;
        mem.WriteU16(c.V1, (ushort)c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x188u));
        c.A0 = c.S0;
        mem.WriteU32(c.V0, c.A1);
        c.RA = 0x8002ACF8u;
        c.A1 = 0u | 0x041Au;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B1E8(c, m);
        c.RA = 0x8002AD00u;
        c.A0 = c.S0 + 0x38u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B294(c, m);
        if (c.V0 == 0u) {
            goto L8002AD10;
        }
        c.RA = 0x8002AD10u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002AD74(c, m);
        L8002AD10: ;
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x11E0u;
        c.A0 = c.S0 - 0x4u;
        c.V0 = c.S0 + 0xFDCu;
        c.RA = 0x8002AD28u;
        mem.WriteU32(c.S0, c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B224(c, m);
        c.V0 = 0u | 0x0001u;
        c.RA = 0x8002AD34u;
        mem.WriteU16((c.S0 - 0x3Cu), (ushort)c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.startIntrVSync_movie(c, m);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x194u));
        c.RA = 0x8002AD44u;
        mem.WriteU32((c.V1 + 0x14u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.startIntrDMA_movie(c, m);
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x194u));
        c.RA = 0x8002AD54u;
        mem.WriteU32((c.A0 + 0x4u), c.V0);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B274(c, m);
        c.RA = 0x8002AD5Cu;
        c.S0 = c.S0 - 0x3Cu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.ExitCriticalSection_movie(c, m);
        c.V0 = c.S0;
        L8002AD60: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002AD74(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = 0x80040000u;
        c.S1 = c.S1 - 0x121Cu;
        mem.WriteU32((c.SP + 0x24u), c.RA);
        mem.WriteU32((c.SP + 0x20u), c.S4);
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        mem.WriteU32((c.SP + 0x18u), c.S2);
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.V0 = mem.ReadU16(c.S1);
        if (c.V0 != 0u) {
            goto L8002ADD0;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x190u));
        c.A1 = mem.ReadU16(c.V0);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x988u;
        c.RA = 0x8002ADC8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.RA = 0x8002ADD0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B284(c, m);
        L8002ADD0: ;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x190u));
        c.V0 = 0u | 0x0001u;
        c.At = 0x80040000u;
        mem.WriteU16((c.At - 0x121Au), (ushort)c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU16((c.V0 - 0x11ECu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x18Cu));
        c.A0 = mem.ReadU16(c.A0);
        c.V1 = mem.ReadU16(c.V1);
        c.V0 = c.V0 & c.A0;
        c.S0 = c.V1 & c.V0;
        if (c.S0 == 0u) {
            goto L8002AEA0;
        }
        c.S3 = 0u | 0x0001u;
        c.S4 = c.S1 + 0x4u;
        L8002AE14: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.S0 == 0u) {
            c.S1 = 0u;
            goto L8002AE70;
        }
        c.S1 = 0u;
        c.S2 = c.S4;
        L8002AE20: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = (int)c.S1 < 11 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.S0 & 0x0001u;
            goto L8002AE70;
        }
        c.V0 = c.S0 & 0x0001u;
        if (c.V0 == 0u) {
            c.V0 = c.S3 << (int)(c.S1 & 31u);
            goto L8002AE5C;
        }
        c.V0 = c.S3 << (int)(c.S1 & 31u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x190u));
        c.V0 = ~(0u | c.V0);
        mem.WriteU16(c.V1, (ushort)c.V0);
        c.V0 = mem.ReadU32(c.S2);
        if (c.V0 == 0u) {
            goto L8002AE5C;
        }
        c.RA = 0x8002AE5Cu;
        Dispatcher.Call(c, m, c.V0);
        L8002AE5C: ;
        c.S2 = c.S2 + 0x4u;
        c.S0 = c.S0 >> 1;
        c.V0 = c.S0 & 0xFFFFu;
        if (c.V0 != 0u) {
            c.S1 = c.S1 + 0x1u;
            goto L8002AE20;
        }
        c.S1 = c.S1 + 0x1u;
        L8002AE70: ;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x190u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU16((c.V0 - 0x11ECu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x18Cu));
        c.A0 = mem.ReadU16(c.A0);
        c.V1 = mem.ReadU16(c.V1);
        c.V0 = c.V0 & c.A0;
        c.S0 = c.V1 & c.V0;
        if (c.S0 != 0u) {
            goto L8002AE14;
        }
        L8002AEA0: ;
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x190u));
        c.A2 = 0x80040000u;
        c.A2 = mem.ReadU32((c.A2 - 0x18Cu));
        c.V0 = mem.ReadU16(c.A1);
        c.V1 = mem.ReadU16(c.A2);
        c.V0 = c.V0 & c.V1;
        if (c.V0 == 0u) {
            goto L8002AF20;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x184u));
        c.V1 = c.V0 + 0x1u;
        c.V0 = (int)c.V0 < 2049 ? 1u : 0u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x184u), c.V1);
        if (c.V0 != 0u) {
            goto L8002AF28;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x9A4u;
        c.A1 = mem.ReadU16(c.A1);
        c.A2 = mem.ReadU16(c.A2);
        c.RA = 0x8002AF04u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x190u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x184u), 0u);
        mem.WriteU16(c.V0, (ushort)0u);
        goto L8002AF28;
        L8002AF20: ;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x184u), 0u);
        L8002AF28: ;
        c.At = 0x80040000u;
        mem.WriteU16((c.At - 0x121Au), (ushort)0u);
        c.RA = 0x8002AF38u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B284(c, m);
        c.RA = mem.ReadU32((c.SP + 0x24u));
        c.S4 = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002AF5C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x28u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = c.A0;
        mem.WriteU32((c.SP + 0x18u), c.S2);
        c.S2 = c.A1;
        c.A1 = 0x80040000u;
        c.A1 = c.A1 - 0x1218u;
        c.V0 = c.S1 << 2;
        c.A0 = c.V0 + c.A1;
        mem.WriteU32((c.SP + 0x24u), c.RA);
        mem.WriteU32((c.SP + 0x20u), c.S4);
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S4 = mem.ReadU32(c.A0);
        if (c.S2 == c.S4) {
            c.V0 = c.S4;
            goto L8002B08C;
        }
        c.V0 = c.S4;
        c.V0 = mem.ReadU16((c.A1 - 0x4u));
        if (c.V0 == 0u) {
            c.V0 = c.S4;
            goto L8002B08C;
        }
        c.V0 = c.S4;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x18Cu));
        c.V1 = mem.ReadU16(c.V0);
        mem.WriteU16(c.V0, (ushort)0u);
        if (c.S2 == 0u) {
            c.S3 = c.V1 & 0xFFFFu;
            goto L8002AFEC;
        }
        c.S3 = c.V1 & 0xFFFFu;
        c.V1 = 0u | 0x0001u;
        c.V1 = c.V1 << (int)(c.S1 & 31u);
        mem.WriteU32(c.A0, c.S2);
        c.V0 = mem.ReadU16((c.A1 + 0x2Cu));
        c.S3 = c.S3 | c.V1;
        c.V0 = c.V0 | c.V1;
        mem.WriteU16((c.A1 + 0x2Cu), (ushort)c.V0);
        goto L8002B014;
        L8002AFEC: ;
        c.V0 = 0u | 0x0001u;
        c.V0 = c.V0 << (int)(c.S1 & 31u);
        c.V0 = ~(0u | c.V0);
        mem.WriteU32(c.A0, 0u);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU16((c.V1 - 0x11ECu));
        c.S3 = c.S3 & c.V0;
        c.V1 = c.V1 & c.V0;
        c.At = 0x80040000u;
        mem.WriteU16((c.At - 0x11ECu), (ushort)c.V1);
        L8002B014: ;
        if (c.S1 != 0u) {
            c.V0 = 0u | 0x0004u;
            goto L8002B038;
        }
        c.V0 = 0u | 0x0004u;
        c.S0 = c.S2 < 0x00000001u ? 1u : 0u;
        c.RA = 0x8002B028u;
        c.A0 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B234(c, m);
        c.A0 = 0u | 0x0003u;
        c.RA = 0x8002B034u;
        c.A1 = c.S0;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B264(c, m);
        c.V0 = 0u | 0x0004u;
        L8002B038: ;
        if (c.S1 != c.V0) {
            c.V0 = 0u | 0x0005u;
            goto L8002B050;
        }
        c.V0 = 0u | 0x0005u;
        c.A0 = 0u;
        c.RA = 0x8002B04Cu;
        c.A1 = c.S2 < 0x00000001u ? 1u : 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B264(c, m);
        c.V0 = 0u | 0x0005u;
        L8002B050: ;
        if (c.S1 != c.V0) {
            c.V0 = 0u | 0x0006u;
            goto L8002B068;
        }
        c.V0 = 0u | 0x0006u;
        c.A0 = 0u | 0x0001u;
        c.RA = 0x8002B064u;
        c.A1 = c.S2 < 0x00000001u ? 1u : 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B264(c, m);
        c.V0 = 0u | 0x0006u;
        L8002B068: ;
        if (c.S1 != c.V0) {
            c.A0 = 0u | 0x0002u;
            goto L8002B078;
        }
        c.A0 = 0u | 0x0002u;
        c.RA = 0x8002B078u;
        c.A1 = c.S2 < 0x00000001u ? 1u : 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B264(c, m);
        L8002B078: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x18Cu));
        mem.WriteU16(c.V0, (ushort)c.S3);
        c.V0 = c.S4;
        L8002B08C: ;
        c.RA = mem.ReadU32((c.SP + 0x24u));
        c.S4 = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x28u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B0B0(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x121Cu;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.V0 = mem.ReadU16(c.S0);
        if (c.V0 == 0u) {
            c.V0 = 0u;
            goto L8002B14C;
        }
        c.V0 = 0u;
        c.RA = 0x8002B0DCu;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.EnterCriticalSection_movie(c, m);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x18Cu));
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x188u));
        c.V1 = mem.ReadU16(c.V0);
        c.At = 0x80040000u;
        mem.WriteU16((c.At - 0x11EAu), (ushort)c.V1);
        c.V1 = mem.ReadU32(c.A0);
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x190u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x11E8u), c.V1);
        mem.WriteU16(c.V0, (ushort)0u);
        c.V0 = mem.ReadU16(c.V0);
        mem.WriteU16(c.A0, (ushort)c.V0);
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x188u));
        c.V1 = 0x77770000u;
        c.V0 = mem.ReadU32(c.A0);
        c.V1 = c.V1 | 0x7777u;
        c.V0 = c.V0 & c.V1;
        mem.WriteU32(c.A0, c.V0);
        c.RA = 0x8002B144u;
        Dispatcher.Call(c, m, 0x8002B244u);
        c.V0 = c.S0;
        mem.WriteU16(c.V0, (ushort)0u);
        L8002B14C: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B160(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x121Cu;
        mem.WriteU32((c.SP + 0x14u), c.RA);
        c.V0 = mem.ReadU16(c.S0);
        if (c.V0 != 0u) {
            goto L8002B1D0;
        }
        c.RA = 0x8002B18Cu;
        c.A0 = c.S0 + 0x38u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B224(c, m);
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x18Cu));
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU16((c.V1 - 0x11EAu));
        c.V0 = 0u | 0x0001u;
        mem.WriteU16(c.S0, (ushort)c.V0);
        mem.WriteU16(c.A0, (ushort)c.V1);
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x188u));
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x11E8u));
        mem.WriteU32(c.V1, c.V0);
        c.RA = 0x8002B1C8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.ExitCriticalSection_movie(c, m);
        c.V0 = c.S0;
        goto L8002B1D4;
        L8002B1D0: ;
        c.V0 = 0u;
        L8002B1D4: ;
        c.RA = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B1E8(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x8u;
        if (c.A1 == 0u) {
            c.V0 = c.A1 - 0x1u;
            goto L8002B208;
        }
        c.V0 = c.A1 - 0x1u;
        c.V1 = 0xFFFFFFFFu;
        L8002B1F8: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU32(c.A0, 0u);
        c.V0 = c.V0 - 0x1u;
        if (c.V0 != c.V1) {
            c.A0 = c.A0 + 0x4u;
            goto L8002B1F8;
        }
        c.A0 = c.A0 + 0x4u;
        L8002B208: ;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void EnterCriticalSection_movie(CpuContext c, IMemory m)
    {
        c.A0 = 0x00000001u;
        Bios.Syscall(c, m);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B224(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t8002B228 = c.T2;
        c.T1 = 0x00000019u;
        Dispatcher.Call(c, m, _t8002B228);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B234(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t8002B238 = c.T2;
        c.T1 = 0x0000005Bu;
        Dispatcher.Call(c, m, _t8002B238);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B244_movie(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t8002B248 = c.T2;
        c.T1 = 0x00000018u;
        Dispatcher.Call(c, m, _t8002B248);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void ExitCriticalSection_movie(CpuContext c, IMemory m)
    {
        c.A0 = 0x00000002u;
        Bios.Syscall(c, m);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B264(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000C0u;
        {
        var _t8002B268 = c.T2;
        c.T1 = 0x0000000Au;
        Dispatcher.Call(c, m, _t8002B268);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B274(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t8002B278 = c.T2;
        c.T1 = 0x00000072u;
        Dispatcher.Call(c, m, _t8002B278);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B284(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t8002B288 = c.T2;
        c.T1 = 0x00000017u;
        Dispatcher.Call(c, m, _t8002B288);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B294(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t8002B298 = c.T2;
        c.T1 = 0x00000013u;
        Dispatcher.Call(c, m, _t8002B298);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void PadInit_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.V0 = 0xFFFFFFFFu;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x4624u), c.A0);
        c.At = 0x800A0000u;
        mem.WriteU32((c.At + 0x45D0u), c.V0);
        c.RA = 0x8002B2C8u;
        Dispatcher.Call(c, m, 0x8002AB00u);
        c.A0 = 0x20000000u;
        c.A1 = 0x800A0000u;
        c.A1 = c.A1 + 0x45D0u;
        c.RA = 0x8002B2DCu;
        c.A0 = c.A0 | 0x0001u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B364(c, m);
        c.RA = 0x8002B2E4u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B234(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void PadRead_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x8002B304u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B344(c, m);
        c.V0 = 0x800A0000u;
        c.V0 = mem.ReadU32((c.V0 + 0x45D0u));
        c.V0 = ~(0u | c.V0);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void PadStop_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x8002B334u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B354(c, m);
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B344(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t8002B348 = c.T2;
        c.T1 = 0x00000016u;
        Dispatcher.Call(c, m, _t8002B348);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B354(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t8002B358 = c.T2;
        c.T1 = 0x00000014u;
        Dispatcher.Call(c, m, _t8002B358);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B364(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000B0u;
        {
        var _t8002B368 = c.T2;
        c.T1 = 0x00000015u;
        Dispatcher.Call(c, m, _t8002B368);
        return;
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B370(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x180u));
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x180u), c.A0);
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B38C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x180u));
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void startIntrDMA_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0x178u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        c.RA = 0x8002B3B4u;
        c.A1 = 0u | 0x0008u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B618(c, m);
        c.A0 = 0u | 0x0003u;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x17Cu));
        c.A1 = 0x80030000u;
        c.A1 = c.A1 - 0x4C14u;
        mem.WriteU32(c.V0, 0u);
        c.RA = 0x8002B3D4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.InterruptCallback_movie(c, m);
        c.V0 = 0x80030000u;
        c.V0 = c.V0 - 0x4A90u;
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B3EC(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x17Cu));
        c.SP = c.SP - 0x30u;
        mem.WriteU32((c.SP + 0x28u), c.RA);
        mem.WriteU32((c.SP + 0x24u), c.S5);
        mem.WriteU32((c.SP + 0x20u), c.S4);
        mem.WriteU32((c.SP + 0x1Cu), c.S3);
        mem.WriteU32((c.SP + 0x18u), c.S2);
        mem.WriteU32((c.SP + 0x14u), c.S1);
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = c.V0 >> 24;
        c.S1 = c.V0 & 0x007Fu;
        if (c.S1 == 0u) {
            goto L8002B4C8;
        }
        c.S4 = 0u | 0x0001u;
        c.S3 = 0x00FF0000u;
        c.S3 = c.S3 | 0xFFFFu;
        c.S5 = 0x80040000u;
        c.S5 = c.S5 - 0x178u;
        L8002B440: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        if (c.S1 == 0u) {
            c.S0 = 0u;
            goto L8002B4A4;
        }
        c.S0 = 0u;
        c.S2 = c.S5;
        L8002B44C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = (int)c.S0 < 7 ? 1u : 0u;
        if (c.V0 == 0u) {
            c.V0 = c.S1 & 0x0001u;
            goto L8002B4A4;
        }
        c.V0 = c.S1 & 0x0001u;
        if (c.V0 == 0u) {
            c.V0 = c.S0 + 0x18u;
            goto L8002B494;
        }
        c.V0 = c.S0 + 0x18u;
        c.A0 = 0x80040000u;
        c.A0 = mem.ReadU32((c.A0 - 0x17Cu));
        c.V0 = c.S4 << (int)(c.V0 & 31u);
        c.V1 = mem.ReadU32(c.A0);
        c.V0 = c.V0 | c.S3;
        c.V0 = c.V0 & c.V1;
        mem.WriteU32(c.A0, c.V0);
        c.V0 = mem.ReadU32(c.S2);
        if (c.V0 == 0u) {
            goto L8002B494;
        }
        c.RA = 0x8002B494u;
        Dispatcher.Call(c, m, c.V0);
        L8002B494: ;
        c.S2 = c.S2 + 0x4u;
        c.S1 = c.S1 >> 1;
        if (c.S1 != 0u) {
            c.S0 = c.S0 + 0x1u;
            goto L8002B44C;
        }
        c.S0 = c.S0 + 0x1u;
        L8002B4A4: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x17Cu));
        c.V0 = mem.ReadU32(c.V0);
        c.V0 = c.V0 >> 24;
        c.S1 = c.V0 & 0x007Fu;
        if (c.S1 != 0u) {
            goto L8002B440;
        }
        L8002B4C8: ;
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x17Cu));
        c.V0 = mem.ReadU32(c.A1);
        c.V1 = 0xFF000000u;
        c.V0 = c.V0 & c.V1;
        c.V1 = 0x80000000u;
        if (c.V0 == c.V1) {
            goto L8002B500;
        }
        c.V0 = mem.ReadU32(c.A1);
        c.V0 = c.V0 & 0x8000u;
        if (c.V0 == 0u) {
            goto L8002B548;
        }
        L8002B500: ;
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x9C0u;
        c.A1 = mem.ReadU32(c.A1);
        c.RA = 0x8002B514u;
        c.S0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        L8002B514: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x9DCu;
        c.A1 = c.S0;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x158u));
        c.V1 = c.S0 << 4;
        c.V1 = c.V1 + c.V0;
        c.A2 = mem.ReadU32(c.V1);
        c.RA = 0x8002B53Cu;
        c.S0 = c.S0 + 0x1u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0(c, m);
        c.V0 = (int)c.S0 < 7 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L8002B514;
        }
        L8002B548: ;
        c.RA = mem.ReadU32((c.SP + 0x28u));
        c.S5 = mem.ReadU32((c.SP + 0x24u));
        c.S4 = mem.ReadU32((c.SP + 0x20u));
        c.S3 = mem.ReadU32((c.SP + 0x1Cu));
        c.S2 = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x30u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B570(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.A2 = c.A0;
        c.V1 = 0x80040000u;
        c.V1 = c.V1 - 0x178u;
        c.V0 = c.A2 << 2;
        c.V1 = c.V0 + c.V1;
        c.A3 = mem.ReadU32(c.V1);
        c.A0 = c.A1;
        if (c.A0 == c.A3) {
            goto L8002B610;
        }
        if (c.A0 == 0u) {
            c.V0 = 0x00FF0000u;
            goto L8002B5D8;
        }
        c.V0 = 0x00FF0000u;
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x17Cu));
        c.V0 = c.V0 | 0xFFFFu;
        mem.WriteU32(c.V1, c.A0);
        c.A0 = mem.ReadU32(c.A1);
        c.V1 = c.A2 + 0x10u;
        c.A0 = c.A0 & c.V0;
        c.V0 = 0u | 0x0001u;
        c.V0 = c.V0 << (int)(c.V1 & 31u);
        c.V1 = 0x00800000u;
        c.V0 = c.V0 | c.V1;
        c.A0 = c.A0 | c.V0;
        mem.WriteU32(c.A1, c.A0);
        goto L8002B610;
        L8002B5D8: ;
        c.A1 = 0x80040000u;
        c.A1 = mem.ReadU32((c.A1 - 0x17Cu));
        c.V0 = c.V0 | 0xFFFFu;
        mem.WriteU32(c.V1, 0u);
        c.V1 = mem.ReadU32(c.A1);
        c.A0 = c.A2 + 0x10u;
        c.V1 = c.V1 & c.V0;
        c.V0 = 0x00800000u;
        c.V1 = c.V1 | c.V0;
        c.V0 = 0u | 0x0001u;
        c.V0 = c.V0 << (int)(c.A0 & 31u);
        c.V0 = ~(0u | c.V0);
        c.V1 = c.V1 & c.V0;
        mem.WriteU32(c.A1, c.V1);
        L8002B610: ;
        c.V0 = c.A3;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B618(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x8u;
        if (c.A1 == 0u) {
            c.V0 = c.A1 - 0x1u;
            goto L8002B638;
        }
        c.V0 = c.A1 - 0x1u;
        c.V1 = 0xFFFFFFFFu;
        L8002B628: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU32(c.A0, 0u);
        c.V0 = c.V0 - 0x1u;
        if (c.V0 != c.V1) {
            c.A0 = c.A0 + 0x4u;
            goto L8002B628;
        }
        c.A0 = c.A0 + 0x4u;
        L8002B638: ;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void startIntrVSync_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x18u;
        c.A0 = 0x80040000u;
        c.A0 = c.A0 - 0x154u;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0x130u));
        c.V0 = 0u | 0x0107u;
        mem.WriteU32((c.SP + 0x10u), c.RA);
        mem.WriteU32(c.V1, c.V0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x134u), 0u);
        c.RA = 0x8002B674u;
        c.A1 = 0u | 0x0008u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B744(c, m);
        c.A1 = 0x80030000u;
        c.A1 = c.A1 - 0x4964u;
        c.RA = 0x8002B684u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.InterruptCallback_movie(c, m);
        c.V0 = 0x80030000u;
        c.V0 = c.V0 - 0x48E8u;
        c.RA = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x18u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B69C(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x134u));
        c.SP = c.SP - 0x20u;
        mem.WriteU32((c.SP + 0x14u), c.S1);
        c.S1 = 0u;
        mem.WriteU32((c.SP + 0x10u), c.S0);
        c.S0 = 0x80040000u;
        c.S0 = c.S0 - 0x154u;
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.V0 = c.V0 + 0x1u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x134u), c.V0);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x134u));
        L8002B6D4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32(c.S0);
        if (c.V0 == 0u) {
            c.S0 = c.S0 + 0x4u;
            goto L8002B6F0;
        }
        c.S0 = c.S0 + 0x4u;
        c.RA = 0x8002B6F0u;
        Dispatcher.Call(c, m, c.V0);
        L8002B6F0: ;
        c.S1 = c.S1 + 0x1u;
        c.V0 = (int)c.S1 < 8 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L8002B6D4;
        }
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.S1 = mem.ReadU32((c.SP + 0x14u));
        c.S0 = mem.ReadU32((c.SP + 0x10u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B718(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0x154u;
        c.A0 = c.A0 << 2;
        c.A0 = c.A0 + c.V0;
        c.V0 = mem.ReadU32(c.A0);
        if (c.A1 == c.V0) {
            goto L8002B73C;
        }
        mem.WriteU32(c.A0, c.A1);
        L8002B73C: ;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B744(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x8u;
        if (c.A1 == 0u) {
            c.V0 = c.A1 - 0x1u;
            goto L8002B764;
        }
        c.V0 = c.A1 - 0x1u;
        c.V1 = 0xFFFFFFFFu;
        L8002B754: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU32(c.A0, 0u);
        c.V0 = c.V0 - 0x1u;
        if (c.V0 != c.V1) {
            c.A0 = c.A0 + 0x4u;
            goto L8002B754;
        }
        c.A0 = c.A0 + 0x4u;
        L8002B764: ;
        c.SP = c.SP + 0x8u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void VSync_movie(CpuContext c, IMemory m) => RecompOne.Runtime.Sdk.LibEtc.VSync(c, m);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B8B8(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.SP = c.SP - 0x20u;
        c.A1 = c.A1 << 15;
        mem.WriteU32((c.SP + 0x10u), c.A1);
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x134u));
        c.V0 = (int)c.V0 < (int)c.A0 ? 1u : 0u;
        if (c.V0 == 0u) {
            mem.WriteU32((c.SP + 0x18u), c.RA);
            goto L8002B944;
        }
        mem.WriteU32((c.SP + 0x18u), c.RA);
        c.V1 = 0xFFFFFFFFu;
        L8002B8E0: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        c.V0 = c.V0 - 0x1u;
        mem.WriteU32((c.SP + 0x10u), c.V0);
        c.V0 = mem.ReadU32((c.SP + 0x10u));
        if (c.V0 != c.V1) {
            goto L8002B92C;
        }
        c.A0 = 0x80020000u;
        c.A0 = c.A0 + 0x9ECu;
        c.RA = 0x8002B910u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0(c, m);
        c.RA = 0x8002B918u;
        c.A0 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B234(c, m);
        c.A0 = 0u | 0x0003u;
        c.RA = 0x8002B924u;
        c.A1 = 0u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B264(c, m);
        goto L8002B944;
        L8002B92C: ;
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0x134u));
        c.V0 = (int)c.V0 < (int)c.A0 ? 1u : 0u;
        if (c.V0 != 0u) {
            goto L8002B8E0;
        }
        L8002B944: ;
        c.RA = mem.ReadU32((c.SP + 0x18u));
        c.SP = c.SP + 0x20u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002B954(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.V0 = 0x80040000u;
        c.V0 = c.V0 - 0xE8u;
        c.V1 = 0x800A0000u;
        c.V1 = c.V1 + 0x5E60u;
        L8002B964: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        mem.WriteU32(c.V0, 0u);
        c.V0 = c.V0 + 0x4u;
        c.At = c.V0 < c.V1 ? 1u : 0u;
        if (c.At != 0u) {
            goto L8002B964;
        }
        c.V0 = 0x80040000u;
        c.V0 = mem.ReadU32((c.V0 - 0xF4u));
        c.V0 = c.V0 - 0x8u;
        c.T0 = 0x80000000u;
        c.SP = c.V0 | c.T0;
        c.A0 = 0x800A0000u;
        c.A0 = c.A0 + 0x5E60u;
        c.A0 = c.A0 << 3;
        c.A0 = c.A0 >> 3;
        c.V1 = 0x80040000u;
        c.V1 = mem.ReadU32((c.V1 - 0xF8u));
        c.A1 = c.V0 - c.V1;
        c.A1 = c.A1 - c.A0;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x114u), c.A1);
        c.A0 = c.A0 | c.T0;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x118u), c.A0);
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0xD8u), c.RA);
        c.GP = 0x80040000u;
        c.GP = c.GP - 0xF0u;
        c.FP = c.SP;
        c.RA = 0x8002B9E4u;
        c.A0 = c.A0 + 0x4u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002BAD4(c, m);
        c.RA = 0x80040000u;
        c.RA = mem.ReadU32((c.RA - 0xD8u));
        c.RA = 0x8002B9F8u;
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800209FC(c, m);
        Bios.Break(c, m);
        Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.__main_movie(c, m);
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void __main_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.T0 = 0x80040000u;
        c.T0 = mem.ReadU32((c.T0 - 0x11Cu));
        c.SP = c.SP - 0x10u;
        mem.WriteU32((c.SP + 0x4u), c.S0);
        mem.WriteU32((c.SP + 0x8u), c.S1);
        mem.WriteU32((c.SP + 0xCu), c.RA);
        if (c.T0 != 0u) {
            c.T0 = 0u | 0x0001u;
            goto L8002BA54;
        }
        c.T0 = 0u | 0x0001u;
        c.At = 0x80040000u;
        mem.WriteU32((c.At - 0x11Cu), c.T0);
        c.S0 = 0x80030000u;
        c.S0 = c.S0 - 0x451Cu;
        c.S1 = 0x00000000u;
        c.S1 = c.S1 + 0x0u;
        if (c.S1 == 0u) {
            goto L8002BA54;
        }
        L8002BA3C: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.T0 = mem.ReadU32(c.S0);
        c.S0 = c.S0 + 0x4u;
        {
        var _t8002BA44 = c.T0;
        c.RA = 0x8002BA4Cu;
        c.S1 = c.S1 - 0x1u;
        Dispatcher.Call(c, m, _t8002BA44);
        }
        if (c.S1 != 0u) {
            goto L8002BA3C;
        }
        L8002BA54: ;
        c.RA = mem.ReadU32((c.SP + 0xCu));
        c.S1 = mem.ReadU32((c.SP + 0x8u));
        c.S0 = mem.ReadU32((c.SP + 0x4u));
        c.SP = c.SP + 0x10u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void __do_global_dtors_movie(CpuContext c, IMemory m)
    {
        var mem = (PSMemory)m;
        c.T0 = 0x80040000u;
        c.T0 = mem.ReadU32((c.T0 - 0x11Cu));
        c.SP = c.SP - 0x10u;
        mem.WriteU32((c.SP + 0x4u), c.S0);
        mem.WriteU32((c.SP + 0x8u), c.S1);
        mem.WriteU32((c.SP + 0xCu), c.RA);
        if (c.T0 == 0u) {
            goto L8002BABC;
        }
        c.S0 = 0x80030000u;
        c.S0 = c.S0 - 0x451Cu;
        c.S1 = 0x00000000u;
        c.S1 = c.S1 + 0x0u;
        if (c.S1 == 0u) {
            goto L8002BABC;
        }
        L8002BAA4: ;
        RecompOne.Runtime.Interrupts.Poll(c, m);
        c.T0 = mem.ReadU32(c.S0);
        c.S0 = c.S0 + 0x4u;
        {
        var _t8002BAAC = c.T0;
        c.RA = 0x8002BAB4u;
        c.S1 = c.S1 - 0x1u;
        Dispatcher.Call(c, m, _t8002BAAC);
        }
        if (c.S1 != 0u) {
            goto L8002BAA4;
        }
        L8002BABC: ;
        c.RA = mem.ReadU32((c.SP + 0xCu));
        c.S1 = mem.ReadU32((c.SP + 0x8u));
        c.S0 = mem.ReadU32((c.SP + 0x4u));
        c.SP = c.SP + 0x10u;
        return;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void func_8002BAD4(CpuContext c, IMemory m)
    {
        c.T2 = 0x000000A0u;
        {
        var _t8002BAD8 = c.T2;
        c.T1 = 0x00000039u;
        Dispatcher.Call(c, m, _t8002BAD8);
        return;
        }
    }
}

public sealed class MovieDispatchTable : IOverlay
{
    public string Name => "movie";
    public int LbaStart => 802;
    public uint Base => 0x80020000u;
    public uint Size => 0x20000u;
    public IReadOnlyDictionary<uint, Action<CpuContext, IMemory>> Functions { get; } =
        new Dictionary<uint, Action<CpuContext, IMemory>>
        {
            [0x800209FCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800209FC,
            [0x80020A90u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020A90,
            [0x80020D58u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020D58,
            [0x80020DCCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020DCC,
            [0x80020E64u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020E64,
            [0x80020F98u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80020F98,
            [0x80021020u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021020,
            [0x80021164u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021164,
            [0x80021228u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021228,
            [0x80021274u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021274,
            [0x80021300u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021300,
            [0x80021310u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021310,
            [0x8002131Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002131C,
            [0x800213C0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.GetRCnt_movie,
            [0x800213F8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800213F8,
            [0x80021430u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021430,
            [0x80021468u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.ResetRCnt_movie,
            [0x800214A0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800214A0,
            [0x800214B0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DecDCTReset_movie,
            [0x800214E8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DecDCTGetEnv_movie,
            [0x80021574u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021574_movie,
            [0x800215D4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DecDCTBufSize_movie,
            [0x800215E0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DecDCTin_movie,
            [0x8002165Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002165C_movie,
            [0x8002167Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002167C,
            [0x8002169Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002169C,
            [0x800216BCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DecDCTinCallback_movie,
            [0x800216E0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800216E0,
            [0x80021704u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021704,
            [0x8002180Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002180C,
            [0x800218A0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800218A0,
            [0x80021930u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021930,
            [0x800219C8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800219C8,
            [0x80021A60u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021A60,
            [0x80021B94u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021B94,
            [0x80021BA0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021BA0,
            [0x80021BC4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021BC4,
            [0x80021C14u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021C14,
            [0x80021C44u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021C44,
            [0x80021F78u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80021F78,
            [0x80022354u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80022354,
            [0x80022568u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80022568,
            [0x800226C4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetGraphReverse_movie,
            [0x800227D8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetGraphDebug_movie,
            [0x80022844u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetGraphQueue_movie,
            [0x800228F0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800228F0,
            [0x80022900u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80022900_movie,
            [0x80022910u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DrawSyncCallback_movie,
            [0x8002296Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDispMask_movie,
            [0x80022A08u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DrawSync_movie,
            [0x80022A74u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80022A74,
            [0x80022B9Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.ClearImage_movie,
            [0x80022C30u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.LoadImage_movie,
            [0x80022C94u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StoreImage_movie,
            [0x80022CF8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.MoveImage_movie,
            [0x80022DBCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.ClearOTag_movie,
            [0x80022E74u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.ClearOTagR_movie,
            [0x80022F0Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DrawPrim_movie,
            [0x80022F6Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DrawOTag_movie,
            [0x80022FE0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.PutDrawEnv_movie,
            [0x800230A4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.GetDrawEnv_movie,
            [0x800230DCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800230DC,
            [0x80023500u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.GetDispEnv_movie,
            [0x80023538u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.GetODE_movie,
            [0x8002356Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetTexWindow_movie,
            [0x800235A8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDrawArea_movie,
            [0x8002362Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDrawOffset_movie,
            [0x80023670u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetPriority_movie,
            [0x80023698u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDrawMode_movie,
            [0x800236F0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDrawEnv_movie,
            [0x80023994u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023994,
            [0x800239F0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800239F0,
            [0x80023ABCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023ABC,
            [0x80023B88u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023B88,
            [0x80023BD0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023BD0,
            [0x80023C54u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023C54,
            [0x80023D10u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023D10,
            [0x80023D28u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023D28,
            [0x80023E10u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80023E10,
            [0x80024030u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024030,
            [0x80024284u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024284,
            [0x80024520u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024520,
            [0x8002454Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002454C,
            [0x80024564u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024564,
            [0x800245B4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800245B4,
            [0x80024600u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024600,
            [0x80024630u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024630,
            [0x80024654u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024654,
            [0x80024948u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024948,
            [0x80024C5Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024C5C_movie,
            [0x80024D98u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024D98,
            [0x80024EE0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024EE0,
            [0x80024F14u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80024F14,
            [0x80025080u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025080,
            [0x80025160u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025160,
            [0x8002518Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002518C,
            [0x8002519Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002519C,
            [0x800251ACu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDumpFnt_movie,
            [0x800251ECu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.FntLoad_movie,
            [0x80025290u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025290,
            [0x80025564u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025564_movie,
            [0x8002588Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002588C,
            [0x80025C74u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025C74,
            [0x80025C84u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80025C84,
            [0x80025C94u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.GetTPage_movie,
            [0x80025D5Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.GetClut_movie,
            [0x80025D74u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DumpTPage_movie,
            [0x80025E44u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DumpClut_movie,
            [0x80025E84u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.NextPrim_movie,
            [0x80025EA0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.IsEndPrim_movie,
            [0x80025EBCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.AddPrim_movie,
            [0x80025EF8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.AddPrims_movie,
            [0x80025F34u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CatPrim_movie,
            [0x80025F58u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.TermPrim_movie,
            [0x80025F70u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetSemiTrans_movie,
            [0x80025F98u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetShadeTex_movie,
            [0x80025FC0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetPolyF3_movie,
            [0x80025FD4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetPolyFT3_movie,
            [0x80025FE8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetPolyG3_movie,
            [0x80025FFCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetPolyGT3_movie,
            [0x80026010u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetPolyF4_movie,
            [0x80026024u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetPolyFT4_movie,
            [0x80026038u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetPolyG4_movie,
            [0x8002604Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetPolyGT4_movie,
            [0x80026060u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetSprt8_movie,
            [0x80026074u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetSprt16_movie,
            [0x80026088u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetSprt_movie,
            [0x8002609Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetTile1_movie,
            [0x800260B0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetTile8_movie,
            [0x800260C4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetTile16_movie,
            [0x800260D8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetTile_movie,
            [0x800260ECu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetLineF2_movie,
            [0x80026100u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetLineG2_movie,
            [0x80026114u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetLineF3_movie,
            [0x80026134u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetLineG3_movie,
            [0x80026154u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetLineF4_movie,
            [0x80026174u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetLineG4_movie,
            [0x80026194u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetBlockFill_movie,
            [0x800261A8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800261A8,
            [0x800261C4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.MargePrim_movie,
            [0x800261FCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DumpDrawEnv_movie,
            [0x8002637Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DumpDispEnv_movie,
            [0x80026428u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.LoadTPage_movie,
            [0x80026514u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.LoadClut_movie,
            [0x8002657Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002657C,
            [0x8002663Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetDefDispEnv_movie,
            [0x80026678u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdInit_movie,
            [0x80026708u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026708,
            [0x80026730u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026730,
            [0x80026758u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026758,
            [0x80026780u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026780,
            [0x80026790u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdRead2_movie,
            [0x80026824u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StSetStream_movie,
            [0x800268ACu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800268AC,
            [0x80026B94u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026B94,
            [0x80026BB8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026BB8,
            [0x80026EACu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026EAC,
            [0x80026F58u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80026F58,
            [0x80027214u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027214,
            [0x80027280u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027280_movie,
            [0x800272B4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800272B4,
            [0x800272C4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800272C4_movie,
            [0x800272D0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800272D0,
            [0x800272E4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800272E4,
            [0x800272F4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdReset_movie,
            [0x80027360u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdFlush_movie,
            [0x80027380u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdSetDebug_movie,
            [0x80027398u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdComstr_movie,
            [0x800273D0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdIntstr_movie,
            [0x80027408u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027408,
            [0x80027428u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027428,
            [0x80027448u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027448,
            [0x80027460u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027460,
            [0x80027478u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027478,
            [0x80027490u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027490,
            [0x800275D8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800275D8,
            [0x80027714u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027714,
            [0x80027868u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdMix_movie,
            [0x8002788Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdGetSector_movie,
            [0x800278B0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdDataCallback_movie,
            [0x800278D4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdDataSync_movie,
            [0x800278F4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800278F4,
            [0x80027914u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027914,
            [0x80027994u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CdIntToPos_movie,
            [0x80027A98u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027A98,
            [0x80027B18u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80027B18,
            [0x8002805Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002805C,
            [0x800282E0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800282E0,
            [0x800285B0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800285B0,
            [0x80028A18u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CD_vol_movie,
            [0x80028AA0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028AA0,
            [0x80028BB0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028BB0,
            [0x80028C98u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CD_initvol_movie,
            [0x80028D8Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028D8C,
            [0x80028DFCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80028DFC,
            [0x8002910Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002910C_movie,
            [0x80029488u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029488,
            [0x80029580u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029580,
            [0x80029838u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029838,
            [0x800299A4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_800299A4,
            [0x80029A84u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029A84,
            [0x80029A94u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029A94,
            [0x80029B74u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029B74,
            [0x80029CE0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CE0,
            [0x80029CF0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_80029CF0,
            [0x8002A668u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A668,
            [0x8002A69Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A69C,
            [0x8002A828u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.init_ring_status_movie,
            [0x8002A868u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StSetMask_movie,
            [0x8002A888u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StSetRing_movie,
            [0x8002A8B8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StClearRing_movie,
            [0x8002A918u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StGetNext_movie,
            [0x8002A9DCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002A9DC,
            [0x8002AA44u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StFreeRing_movie,
            [0x8002AB00u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.ResetCallback_movie,
            [0x8002AB30u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.InterruptCallback_movie,
            [0x8002AB60u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.DMACallback_movie,
            [0x8002AB90u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSyncCallback_movie,
            [0x8002ABC4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSyncCallbacks_movie,
            [0x8002ABF4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.StopCallback_movie,
            [0x8002AC24u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.RestartCallback_movie,
            [0x8002AC54u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.CheckCallback_movie,
            [0x8002AC64u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.GetIntrMask_movie,
            [0x8002AC7Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.SetIntrMask_movie,
            [0x8002AC98u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002AC98,
            [0x8002AD74u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002AD74,
            [0x8002AF5Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002AF5C,
            [0x8002B0B0u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B0B0,
            [0x8002B160u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B160,
            [0x8002B1E8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B1E8,
            [0x8002B214u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.EnterCriticalSection_movie,
            [0x8002B224u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B224,
            [0x8002B234u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B234,
            [0x8002B244u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B244_movie,
            [0x8002B254u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.ExitCriticalSection_movie,
            [0x8002B264u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B264,
            [0x8002B274u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B274,
            [0x8002B284u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B284,
            [0x8002B294u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B294,
            [0x8002B2A4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.PadInit_movie,
            [0x8002B2F4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.PadRead_movie,
            [0x8002B324u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.PadStop_movie,
            [0x8002B344u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B344,
            [0x8002B354u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B354,
            [0x8002B364u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B364,
            [0x8002B370u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B370,
            [0x8002B38Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B38C,
            [0x8002B39Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.startIntrDMA_movie,
            [0x8002B3ECu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B3EC,
            [0x8002B570u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B570,
            [0x8002B618u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B618,
            [0x8002B644u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.startIntrVSync_movie,
            [0x8002B69Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B69C,
            [0x8002B718u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B718,
            [0x8002B744u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B744,
            [0x8002B770u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.VSync_movie,
            [0x8002B8B8u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B8B8,
            [0x8002B954u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002B954,
            [0x8002B9FCu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.__main_movie,
            [0x8002BA6Cu] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.__do_global_dtors_movie,
            [0x8002BAD4u] = Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap_movie.func_8002BAD4,
        };
}
