using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RecompOne.Runtime.Memory;

namespace RecompOne.Runtime.Hle;

// Diagnostic only. No decisions in the renderer depend on these observations.
public static class DbzTriangles172
{
    private const int Size = 23, Tiles = Size * Size, Frames = 24, Slots = 4;
    private struct Triangle
    {
        public bool Rejected, Emitted, Flushed;
        public int Order, Batch, Count, TargetX, TargetY, Margin, Scale;
        public int X0, Y0, X1, Y1;
        public bool Depth, Stamp, Layer, Legacy;
        public HleVertex A, B, C;
        public PrimFlags Flags;
        public HleDrawEnv Env;
        public (float X, float Y, float W) GA, GB, GC;
        public float Page, Clut;
    }
    private struct Tile
    {
        public bool Marked, Linked;
        public uint Packet, Ot, Tag, W0, W1, W2, W3, W4, W5, W6, W7, W8;
        public int Count, Visits, VisitOrder, PacketWords;
        public uint SeenTag, SeenCommand;
    }
    private sealed class Frame
    {
        public long Id, GridFrame;
        public string Mode = "";
        public int Order, Batch;
        public bool Complete;
        public readonly Tile[] T = new Tile[Tiles];
        public readonly Triangle[] Tr = new Triangle[Tiles * Slots];
    }
    private static readonly object Gate = new();
    private static readonly Frame[] History = Enumerable.Range(0, Frames).Select(_ => new Frame()).ToArray();
    private static readonly Dictionary<uint, int> Packets = new(Tiles);
    private static Frame? Current;
    private static long Serial;
    private static int Dumps;
    private static volatile bool Enabled;

    private static readonly bool Diagnostics = Environment.GetEnvironmentVariable("DBZ_DIAG") == "1";
    public static long Begin(string mode, long gridFrame)
    {
        if (!Diagnostics) return 0;
        lock (Gate)
        {
            if (Current != null && Current.Mode != mode)
                foreach (var old in History) old.Id = 0;
            var f = History[(int)(++Serial % Frames)];
            // gridFrame follows the original grid diagnostic's own frame numbering.
            f.Id = Serial; f.Mode = mode; f.Order = f.Batch = 0; f.Complete = false;
            Array.Clear(f.T); Array.Clear(f.Tr);
            f.GridFrame = gridFrame;
            Packets.Clear(); Current = f; Enabled = true;
            return f.Id;
        }
    }
    public static void Stop()
    {
        lock (Gate)
        {
            Enabled = false; Current = null; Packets.Clear();
            foreach (var f in History) f.Id = 0;
        }
    }
    public static void End()
    {
        lock (Gate) if (Current != null) Current.Complete = true;
    }
    public static void Mark(IMemory mem, uint packet, uint ot, uint row, uint col)
    {
        if (!Enabled || row >= Size || col >= Size) return;
        lock (Gate)
        {
            if (Current == null) return;
            int i = (int)row * Size + (int)col;
            ref var t = ref Current.T[i];
            t.Marked = true; t.Packet = packet; t.Ot = ot;
            t.Tag = mem.ReadU32(packet);
            t.W0 = mem.ReadU32(packet+4u); t.W1 = mem.ReadU32(packet+8u); t.W2 = mem.ReadU32(packet+12u);
            t.W3 = mem.ReadU32(packet+16u); t.W4 = mem.ReadU32(packet+20u); t.W5 = mem.ReadU32(packet+24u);
            t.W6 = mem.ReadU32(packet+28u); t.W7 = mem.ReadU32(packet+32u); t.W8 = mem.ReadU32(packet+36u);
            Packets[(packet+4u) & RecompOne.Runtime.Runtime.RamWordMask] = i;
        }
    }
    public static void Linked(IMemory mem, uint packet, uint row, uint col)
    {
        if (!Enabled || row >= Size || col >= Size) return;
        lock (Gate)
        {
            if (Current == null) return;
            ref var t = ref Current.T[(int)row * Size + (int)col];
            if (t.Marked && t.Packet == packet) { t.Tag = mem.ReadU32(packet); t.Linked = true; }
        }
    }
    public static void Visit(IMemory mem, uint address, uint header, int count)
    {
        if (!Enabled || GpuHle.WideAspect <= 0f) return;
        lock (Gate)
        {
            var f = Current;
            if (f == null || !Packets.TryGetValue(address & RecompOne.Runtime.Runtime.RamWordMask, out int i)) return;
            ref var t = ref f.T[i];
            t.Visits++; t.VisitOrder = ++f.Order; t.PacketWords=count; t.SeenTag=header;
            t.SeenCommand=count>0 ? mem.ReadU32(address) : 0u;
        }
    }
    public static long Forward(uint command, in HleVertex a, in HleVertex b, in HleVertex c,
        in PrimFlags flags, in HleDrawEnv env, bool rejected)
    {
        if (!Enabled || command == 0u || GpuHle.WideAspect <= 0f) return 0;
        lock (Gate)
        {
            var f = Current;
            if (f == null || !Packets.TryGetValue(command & RecompOne.Runtime.Runtime.RamWordMask, out int i)) return 0;
            ref var tile = ref f.T[i];
            int half = tile.Count++;
            if (half >= Slots) return 0;
            int index = i * Slots + half;
            f.Tr[index] = new Triangle { A=a, B=b, C=c, Flags=flags, Env=env, Rejected=rejected, Order=++f.Order };
            return (f.Id << 16) | (uint)index;
        }
    }
    private static Frame? Locate(long token)
    {
        long id = token >> 16;
        if (id <= 0) return null;
        var f = History[(int)(id % Frames)];
        return f.Id == id && (token & 65535) < Tiles * Slots ? f : null;
    }
    public static void Emitted(long token, (float X,float Y,float W) a, (float X,float Y,float W) b,
        (float X,float Y,float W) c, float page, float clut)
    {
        if (token == 0) return;
        lock (Gate)
        {
            var f = Locate(token); if (f == null) return;
            ref var t = ref f.Tr[(int)(token & 65535)];
            t.Emitted = true; t.GA=a; t.GB=b; t.GC=c; t.Page=page; t.Clut=clut;
        }
    }
    public static void Flushed(List<long> tokens, int count, int x0,int y0,int x1,int y1,
        int tx,int ty,int margin,int scale,bool depth,bool stamp,bool layer,bool legacy)
    {
        if (tokens.Count == 0) return;
        lock (Gate)
        {
            // A batch can include the last commands of a previous frame. Each token carries its frame identity.
            long previous = 0; int batch = 0;
            foreach (long token in tokens)
            {
                var f = Locate(token); if (f == null) continue;
                if (f.Id != previous) { previous=f.Id; batch=++f.Batch; }
                ref var t = ref f.Tr[(int)(token & 65535)];
                t.Flushed=true; t.Batch=batch; t.Count=count; t.X0=x0; t.Y0=y0; t.X1=x1; t.Y1=y1;
                t.TargetX=tx; t.TargetY=ty; t.Margin=margin; t.Scale=scale;
                t.Depth=depth; t.Stamp=stamp; t.Layer=layer; t.Legacy=legacy;
            }
        }
    }
    private static string Vertex(in HleVertex v) => FormattableString.Invariant($"{v.X:R},{v.Y:R},{v.Z:R},{v.U:R},{v.V:R},{v.R},{v.G},{v.B},{(v.HasGteZ?1:0)},{(v.Native?1:0)}");
    private static string GlVertex((float X,float Y,float W) v) => FormattableString.Invariant($"{v.X:R},{v.Y:R},{v.W:R}");
    public static void Dump(long[] wanted)
    {
        if (GpuHle.WideAspect <= 0f) return;
        // Clone under lock, then format outside it. Nothing is written during normal combat.
        (long Id,long Grid,string Mode,bool Complete,Tile[] T,Triangle[] Tr)[] copies;
        int dump;
        lock (Gate)
        {
            dump = ++Dumps;
            copies = History.Where(f=>f.Id>0 && (wanted.Length == 0 || Array.IndexOf(wanted, f.Id) >= 0)).OrderByDescending(f=>f.Id).Take(wanted.Length == 0 ? 5 : wanted.Length)
                .Select(f=>(f.Id,f.GridFrame,f.Mode,f.Complete,(Tile[])f.T.Clone(),(Triangle[])f.Tr.Clone())).ToArray();
        }
        var sb = new StringBuilder();
        sb.AppendLine($"[TRI172] CAPTURE {dump} frames={copies.Length}");
        foreach (var f in copies)
        {
            int marked=0, linked=0, visited=0, forwarded=0, rejected=0, emitted=0, flushed=0, overflow=0;
            sb.AppendLine($"[TRI172] FRAME {f.Grid} serial={f.Id} mode={f.Mode} complete={(f.Complete?1:0)}");
            for (int i=0;i<Tiles;i++)
            {
                var t=f.T[i]; if (!t.Marked) continue;
                marked++; if(t.Linked) linked++; if(t.Visits>0) visited++; overflow+=Math.Max(0,t.Count-Slots);
                sb.AppendLine($"[TRI172] TILE row={i/Size} col={i%Size} packet={t.Packet:X8} ot={t.Ot:X8} tag={t.Tag:X8} linked={(t.Linked?1:0)} visits={t.Visits} visitOrder={t.VisitOrder} packetWords={t.PacketWords} seenTag={t.SeenTag:X8} seenCmd={t.SeenCommand:X8} calls={t.Count} words={t.W0:X8},{t.W1:X8},{t.W2:X8},{t.W3:X8},{t.W4:X8},{t.W5:X8},{t.W6:X8},{t.W7:X8},{t.W8:X8}");
                for(int h=0;h<Math.Min(t.Count,Slots);h++)
                {
                    var v=f.Tr[i*Slots+h]; forwarded++; if(v.Rejected) rejected++; if(v.Emitted) emitted++; if(v.Flushed) flushed++;
                    var e=v.Env; var p=v.Flags;
                    sb.AppendLine(FormattableString.Invariant($"[TRI172] TRI half={h} order={v.Order} reject={(v.Rejected?1:0)} emit={(v.Emitted?1:0)} flush={(v.Flushed?1:0)} abc={Vertex(v.A)};{Vertex(v.B)};{Vertex(v.C)} tex={(p.Textured?1:0)} semi={(p.SemiTrans?1:0)} raw={(p.RawTexture?1:0)} gouraud={(p.Gouraud?1:0)} tpage={p.TPage:X4} clut={p.Clut:X4} env={e.ClipX0},{e.ClipY0},{e.ClipX1},{e.ClipY1} tw={e.TwMaskX},{e.TwMaskY},{e.TwOffX},{e.TwOffY} mask={(e.SetMask?1:0)},{(e.CheckMask?1:0)} gl={GlVertex(v.GA)};{GlVertex(v.GB)};{GlVertex(v.GC)} glpage={v.Page:R} glclut={v.Clut:R} batch={v.Batch} verts={v.Count} scissor={v.X0},{v.Y0},{v.X1},{v.Y1} target={v.TargetX},{v.TargetY},{v.Margin},{v.Scale} depth={(v.Depth?1:0)} stamp={(v.Stamp?1:0)} layer={(v.Layer?1:0)} legacy={(v.Legacy?1:0)}"));
                }
            }
            sb.AppendLine($"[TRI172] SUMMARY marked={marked} linked={linked} visited={visited} forwarded={forwarded} rejected={rejected} emitted={emitted} flushed={flushed} overflow={overflow}");
        }
        sb.AppendLine($"[TRI172] CAPTURE END {dump}");
        Console.Write(sb.ToString());
    }
}
