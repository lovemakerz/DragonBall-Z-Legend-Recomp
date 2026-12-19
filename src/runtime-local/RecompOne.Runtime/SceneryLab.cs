using System.Numerics;
using RecompOne.Runtime.Memory;

namespace RecompOne.Runtime.Hle;

// Tests are exclusive. No change to GTE registers, packet coordinates or OT ordering.
internal static class SceneryLab
{
    internal static readonly string Mode = Environment.GetEnvironmentVariable("DBZ_DECOR") ?? "wall";
    [ThreadStatic] internal static bool Static;
#if SCENE_TEST
    private readonly record struct Sample(uint XY, Vector2 Offset);
    private static readonly Dictionary<uint, Sample> Corners = new();
    internal static void Reset() => Corners.Clear();

#endif
    // Reproject only known scenery using the current fixed-point camera.
    // Preserve the pixel-centre convention of the original truncation.
    static Vector2 Screen(IMemory mem, uint p)
    {
        int x=(short)mem.ReadU16(p), y=(short)mem.ReadU16(p+2), z=(short)mem.ReadU16(p+4);
        static int R(int i) => (short)(Gte.ReadControl(i/2) >> (16*(i%2)));
        double Axis(int i) => (int)Gte.ReadControl(5+i) +
            ((double)R(3*i)*x + (double)R(3*i+1)*y + (double)R(3*i+2)*z)/4096;
        double depth=Axis(2);
        if (depth < 512 || depth >= 65535) return new(float.NaN);
        double h=(ushort)Gte.ReadControl(26);
        return new((float)(Axis(0)*h/depth+(int)Gte.ReadControl(24)/65536.0),
                   (float)(Axis(1)*h/depth+(int)Gte.ReadControl(25)/65536.0));
    }

    internal static bool Wall(IMemory mem, uint a,uint b,uint c,uint d,int first)
    {
        if (Mode!="wall" || !Static || first < -3 || first>1) return false;
        int ya=(short)mem.ReadU16(a+2), yb=(short)mem.ReadU16(b+2);
        int yc=(short)mem.ReadU16(c+2), yd=(short)mem.ReadU16(d+2);
        if (Math.Min(ya,yd)>=0 || Math.Max(ya,yd)!=0 ||
            !((ya==yb && yc==yd) || (ya==yc && yb==yd))) return false;
        static float Area(Vector2 p,Vector2 q,Vector2 r) =>
            (q.X-p.X)*(r.Y-p.Y)-(q.Y-p.Y)*(r.X-p.X);
        var pa=Screen(mem,a); var pb=Screen(mem,b); var pc=Screen(mem,c); var pd=Screen(mem,d);
        return Area(pa,pb,pc)>0 && Area(pb,pd,pc)>0;
    }

#if SCENE_TEST
    internal static void Capture(IMemory mem,uint source,uint packet,int n,int stride,uint result)
    {
        if (!Static || Mode!="precision" || (int)result<2) return;
        Span<Sample> samples=stackalloc Sample[4];
        for(int i=0;i<n;i++)
        {
            uint xy=mem.ReadU32(packet+8+(uint)(i*stride));
            var delta=Screen(mem,source+(uint)i*8)-new Vector2((short)xy,(short)(xy>>16))-new Vector2(.5f);
            if (!(Math.Abs(delta.X)<1 && Math.Abs(delta.Y)<1)) return;
            samples[i]=new(xy,delta);
        }
        for(int i=0;i<n;i++)
            Corners[(packet+8+(uint)(i*stride)) & Runtime.RamWordMask]=samples[i];
    }

    internal static bool Offset(uint addr,uint xy,out Vector2 offset)
    {
        offset=default;
        if(!Corners.TryGetValue(addr & Runtime.RamWordMask,out var sample) || sample.XY!=xy) return false;
        offset=sample.Offset;
        return true;
    }
#endif
}
