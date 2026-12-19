#if SCENE_TEST
using Silk.NET.OpenGL;
using RecompOne.Runtime.Hardware;
namespace RecompOne.Runtime.Host;
internal static class Replay
{
    static int index;
    internal static int Combat;
    static int last;
    static readonly string dir = Environment.GetEnvironmentVariable("DBZ_RUN") ?? "trial";
    internal static ushort Input()
    {
        if (Combat > 0) return (ushort)~(Combat switch { >= 47 and < 52 => Controller.Left, >= 61 and < 66 or >= 90 and < 95 => Controller.Circle, >= 76 and < 81 => Controller.Right, >= 106 and < 111 => Controller.Select, _ => 0 });
        int n = index%45;
        return (ushort)~(n<5 ? Controller.Start : n>=20 && n<25 ? Controller.Circle : 0);
    }
    internal static unsafe void Frame(GL gl, int w, int h)
    {
        index++;
        if (Combat>830) { Runtime.RequestQuit131(); return; }
        if(w<=0 || h<=0) return;
        if(Combat==0 ? index%180!=0 : (Combat==last || Combat%4!=0)) return;
        last=Combat;
        Directory.CreateDirectory(dir);
        var data=new byte[w*h*4];
        gl.ReadPixels(0,0,(uint)w,(uint)h,PixelFormat.Rgba,PixelType.UnsignedByte,data.AsSpan());
        File.WriteAllBytes($"{dir}/{(Combat==0 ? index : 10000+Combat)}-{w}-{h}.rgba",data);
        Console.Error.WriteLine($"LAB {Combat} {index} {FrameClock.Count} {Hle.GpuHle.WideAspect}");
    }
}
#endif
