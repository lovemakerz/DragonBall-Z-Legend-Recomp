using RecompOne.Runtime.Cdrom;
using RecompOne.Runtime.Context;
using RecompOne.Runtime.Dispatch;
using RecompOne.Runtime.Memory;
using BiosKernel = RecompOne.Runtime.Bios.Bios;

namespace Recompiled;

public static class Entry
{
    public static void Run(IMemory m, string? cuePath = null, string? title = null)
    {
        RecompOne.Runtime.Runtime.Initialize(title ?? "Dragon_Ball_Z___Idainaru_Dragon_Ball_Densetsu__Jap");
        RecompOne.Runtime.Runtime.WaitForValidDisc();
        using var fs = DiscFs.Open(cuePath ?? RecompOne.Runtime.Runtime.CdPath);
        var cd = new CdController(fs, m);
        m.SetCd(cd);
        Dispatcher.Register("main", new MainDispatchTable());
        Dispatcher.Register("demo", new DemoDispatchTable());
        Dispatcher.Register("ending", new EndingDispatchTable());
        Dispatcher.Register("game", new GameDispatchTable());
        Dispatcher.Register("movie", new MovieDispatchTable());
        Dispatcher.Register("select", new SelectDispatchTable());
        Dispatcher.Register("sp", new SpDispatchTable());
        Dispatcher.Register("title", new TitleDispatchTable());
        Dispatcher.Register("vs", new VsDispatchTable());
        RecompOne.Runtime.Modding.ModLoader.LoadAll();
        cd.LoadToMemory("SLPS_003.55", 0x80020000u, 0x800, 184320);
        Dispatcher.Load("main");
        var c = new CpuContext();
        c.GP = 0x00000000u;
        c.SP = 0x801FFFF0u;
        c.FP = c.SP;
        c.RA = 0u;
        RecompOne.Runtime.Runtime.SetContext(c, m);
        BiosKernel.Init(m);
        Dispatcher.Call(c, m, 0x8002BF00u);
    }
}
