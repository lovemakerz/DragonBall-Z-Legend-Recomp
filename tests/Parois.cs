using RecompOne.Runtime;
using RecompOne.Runtime.Hle;
using RecompOne.Runtime.Memory;

static class Parois
{
    internal static void Test(Action<bool,string> check)
    {
        var mem=new PSMemory();
        const uint a=0x80010000,b=a+8,c=b+8,d=c+8,stack=0x80020000;
        void Vertex(uint p,short x,short y)
        {
            mem.WriteU16(p,(ushort)x);
            mem.WriteU16(p+2,(ushort)y);
            mem.WriteU16(p+4,0);
        }
        Gte.WriteControl(0,4096); Gte.WriteControl(2,4096); Gte.WriteControl(4,4096);
        Gte.WriteControl(7,1024); Gte.WriteControl(26,320);
        Vertex(a,0,-100); Vertex(b,1,-100); Vertex(c,0,0); Vertex(d,4,0);
        bool Candidate() => DbzDecor176.IsCapCandidate177(mem,a,b,c,d,0);
        DbzDecor176.BeginModel(a,1293,0x800401E8,1293);
        check(Candidate()==((Environment.GetEnvironmentVariable("DBZ_DECOR") ?? "wall")=="wall"),"static 16:9 profile");
        mem.WriteU32(stack+20,b); mem.WriteU32(stack+24,c); mem.WriteU32(stack+28,d);
        mem.WriteU32(b,0xFFE00000); mem.WriteU32(c,0); mem.WriteU32(d,1);
        check(DbzDecor176.CapResult177(mem,stack,0,0)==32,"second projected triangle");
        check(DbzDecor176.CapResult177(mem,stack,0,0x80000000)==0,"invalid projection");
        GpuHle.SetDbzWide132(false);
        check(!Candidate(),"4:3 unchanged");
        GpuHle.SetDbzWide132(true);
        DbzDecor176.BeginModel(a,1293,0,1293);
        check(!Candidate(),"dynamic model unchanged");
        DbzDecor176.BeginModel(a,1293,0x80040094,1293);
        Vertex(b,-1,-100);
        check(!Candidate(),"back face rejected");
    }
}
