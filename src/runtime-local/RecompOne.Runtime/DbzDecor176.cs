using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using RecompOne.Runtime.Memory;

namespace RecompOne.Runtime.Hle;

// Native model diagnostics and targeted visibility fixes, V177/V178.
// The depth prepass only reads model data and GTE state.
public static class DbzDecor176
{
    private const int History = 24, MaxFaces = 4096, MaxTriangles = 8192, MaxSaved = 60;
    private struct Face
    {
        public uint Model, Caller, Source, Site, Packet, Cutoff, EffectiveCutoff, Flag, Ot, Tag, Command, SeenTag;
        public int N, Nclip, Depth, VisitOrder, Visits, Calls, Submitted;
        public uint P0, P1, P2, P3;
        public uint S0, S1, S2, S3, Z0, Z1, Z2, Z3;
        public uint D0, D1, D2, D3;
    }
    private struct Tri
    {
        public int Face, Order;
        public bool Rejected, Emitted, Depth;
        public HleVertex A, B, C;
        public PrimFlags Flags;
        public HleDrawEnv Env;
        public int Ax, Ay, Bx, By, Cx, Cy;
        public (float X, float Y, float W) GA, GB, GC;
    }
    private sealed class Frame
    {
        public long Id, Grid;
        public uint Model, Caller, Cutoff, EffectiveCutoff;
        public int Pending, Order, Overflow, Orphan;
        public string Mode = "";
        public readonly List<Face> Faces = new(256);
        public readonly List<Tri> Tris = new(512);
        public readonly Dictionary<uint,int> Packets = new(256);
    }
    private static readonly Frame[] Frames = Enumerable.Range(0, History).Select(_ => new Frame()).ToArray();
    private static readonly object Gate = new();
    private static readonly HashSet<long> Saved = new();
    private static Frame? Current;
    private static long Sequence;
    private static int Dumps;
    private static uint Key(uint address) => address & RecompOne.Runtime.Runtime.RamWordMask;
    private static int CapRecoveries177;
    // Only the two cloned model projection routines call these helpers.
    public static bool IsCapCandidate177(IMemory mem, uint a, uint b, uint c, uint d, int first)
    {
        if (GpuHle.WideAspect <= 0f || first < -3 || first > 1) return false;
        if (SceneryLab.Wall(mem,a,b,c,d,first)) return true;
        int y = unchecked((short)mem.ReadU16(a+2u));
        return y < 0 && y == unchecked((short)mem.ReadU16(b+2u)) &&
            y == unchecked((short)mem.ReadU16(c+2u)) && y == unchecked((short)mem.ReadU16(d+2u));
    }
    public static uint CapResult177(IMemory mem, uint sp, uint original, uint flags)
    {
        // Reject saturated / invalid projection. Preserve normal OT and screen tests.
        if ((flags & 0x80000000u) != 0u) return original;
        uint b = mem.ReadU32(mem.ReadU32(sp+0x14u));
        uint c = mem.ReadU32(mem.ReadU32(sp+0x18u));
        uint d = mem.ReadU32(mem.ReadU32(sp+0x1Cu));
        int bx = unchecked((short)b), by = unchecked((short)(b>>16));
        int cx = unchecked((short)c), cy = unchecked((short)(c>>16));
        int dx = unchecked((short)d), dy = unchecked((short)(d>>16));
        int second = (dx-bx)*(cy-by)-(dy-by)*(cx-bx);
        int first = unchecked((int)original);
        if (second <= 1 || first+second <= 1) return original;
        if (System.Threading.Interlocked.Increment(ref CapRecoveries177) <= 64)
            Console.WriteLine($"[DECOR177] cap first={first} second={second} xy={bx},{by};{cx},{cy};{dx},{dy}");
        return (uint)(first+second);
    }
    // V178: read-only depth prepass for the two static scenery callers.
    // The model stream is a count of groups, then (count,type) and packed faces.
    // Only the three layouts observed in the V177 traces are enabled.
    // A compact model straddling the old far cutoff is allowed through as a whole;
    // the real AVSZ, NCLIP, screen tests and OT index remain those of the original routine.
    private static int DepthRecoveries178;
    public static uint StaticCutoff178(IMemory mem, uint model, uint cutoff, uint caller)
    {
        if (GpuHle.WideAspect <= 0f || (caller != 0x80040094u && caller != 0x800401E8u) ||
            cutoff == 0u || cutoff >= 2046u) return cutoff;
#if SCENE_TEST
        if (SceneryLab.Mode=="native-depth") return cutoff;
#endif
        uint ramSize = RecompOne.Runtime.Runtime.RamSize;
        uint physical = model & 0x1FFFFFFFu;
        if ((model & 3u) != 0u || ramSize < 4u || physical >= ramSize - 4u) return cutoff;
        uint groups = mem.ReadU32(model);
        if (groups == 0u || groups > 64u) return cutoff;
        uint r = RecompOne.Runtime.Gte.ReadControl(3);
        int r31 = unchecked((short)r), r32 = unchecked((short)(r >> 16));
        int r33 = unchecked((short)RecompOne.Runtime.Gte.ReadControl(4));
        int tz = unchecked((int)RecompOne.Runtime.Gte.ReadControl(7));
        int zsf3 = unchecked((short)RecompOne.Runtime.Gte.ReadControl(29));
        int zsf4 = unchecked((short)RecompOne.Runtime.Gte.ReadControl(30));
        // Both game's GTE initializers use these exact scale factors.
        if (zsf3 != 341 || zsf4 != 256) return cutoff;
        int limit = 2048 - (int)cutoff;
        int nearest = int.MaxValue, farthest = 0, total = 0;
        uint p = model + 4u;
        for (uint group = 0; group < groups; group++)
        {
            uint off = p & 0x1FFFFFFFu;
            if (off > ramSize - 4u) return cutoff;
            int count = mem.ReadU16(p);
            int type = mem.ReadU16(p + 2u) & 7;
            p += 4u;
            if (count == 0) continue;
            int stride, vertices;
            switch (type)
            {
                case 1: stride = 52; vertices = 4; break;
                case 2: stride = 60; vertices = 3; break;
                case 3: stride = 76; vertices = 4; break;
                default: return cutoff;
            }
            total += count;
            if (total > 512 || (ulong)(p & 0x1FFFFFFFu) + (ulong)count * (uint)stride > ramSize)
                return cutoff;
            for (int face = 0; face < count; face++, p += (uint)stride)
            {
                long sum = 0;
                for (int v = 0; v < vertices; v++)
                {
                    uint a = p + (uint)(v * 8);
                    int x = unchecked((short)mem.ReadU16(a));
                    int y = unchecked((short)mem.ReadU16(a + 2u));
                    int z = unchecked((short)mem.ReadU16(a + 4u));
                    long cameraZ = (((long)tz << 12) + (long)r31*x + (long)r32*y + (long)r33*z) >> 12;
                    // Leave near-plane or saturated models completely on the original path.
                    if (cameraZ <= 0 || cameraZ > 65535) return cutoff;
                    sum += cameraZ;
                }
                int depth = (int)((sum * (vertices == 3 ? zsf3 : zsf4)) >> 12);
                if (depth < 2 || depth >= 2048) return cutoff;
                nearest = Math.Min(nearest, depth); farthest = Math.Max(farthest, depth);
                // Bound the change to compact scenery, not large or unusual meshes.
                if (farthest - nearest > 128) return cutoff;
            }
        }
        if (total == 0 || nearest > limit || farthest <= limit) return cutoff;
        // Extend the threshold only to the farthest original face of this model.
        uint effective = (uint)(2048 - farthest);
        if (System.Threading.Interlocked.Increment(ref DepthRecoveries178) <= 64)
            Console.WriteLine($"[DECOR178] model={model:X8} caller={caller:X8} faces={total} avsz={nearest}..{farthest} cutoff={cutoff}->{effective}");
        return effective;
    }
    private static readonly bool Diagnostics = Environment.GetEnvironmentVariable("DBZ_DIAG") == "1";
    public static void BeginFrame()
    {
#if SCENE_TEST
        SceneryLab.Reset();
        ContactAudit.Begin();
#endif
        if (!Diagnostics) return;
        if (GpuHle.WideAspect <= 0f) return;
        lock (Gate)
        {
            var f = Frames[(int)(++Sequence % History)];
            f.Id = Sequence; f.Grid = 0; f.Model = f.Caller = f.Cutoff = f.EffectiveCutoff = 0;
            f.Pending = -1; f.Order = f.Overflow = f.Orphan = 0; f.Mode = "";
            f.Faces.Clear(); f.Tris.Clear(); f.Packets.Clear(); Current = f;
        }
    }
    public static void BindGrid(long grid, string mode)
    {
        if (GpuHle.WideAspect <= 0f) return;
        lock (Gate) if (Current != null) { Current.Grid = grid; Current.Mode = mode; }
    }
    public static void BeginModel(uint model, uint cutoff, uint caller, uint effectiveCutoff)
    {
        SceneryLab.Static = caller is 0x80040094u or 0x800401E8u;
        if (GpuHle.WideAspect <= 0f) return;
        lock (Gate) if (Current != null)
        {
            Current.Model = model; Current.Cutoff = cutoff; Current.EffectiveCutoff = effectiveCutoff; Current.Caller = caller; Current.Pending = -1;
        }
    }
    // The eight verified projection sites use contiguous 8-byte SVECTORs.
    // On positive NCLIP, XY output is written to a packet at +8 with a known stride.
    // On rejected faces no valid packet output or OT exists; retain the first three GTE XYs only.
    public static void Project(IMemory mem, uint source, uint packet, uint sp, uint site, int n, int stride, uint result)
    {
        if (GpuHle.WideAspect <= 0f) return;
#if SCENE_TEST
        SceneryLab.Capture(mem,source,packet,n,stride,result);
        ContactAudit.Project(mem,source,packet,n,stride,result);
#endif
        lock (Gate)
        {
            var f = Current; if (f == null) return;
            f.Pending = -1;
            if (f.Faces.Count >= MaxFaces) { f.Overflow++; return; }
            var v = new Face { Model=f.Model, Caller=f.Caller, Cutoff=f.Cutoff, EffectiveCutoff=f.EffectiveCutoff, Source=source,
                Packet=packet, Site=site, N=n, Nclip=unchecked((int)result), Depth=-1, Flag=mem.ReadU32(sp+0x38u) };
            v.S0=mem.ReadU32(source); v.Z0=mem.ReadU16(source+4u);
            v.S1=mem.ReadU32(source+8u); v.Z1=mem.ReadU16(source+12u);
            v.S2=mem.ReadU32(source+16u); v.Z2=mem.ReadU16(source+20u);
            if(n==4) { v.S3=mem.ReadU32(source+24u); v.Z3=mem.ReadU16(source+28u); }
            if(v.Nclip>0)
            {
                v.Depth=unchecked((int)mem.ReadU32(sp+0x34u));
                v.P0=mem.ReadU32(packet+8u); v.P1=mem.ReadU32(packet+8u+(uint)stride);
                v.P2=mem.ReadU32(packet+8u+(uint)(stride*2));
                if(n==4) v.P3=mem.ReadU32(packet+8u+(uint)(stride*3));
                v.D0=n==4?RecompOne.Runtime.Gte.Read(16):RecompOne.Runtime.Gte.Read(17);
                v.D1=n==4?RecompOne.Runtime.Gte.Read(17):RecompOne.Runtime.Gte.Read(18);
                v.D2=n==4?RecompOne.Runtime.Gte.Read(18):RecompOne.Runtime.Gte.Read(19);
                if(n==4) v.D3=RecompOne.Runtime.Gte.Read(19);
            }
            else
            {
                v.P0=RecompOne.Runtime.Gte.Read(12); v.P1=RecompOne.Runtime.Gte.Read(13); v.P2=RecompOne.Runtime.Gte.Read(14);
                v.D0=RecompOne.Runtime.Gte.Read(17); v.D1=RecompOne.Runtime.Gte.Read(18); v.D2=RecompOne.Runtime.Gte.Read(19);
            }
            f.Pending=f.Faces.Count; f.Faces.Add(v);
        }
    }
    public static void Submit(IMemory mem, uint packet, uint ot)
    {
        if (GpuHle.WideAspect <= 0f) return;
#if SCENE_TEST
        ContactAudit.Submit();
#endif
        lock (Gate)
        {
            var f=Current; if(f==null) return;
            int i=f.Pending; f.Pending=-1;
            if(i<0 || i>=f.Faces.Count || f.Faces[i].Packet!=packet) { f.Orphan++; return; }
            var v=f.Faces[i]; v.Submitted=1; v.Ot=ot; v.Tag=mem.ReadU32(packet); v.Command=mem.ReadU32(packet+4u);
            f.Faces[i]=v; f.Packets[Key(packet+4u)]=i;
        }
    }
    public static void Visit(uint command, uint header, int count)
    {
        if (GpuHle.WideAspect <= 0f || count<=0) return;
        lock(Gate)
        {
            var f=Current; if(f==null) return;
            int order=++f.Order;
            if(!f.Packets.TryGetValue(Key(command),out int i)) return;
            var v=f.Faces[i]; v.Visits++; v.VisitOrder=order; v.SeenTag=header; f.Faces[i]=v;
        }
    }
    public static long Forward(uint command, in HleVertex a, in HleVertex b, in HleVertex c,
        in PrimFlags flags, in HleDrawEnv env, bool rejected, int ax,int ay,int bx,int by,int cx,int cy)
    {
        if(GpuHle.WideAspect<=0f || command==0u) return 0;
        lock(Gate)
        {
            var f=Current; if(f==null || !f.Packets.TryGetValue(Key(command),out int i)) return 0;
            var face=f.Faces[i]; face.Calls++; f.Faces[i]=face;
            if(f.Tris.Count>=MaxTriangles) { f.Overflow++; return 0; }
            f.Tris.Add(new Tri {Face=i,Order=++f.Order,A=a,B=b,C=c,Flags=flags,Env=env,Rejected=rejected,
                Ax=ax,Ay=ay,Bx=bx,By=by,Cx=cx,Cy=cy});
            return (f.Id<<16) | (uint)f.Tris.Count;
        }
    }
    public static void Emit(long token,(float X,float Y,float W) a,(float X,float Y,float W) b,
        (float X,float Y,float W) c,bool depth)
    {
        if(token==0) return;
        lock(Gate)
        {
            long id=token>>16; int i=(int)(token&65535)-1;
            var f=Frames[(int)(id%History)];
            if(f.Id!=id || i<0 || i>=f.Tris.Count) return;
            var t=f.Tris[i]; t.Emitted=true; t.GA=a; t.GB=b; t.GC=c; t.Depth=depth; f.Tris[i]=t;
        }
    }
    private static string XY(uint v) => $"{unchecked((short)v)},{unchecked((short)(v>>16))}";
    private static string XYZ(uint v,uint z) => $"{XY(v)},{unchecked((short)z)}";
    private static string H(in HleVertex v) => FormattableString.Invariant($"{v.X:R},{v.Y:R},{v.Z:R},{v.U:R},{v.V:R},{(v.HasGteZ?1:0)},{(v.Native?1:0)},{v.Transform}");
    private static string GL((float X,float Y,float W) v) => FormattableString.Invariant($"{v.X:R},{v.Y:R},{v.W:R}");
    public static void Dump(long[] wanted)
    {
        if(GpuHle.WideAspect<=0f) return;
        try
        {
            (long Id,long Grid,string Mode,int Overflow,int Orphan,Face[] Faces,Tri[] Tris)[] copies;
            int dump;
            lock(Gate)
            {
                dump=++Dumps;
                copies=Frames.Where(f=>f.Id>0 && f.Grid>0 && (wanted.Length==0 || Array.IndexOf(wanted,f.Grid)>=0))
                    .OrderByDescending(f=>f.Id).Take(wanted.Length==0?5:wanted.Length)
                    .Select(f=>(f.Id,f.Grid,f.Mode,f.Overflow,f.Orphan,f.Faces.ToArray(),f.Tris.ToArray())).ToArray();
            }
            string dir=Path.Combine(AppContext.BaseDirectory,"DIAG_DECOR176"); Directory.CreateDirectory(dir);
            Console.WriteLine($"[DECOR176] CAPTURE {dump} requested={wanted.Length} matched={copies.Length}");
            foreach(var f in copies)
            {
                if(Saved.Contains(f.Id)) continue;
                if(Saved.Count>=MaxSaved) { Console.WriteLine("[DECOR176] disk limit reached"); break; }
                var sb=new StringBuilder();
                sb.AppendLine($"[DECOR176] frame={f.Id} grid={f.Grid} mode={f.Mode} overflow={f.Overflow} orphan={f.Orphan} faces={f.Faces.Length} submitted={f.Faces.Count(v=>v.Submitted!=0)} visited={f.Faces.Count(v=>v.Visits>0)} tris={f.Tris.Length} emitted={f.Tris.Count(t=>t.Emitted)}");
                for(int i=0;i<f.Faces.Length;i++)
                {
                    var v=f.Faces[i];
                    sb.AppendLine($"FACE {i} model={v.Model:X8} caller={v.Caller:X8} source={v.Source:X8} site={v.Site:X8} packet={v.Packet:X8} n={v.N} nclip={v.Nclip} avsz={v.Depth} cutoff={v.Cutoff} effective={v.EffectiveCutoff} flag={v.Flag:X8} xyz={XYZ(v.S0,v.Z0)};{XYZ(v.S1,v.Z1)};{XYZ(v.S2,v.Z2)};{XYZ(v.S3,v.Z3)} xy={XY(v.P0)};{XY(v.P1)};{XY(v.P2)};{XY(v.P3)} sz={v.D0},{v.D1},{v.D2},{v.D3} submitted={v.Submitted} ot={v.Ot:X8} tag={v.Tag:X8} cmd={v.Command:X8} visits={v.Visits} order={v.VisitOrder} seen={v.SeenTag:X8} calls={v.Calls}");
                }
                foreach(var t in f.Tris)
                {
                    var p=t.Flags; var e=t.Env;
                    sb.AppendLine($"TRI face={t.Face} order={t.Order} reject={(t.Rejected?1:0)} emit={(t.Emitted?1:0)} depth={(t.Depth?1:0)} raw={t.Ax},{t.Ay};{t.Bx},{t.By};{t.Cx},{t.Cy} hle={H(t.A)};{H(t.B)};{H(t.C)} gl={GL(t.GA)};{GL(t.GB)};{GL(t.GC)} tex={(p.Textured?1:0)} semi={(p.SemiTrans?1:0)} gouraud={(p.Gouraud?1:0)} tpage={p.TPage:X4} clut={p.Clut:X4} env={e.ClipX0},{e.ClipY0},{e.ClipX1},{e.ClipY1} mask={(e.SetMask?1:0)},{(e.CheckMask?1:0)}");
                }
                File.WriteAllText(Path.Combine(dir,$"grid_{f.Grid:D8}_model_{f.Id:D8}.txt"),sb.ToString(),new UTF8Encoding(false));
                Saved.Add(f.Id);
                Console.WriteLine($"[DECOR176] grid={f.Grid} faces={f.Faces.Length} submitted={f.Faces.Count(v=>v.Submitted!=0)} tris={f.Tris.Length} overflow={f.Overflow}");
            }
        }
        catch(Exception ex) { Console.WriteLine($"[DECOR176] capture error: {ex.Message}"); }
    }
}
