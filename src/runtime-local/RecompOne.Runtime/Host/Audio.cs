using Silk.NET.OpenAL;
using System.Diagnostics;
using ALDevice = Silk.NET.OpenAL.Device;
using ALCtx = Silk.NET.OpenAL.Context;

namespace RecompOne.Runtime.Host;

public static unsafe class Audio
{
    private static ALContext? _alc;
    private static AL? _al;
    private static ALDevice* _device;
    private static ALCtx* _context;


    private const int NumBuffers = 8;
    private const int FramesPerBuffer = 256;

    private static uint _source;
    private static uint _previewSource;
    private static uint _previewBuffer;
    private static readonly object _previewGate = new();
    private static uint[] _buffers = new uint[NumBuffers];
    private static short[] _sampleBuf = new short[FramesPerBuffer * 2];

    private static Thread? _mixerThread;
    private static Spu? _spu;
    private static volatile bool _running;
    private static float _masterVolume = 1.0f;
    private static long _lastMixBits;
    private static long _maxMixBits;
    private static long _starved126, _restarts126, _lastReport126;

    // Called from the CPU or shutdown, never from the audio mix thread.
    public static void ReportDiagnostics126(bool force = false)
    {
        long now = Stopwatch.GetTimestamp();
        long previous = Interlocked.Read(ref _lastReport126);
        if (!force && previous != 0 && now - previous < Stopwatch.Frequency * 2L) return;
        if (Interlocked.CompareExchange(ref _lastReport126, now, previous) != previous) return;
        long starved = Interlocked.Read(ref _starved126);
        long restarts = Interlocked.Read(ref _restarts126);
        long latches = _spu?.IrqLatchCount126 ?? 0;
        Console.WriteLine($"[AUDIO126] fullyProcessed={starved} restarts={restarts} mixLastMs={LastMixMs:F3} mixMaxMs={MaxMixMs:F3} irqLatches={latches} buffers={NumBuffers} frames={FramesPerBuffer}");
    }

    public static double LastMixMs => BitConverter.Int64BitsToDouble(Interlocked.Read(ref _lastMixBits));
    public static double MaxMixMs => BitConverter.Int64BitsToDouble(Interlocked.Read(ref _maxMixBits));

    public static void Initialize()
    {
        try
        {
            _alc = ALContext.GetApi(true);
            _al = AL.GetApi(true);
            _device = _alc.OpenDevice("");
            if (_device == null)
            {
                Console.Error.WriteLine("[Host] no audio device, audio disabled");
                return;
            }

            _context = _alc.CreateContext(_device, null);
            _alc.MakeContextCurrent(_context);

            _source = _al.GenSource();
            _al.SetSourceProperty(_source, SourceFloat.Gain, _masterVolume);
            fixed (uint* ptr = _buffers)
            {
                _al.GenBuffers(NumBuffers, ptr);
            }

            //initial empty rihgt
            for (var i = 0; i < _buffers.Length; i++)
            {
                _al.BufferData(_buffers[i], BufferFormat.Stereo16, _sampleBuf, 44100);
                var b = _buffers[i];
                _al.SourceQueueBuffers(_source, 1, &b);
            }

            _al.SourcePlay(_source);

            _running = true;
            _mixerThread = new Thread(MixerLoop) { IsBackground = true, Name = "spu-mixer" };
            _mixerThread.Start();
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"[Host] audio init failed: {e.Message}");
        }
    }

    public static void Attach(Spu? spu)
    {
        if (spu == null) return;
        _spu = spu;
        spu.VoiceGain = Config.Settings.System.Audio.Spu;
        spu.XaGain = Config.Settings.System.Audio.Xa;
    }

    public static void Detach()
    {
        _spu = null;
    }

    public static void Preview(short[] pcm, int channels, int rate)
    {
        if (_al == null || pcm.Length == 0) return;

        lock (_previewGate)
        {
            StopPreviewLocked();
            if (_previewSource == 0) _previewSource = _al.GenSource();
            _previewBuffer = _al.GenBuffer();
            _al.BufferData(_previewBuffer, channels >= 2 ? BufferFormat.Stereo16 : BufferFormat.Mono16, pcm, rate);
            _al.SetSourceProperty(_previewSource, SourceFloat.Gain, _masterVolume);
            _al.SetSourceProperty(_previewSource, SourceInteger.Buffer, (int)_previewBuffer);
            _al.SourcePlay(_previewSource);
        }
    }

    public static void StopPreview()
    {
        if (_al == null) return;
        lock (_previewGate)
        {
            StopPreviewLocked();
        }
    }

    public static bool PreviewPlaying
    {
        get
        {
            if (_al == null || _previewSource == 0) return false;
            lock (_previewGate)
            {
                _al.GetSourceProperty(_previewSource, GetSourceInteger.SourceState, out var state);
                return state == (int)SourceState.Playing;
            }
        }
    }

    private static void StopPreviewLocked()
    {
        if (_previewSource == 0) return;
        _al!.SourceStop(_previewSource);
        _al.SetSourceProperty(_previewSource, SourceInteger.Buffer, 0);
        if (_previewBuffer != 0) _al.DeleteBuffer(_previewBuffer);
        _previewBuffer = 0;
    }

    public static void SetMasterVolume(float volume)
    {
        _masterVolume = Math.Clamp(volume, 0f, 1f);
        if (_al != null && _source != 0)
            _al.SetSourceProperty(_source, SourceFloat.Gain, _masterVolume);
    }

    private static readonly int BufferMs = Math.Max(1, FramesPerBuffer * 1000 / 44100);

    private static void MixerLoop()
    {
        while (_running)
        {
            var spu = _spu;
            if (spu != null) FillBuffers(spu);
            // Poll the existing queue more often; keep its size and sample clock unchanged.
            Thread.Sleep(spu != null ? 1 : 20);
        }
    }

    private static void FillBuffers(Spu spu)
    {
        _al!.GetSourceProperty(_source, GetSourceInteger.BuffersProcessed, out var processed);
        if (processed >= NumBuffers) Interlocked.Increment(ref _starved126);
        while (processed > 0)
        {
            uint buf = 0;
            _al.SourceUnqueueBuffers(_source, 1, &buf);

            var mixStart = Stopwatch.GetTimestamp();
            spu.Mix(_sampleBuf, FramesPerBuffer);
            var mixMs = Stopwatch.GetElapsedTime(mixStart).TotalMilliseconds;
            var mixBits = BitConverter.DoubleToInt64Bits(mixMs);
            Interlocked.Exchange(ref _lastMixBits, mixBits);
            var maxBits = Interlocked.Read(ref _maxMixBits);
            while (mixBits > maxBits)
            {
                var observed = Interlocked.CompareExchange(ref _maxMixBits, mixBits, maxBits);
                if (observed == maxBits) break;
                maxBits = observed;
            }

            _al.BufferData(buf, BufferFormat.Stereo16, _sampleBuf, 44100);
            _al.SourceQueueBuffers(_source, 1, &buf);
            processed--;
        }

        _al.GetSourceProperty(_source, GetSourceInteger.SourceState, out var state);
        if (state != (int)SourceState.Playing)
        {
            Interlocked.Increment(ref _restarts126);
            _al.SourcePlay(_source);
        }
    }

    public static void Shutdown()
    {
        if (_alc == null) return;
        _running = false;
        _mixerThread?.Join();
        Console.WriteLine("[EXIT131] mixer thread joined");
        ReportDiagnostics126(true);
        if (_al != null)
        {
            StopPreview();
            if (_previewSource != 0) _al.DeleteSource(_previewSource);
            _al.SourceStop(_source);
            _al.DeleteSource(_source);
            _al.DeleteBuffers(_buffers);
        }

        if (_context != null)
        {
            Console.WriteLine("[EXIT131] OpenAL context release begin");
            _alc.MakeContextCurrent(null);
            _alc.DestroyContext(_context);
            _context = null;
        }
        if (_device != null)
        {
            _alc.CloseDevice(_device);
            _device = null;
        }
    }
}
