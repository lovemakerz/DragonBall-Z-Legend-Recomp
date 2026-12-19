#if SCENE_TEST
using RecompOne.Runtime.Memory;
namespace RecompOne.Runtime.Hle;
internal static class ContactAudit
{
    static readonly float[] horizon=new float[428];
    static readonly HashSet<(int x,int y)> feet=new();
    static readonly bool enabled=Environment.GetEnvironmentVariable("DBZ_REPLAY")=="1";
    static int frame;
    static readonly List<(int x,int y)> pending=new();
    public static void Begin()
    {
        if(!enabled) return;
        foreach(var (x,y) in feet)
            if(horizon[x]<240) Console.Error.WriteLine($"CONTACT {frame} {x-54} {y} {horizon[x]:F2}");
        frame++;
        Array.Fill(horizon, 240);
        feet.Clear();
    }
    public static void Edge(int x,int y,int u,int v)
    {
        if(!enabled || Math.Abs(x-u)>1023 || Math.Abs(y-v)>511) return;
        if(x>u) { (x,u)=(u,x); (y,v)=(v,y); }
        for(int i=Math.Max(-54,x);i<=Math.Min(373,u);i++)
            horizon[i+54]=Math.Min(horizon[i+54],u==x?Math.Min(y,v):y+(v-y)*(i-x)/(float)(u-x));
    }
    public static void Project(IMemory m,uint source,uint packet,int n,int stride,uint result)
    {
        if(!enabled) return;
        pending.Clear();
        if(!SceneryLab.Static || (int)result<2) return;
        for(int j=0;j<n;j++)
        {
            if(m.ReadU16(source+(uint)j*8+2)!=0)continue;
            uint p=m.ReadU32(packet+8+(uint)(stride*j));
            int x=(short)p+54,y=(short)(p>>16);
            if(x>=0 && x<428 && y>=0 && y<240)pending.Add((x,y));
        }
    }
    public static void Submit(){if(enabled) feet.UnionWith(pending);}
}
#endif
