using RecompOne.Runtime.Context;
using RecompOne.Runtime.Events;
using RecompOne.Runtime.Hardware;
using RecompOne.Runtime.Host;
using RecompOne.Runtime.Memory;

namespace RecompOne.Runtime;

public enum RunMode
{
    Retail,
    Devkit
}

public sealed class HardResetSignal : Exception;
public sealed class QuitSignal131 : Exception;

public static class Runtime
{
    public static CpuContext? Cpu { get; private set; }
    public static IMemory? Mem { get; private set; }
    public static Gpu? Gpu { get; set; }
    public static Spu? Spu { get; set; }
    public static Mdec? Mdec { get; set; }
    public static Hardware.Timers? Timers { get; set; }
    public static Cdrom.CdController? Cd { get; set; }

    public static RunMode Mode { get; private set; } = RunMode.Retail;

    public static void SetMode(RunMode mode)
    {
        Mode = mode;
        //devkit vs retail, devkits reads from sim and has more ram
        //todo: remove devkit mode
    }

    public static uint RamSize { get; internal set; } = MemoryMap.RetailRamSize;
    public static uint RamWordMask => (RamSize - 1) & ~3u;
    public static string CdPath => Config.Settings.System.DiscPath;

    public static Func<string, string?>? DiscValidator { get; set; }

    public static string? ValidateDisc(string path)
    {
        try
        {
            return DiscValidator?.Invoke(path);
        }
        catch (Exception e)
        {
            return e.Message;
        }
    }

    public static Hardware.MemoryCard CardA { get; set; } = new("carda.sav") { Enabled = true };
    public static Hardware.MemoryCard CardB { get; set; } = new("cardb.sav") { Enabled = true };

    private static void LoadMemoryCards()
    {
        var system = Config.Settings.System;
        CardA = new MemoryCard(system.CardA.Path) { Enabled = system.CardA.Enabled };
        CardB = new MemoryCard(system.CardB.Path) { Enabled = system.CardB.Enabled };
    }

    public static readonly RamLogger RamLog = new();
    public static readonly Dispatch.OverlayEventLog OverlayLog = new();

    public static IUserInterface? UserInterface { get; set; }

    private static bool _hostReady;

    public static void Initialize(string title)
    {
        if (!_hostReady)
        {
            _hostReady = true;
            Diagnostics.ConsoleMirror.Install();
            Host.GpuJobs.Run(() => HostWindow.Initialize(title));
            Audio.Initialize();
            Shaders.ShaderManager.Load();
        }

        LoadMemoryCards();
        Audio.SetMasterVolume(Config.Settings.System.Audio.EffectiveMaster);
        if (Event.HasAnyListeners<RuntimeReadyEvent>()) Event.Dispatch(new RuntimeReadyEvent());
    }

    public static void WaitForValidDisc()
    {
        HostWindow.WaitForValidDisc();
    }
    public static string Title
    {
        get => HostWindow.Title;
        set => HostWindow.Title = value;
    }

    public static void SetTitle(string title)
    {
        HostWindow.SetTitle(title);
    }

    public static void SetIcon(byte[] data)
    {
        HostWindow.SetIcon(data);
    }

    public static void SetIcon(byte[] rgba, int width, int height)
    {
        HostWindow.SetIcon(rgba, width, height);
    }

    public static void ClearIcon()
    {
        HostWindow.ClearIcon();
    }

    public static void ShowNotice(string message)
    {
        UserInterface?.ShowNotice(message);
    }

    public static void SetContext(CpuContext c, IMemory m)
    {
        Cpu = c;
        Mem = m;
    }

    private static volatile bool _hardResetPending;

    public static bool HardResetPending => _hardResetPending;

    public static void HardReset()
    {
        _hardResetPending = true;
    }

    private static void ResetForBoot()
    {
        Hle.GpuHle.SetDbzWide132(false);
        Audio.Detach();

        Sdk.LibCd.Reset();
        Sdk.LibCdStream.Reset();
        Assets.Xa.XaRouter.Reset();
        Sdk.LibPad.Reset();
        Dispatch.Dispatcher.Reset();
        Bios.BiosB.Reset();
        OverlayLog.Clear();

        Cpu = null;
        Mem = null;
        Gpu = null;
        Spu = null;
        Cd = null;

        if (Hle.GpuHle.Backend is { Ready: true } backend)
        {
            backend.FillRect(0, 0, Gpu.VramWidth, Gpu.VramHeight, 0);
            backend.Flush();
        }
    }

    private static volatile bool _gameDone;
    private static volatile bool _quitRequested131;
    private static int _shutdownStarted131;
    public static bool QuitRequested131 => _quitRequested131;

    public static void RequestQuit131()
    {
        if (_quitRequested131) return;
        _quitRequested131 = true;
        Console.WriteLine("[EXIT131] request received");
    }

    public static void CheckQuit131()
    {
        if (_quitRequested131) throw new QuitSignal131();
    }
    private static readonly System.Diagnostics.Stopwatch _presentWatch = System.Diagnostics.Stopwatch.StartNew();
    private static double _nextPresentMs;
    
    public static void Run(Action boot)
    {
        Host.GpuJobs.Claim();
        
        var thread = new Thread(() => RunGame(boot))
        {
            IsBackground = true,
            Name = "game"
        };
        
        thread.Start();
        
        while (!_quitRequested131 && (!_gameDone || HostWindow.Ready && UserInterface?.BlocksExit == true))
            PresentLoop();

        // Never dispose graphics or audio while the recompilation thread is using them.
        // Keep servicing synchronous GPU work until the cooperative stop reaches a safe point.
        if (thread.IsAlive) RequestQuit131();
        Console.WriteLine("[EXIT131] waiting for game thread");
        Hle.GpuHle.Release();
        var wait = System.Diagnostics.Stopwatch.StartNew();
        long nextNotice = 5000;
        while (thread.IsAlive)
        {
            Host.GpuJobs.Drain();
            if (thread.Join(1)) break;
            if (wait.ElapsedMilliseconds >= nextNotice)
            {
                Console.WriteLine($"[EXIT131] still waiting for game thread ({wait.ElapsedMilliseconds} ms); no forced exit");
                nextNotice += 5000;
            }
        }
        Console.WriteLine("[EXIT131] game thread joined");
        Shutdown();
    }
    
    private static void RunGame(Action boot)
    {
        while (true)
            try
            {
                boot();
                break;
            }
            catch (QuitSignal131)
            {
                Console.WriteLine("[EXIT131] cooperative game stop");
                break;
            }
            catch (HardResetSignal)
            {
                Console.WriteLine("[Runtime] hard reset, game restarting");
                ResetForBoot();
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"[Runtime] runtime has crashed: {e}");
                Host.GpuJobs.Run(() => UserInterface?.ReportCrash(e));
                break;
            }
        
        _gameDone = true;
    }
    
    private static double _idleMark;
    
    private static void IdleRedraw()
    {
        var now = FrameClock.Now;
        if (now - _idleMark < FrameClock.FrameMs) return;
        
        _idleMark = now;
        HostWindow.Compose(Gpu, false);
        Host.GpuJobs.Drain();
    }
    
    private static void PresentLoop()
    {
        Host.GpuJobs.Drain();
        
        if (!HostWindow.Ready)
        {
            Thread.Sleep(1);
            return;
        }
        
        HostWindow.PumpEvents();
        if (_quitRequested131) return;
        
        var interp = Interp.Interp.Backend;
        
        if (interp == null || !interp.Present(out var fresh))
        {
            IdleRedraw();
            Thread.Sleep(1);
            return;
        }
        
        _idleMark = 0.0;
        if (fresh) HostWindow.AdvanceFrame();
        var pace = interp.PaceMs;
        Pace(pace > 0.0 && _swapMs < pace * 0.5 ? pace : 0.0);
        var swap = _presentWatch.Elapsed.TotalMilliseconds;
        HostWindow.Compose(Gpu);
        Host.GpuJobs.Drain();
        swap = _presentWatch.Elapsed.TotalMilliseconds - swap;
        _swapMs = _swapMs > 0.0 ? _swapMs * 0.9 + swap * 0.1 : swap;
        interp.EndPresent();
    }
    
    private static double _swapMs;
    
    public static bool SwapBlocks => _swapMs > 0.0 && Interp.Interp.Backend is { PaceMs: > 0.0 } b && _swapMs >= b.PaceMs * 0.5;
    
    //the display frames only read as smooth if they land evenly in time, so the schedule is held against the clock instead of leaving it to the swap
    private static void Pace(double intervalMs)
    {
        if (Interrupts.Turbo) return;

        var now = _presentWatch.Elapsed.TotalMilliseconds;
        
        if (intervalMs <= 0.0 || _nextPresentMs <= 0.0 || now - _nextPresentMs > 250.0)
        {
            _nextPresentMs = now + intervalMs;
            return;
        }
        
        var wait = _nextPresentMs - now;
        
        if (wait > 1.5) Thread.Sleep((int)(wait - 1.0));
        while (_presentWatch.Elapsed.TotalMilliseconds < _nextPresentMs) Thread.SpinWait(32);
        
        _nextPresentMs += intervalMs;
    }
    
    public static void PresentFrame()
    {
        CheckQuit131();
        if (_hardResetPending)
        {
            _hardResetPending = false;
            throw new HardResetSignal();
        }

        Interp.Interp.Backend?.Publish();
        
        Audio.Attach(Spu);
        Hle.NativeGeometry.EndFrame();
        Hle.PrimIdentity.EndFrame();
        Gte.CloseFrame();
        FrameClock.MarkFrame();
        Sdk.LibCd.Tick();
        if (Cpu != null && Mem != null) Sdk.LibMcrd.Tick(Cpu, Mem);
        if (Mem != null)
        {
            Bios.BiosB.RefreshPad(Mem);
            Sdk.LibPad.Refresh(Mem);
        } //is this correct?
        
        // Interrupts.Raise(0);
    }

    public static void DispatchIrq(int irq)
    {
        if (Cpu != null && Mem != null)
            Interrupts.Deliver(irq, Cpu, Mem);
    }

    public static void Shutdown()
    {
        if (Interlocked.Exchange(ref _shutdownStarted131, 1) != 0) return;
        Console.WriteLine("[EXIT131] audio shutdown begin");
        Audio.Shutdown();
        Console.WriteLine("[EXIT131] audio shutdown done");
        Console.WriteLine("[EXIT131] window shutdown begin");
        HostWindow.Shutdown();
        Console.WriteLine("[EXIT131] window shutdown done");
    }
}
