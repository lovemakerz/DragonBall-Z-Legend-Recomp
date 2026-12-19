using RecompOne.Runtime.Bios;
using RecompOne.Runtime.Dispatch;
using RecompOne.Runtime.Memory;

namespace RecompOne.Runtime.Cdrom;

public sealed class CdController
{
    private readonly DiscFs _fs;
    private readonly IMemory _m;

    private byte _index;
    private readonly Queue<byte> _paramFifo = new();
    private readonly Queue<byte> _responseFifo = new();
    private readonly Queue<(byte irqType, byte[] response)> _pendingIrqs = new();
    private byte _irqFlags;
    private byte _irqEnable;
    private int _irqTraceCount;
    private int _sectorTraceCount, _dmaTraceCount, _commandTraceCount;
    private long _nextSectorTick;
    private long _xaLateTicks159, _xaRebases159;
    private bool XaMovieClock159 => _readCommand == 0x1B && (_mode & 0x40) != 0;
    private byte _readCommand;
    private int _readStartLba, _readSectorCount, _readSummaryCount;
    private long _readDmaBytes, _readStartTick;
    private bool FastDataRead => _readCommand == 0x06 && (_mode & 0x40) == 0;

    private void TraceReadEnd(byte nextCommand)
    {
        if (_readStartTick == 0) return;
        if (_readSummaryCount++ < 160)
        {
            double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - _readStartTick) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            Console.WriteLine($"[CDREAD118] start={_readStartLba} next={_seekLba} sectors={_readSectorCount} dmaBytes={_readDmaBytes} elapsedMs={ms:F1} fast={FastDataRead} stop={nextCommand:X2}");
        }
        if (XaMovieClock159)
        {
            double maxLateMs = _xaLateTicks159 * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            Console.WriteLine($"[XA159] stream start={_readStartLba} end={_seekLba} maxLateMs={maxLateMs:F2} rebases={_xaRebases159} {XaAudio.Diagnostics159()}");
        }
        _readStartTick = 0;
    }
    private bool _endOfTrack;
    private int _xaFile = -1, _xaChannel = -1, _xaTraceCount;

    // Mode 2 XA audio is consumed by the CD decoder, not the video DMA ring.
    private bool ConsumeXaAudio(int lba)
    {
        if ((_mode & 0x40) == 0) return false;
        byte[] raw = _fs.ReadRawSector(lba);
        if (raw.Length < 2352 || raw[15] != 2) return false;
        bool duplicate = raw[16] == raw[20] && raw[17] == raw[21] && raw[18] == raw[22] && raw[19] == raw[23];
        if (!duplicate || (raw[18] & 0x44) != 0x44) return false;
        int file = raw[16], channel = raw[17];
        byte coding = raw[19];
        bool explicitFilter = (_mode & 0x08) != 0;
        if (!explicitFilter && _xaFile < 0 && channel != 255)
        {
            _xaFile = file;
            _xaChannel = channel;
        }
        bool selected = channel != 255 && (explicitFilter
            ? file == _filterFile && channel == _filterChannel
            : file == _xaFile && channel == _xaChannel);
        // The existing runtime decoder supports 4-bit XA. Do not send unsupported
        // audio coding into the video ring, even when it cannot be decoded.
        bool decoded = selected && (coding & 0x30) == 0;
        // A second XA sector provides roughly 53 ms of jitter reserve for the
        // observed stereo 37.8 kHz movie stream. Other XA/CDDA retain defaults.
        if (decoded) XaAudio.DecodeSector(raw, 24, coding,
            XaMovieClock159 && coding == 0x01 ? 4032 : 1024);
        if (_xaTraceCount++ < 80)
            Console.WriteLine($"[CDXA] lba={lba} file={file} channel={channel} submode={raw[18]:X2} coding={coding:X2} selected={selected} decoded={decoded} no_data_irq=true");
        _lastReadLba = lba;
        _sectorsRead++;
        _seekLba++;
        ScheduleSector();
        _streamPending = true;
        return true;
    }

    private void ScheduleSector()
    {
        // File reads must not wait for mechanical CD latency while the translated
        // PsyQ busy-loop runs at native PC speed. Still deliver one sector per
        // acknowledged IRQ; ReadS and XA retain their original pacing.
        long interval = FastDataRead ? 0 : System.Diagnostics.Stopwatch.Frequency / ((_mode & 0x80) != 0 ? 150 : 75);
        long now = System.Diagnostics.Stopwatch.GetTimestamp();
        if (!XaMovieClock159 || interval <= 0 || _nextSectorTick == 0)
        {
            _nextSectorTick = now + interval;
            return;
        }
        // Keep the previous sector deadline: a late interrupt must not add
        // its delay to every following sector. IRQ acknowledgement and sector
        // ordering are unchanged. Cap backlog after a long host stall.
        long late = Math.Max(0L, now - _nextSectorTick);
        _xaLateTicks159 = Math.Max(_xaLateTicks159, late);
        long due = _nextSectorTick + interval;
        long earliest = now - 7L * interval;
        if (due < earliest)
        {
            due = earliest;
            _xaRebases159++;
        }
        _nextSectorTick = due;
    }

    private void SignalCdIrq()
    {
        if (_irqTraceCount++ < 4000)
            Console.WriteLine($"[CDIRQ] flags={_irqFlags:X2} enable={_irqEnable:X2} I_MASK={Interrupts.ReadMask():X3} pending={_pendingIrqs.Count}");
        if (_irqFlags >= 1 && _irqFlags <= 5 && (_irqEnable & (1 << (_irqFlags - 1))) != 0)
            Interrupts.Raise(2);
    }
    private int _seekLba;
    private byte[] _dataBuf = new byte[2048];

    private int _dataFifoPos;
    private bool _dataReady;
    private bool _reading;
    private bool _streamPending;
    private byte _lastIrq;

    private byte _mode;
    private byte _filterFile;
    private byte _filterChannel;
    private bool _playing;
    // V130: hardware CD-DA playback, using the existing 44.1 kHz PCM queue.
    private bool _cddaActive130, _cddaMute130;
    private int _cddaFeed130, _cddaStart130, _cddaEnd130, _cddaTrack130;
    private int _cddaLog130;
    private readonly int[] _cddaPcm130 = new int[588];

    private void StopCdda130()
    {
        if (!_cddaActive130) return;
        _cddaActive130 = false;
        XaAudio.Reset();
        if (_cddaLog130++ < 100) Console.WriteLine($"[CDDA130] stop track={_cddaTrack130} lba={_seekLba}");
    }

    private bool FindCdda130(int lba, out DiscTrack track, out int end)
    {
        var tracks = _fs.Tracks.OrderBy(t => t.StartLba).ToArray();
        for (int i = 0; i < tracks.Length; i++)
        {
            var t = tracks[i];
            int limit = i + 1 < tracks.Length ? tracks[i + 1].StartLba : _fs.LeadoutLba;
            if (t.Kind != DiscTrackKind.Audio || t.SectorSize != 2352 || lba >= limit) continue;
            // GetTD has only minute/second precision; allow the preceding partial second.
            if (lba < t.StartLba && lba < Math.Max(t.PregapLba, t.StartLba - 74)) continue;
            track = t;
            end = limit;
            return true;
        }
        track = default;
        end = 0;
        return false;
    }

    private void StartCdda130()
    {
        StopCdda130();
        if (!FindCdda130(_seekLba, out var t, out var end))
        {
            if (_cddaLog130++ < 100) Console.WriteLine($"[CDDA130] no audio track at lba={_seekLba}; tracks={_fs.Tracks.Count}");
            return;
        }
        XaAudio.Reset();
        _cddaTrack130 = t.Number;
        _cddaFeed130 = _cddaStart130 = _seekLba = Math.Max(_seekLba, t.StartLba);
        _cddaEnd130 = end;
        _cddaActive130 = true;
        if (_cddaLog130++ < 100)
        {
            var spu = Runtime.Spu;
            Console.WriteLine($"[CDDA130] play track={t.Number} start={_seekLba} end={end} mode={_mode:X2} cdvolL={spu?.ReadReg16(0x1F801DB0u):X4} cdvolR={spu?.ReadReg16(0x1F801DB2u):X4} control={spu?.ReadReg16(0x1F801DAAu):X4}");
        }
        PumpCdda130();
    }

    private void PumpCdda130()
    {
        if (!_cddaActive130 || !_playing) return;
        // Audio mixer consumes 588 stereo frames per sector at 75 sectors/s.
        // Keep a bounded read-ahead; no extra thread or new audio clock.
        _seekLba = Math.Max(_cddaStart130, _cddaFeed130 - (XaAudio.BufferedSamples + 587) / 588);
        try
        {
            for (int i = 0; i < 16 && XaAudio.BufferedSamples < 8192; i++)
            {
                if (_cddaFeed130 >= _cddaEnd130)
                {
                    if ((_mode & 2) == 0 && FindCdda130(_cddaFeed130, out var next, out var end) && end > _cddaFeed130)
                    {
                        _cddaTrack130 = next.Number;
                        _cddaEnd130 = end;
                    }
                    else
                    {
                        if (XaAudio.BufferedSamples > 0) break;
                        _playing = false;
                        StopCdda130();
                        QueueIrq(4, [DriveStatus()]);
                        break;
                    }
                }
                byte[] raw = _fs.ReadRawSector(_cddaFeed130);
                if (raw.Length != 2352) throw new InvalidOperationException("CDDA sector is not 2352 bytes");
                for (int j = 0; j < 588; j++)
                {
                    int o = j * 4;
                    int l = raw[o] | (raw[o + 1] << 8);
                    int r = raw[o + 2] | (raw[o + 3] << 8);
                    _cddaPcm130[j] = _cddaMute130 ? 0 : l | (r << 16);
                }
                if (_cddaFeed130 == _cddaStart130 && _cddaLog130++ < 100)
                    Console.WriteLine($"[CDDA130] first sector={_cddaFeed130} nonzeroFrames={_cddaPcm130.Count(p => p != 0)}");
                XaAudio.PushFrames(_cddaPcm130, 588, 44100);
                _cddaFeed130++;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"[CDDA130] read failed: {e.Message}");
            _playing = false;
            StopCdda130();
            QueueIrq(5, [(byte)(DriveStatus() | 1), 0x40]);
        }
    }
    private bool _seeking;

    private readonly object _dbgGate = new();
    private readonly Queue<string> _dbgEvents = new();
    private const int DbgMaxEvents = 256;
    private long _sectorsRead;
    private int _lastReadLba;

    public struct CdDebug
    {
        public int SeekLba, LastReadLba;
        public bool Reading, StreamPending, DataReady;
        public byte IrqFlags, LastIrq, Index;
        public int PendingIrqCount, ParamCount, ResponseCount, DataFifoPos, DataBufLength;
        public long SectorsRead;
    }

    private sealed class ReadRun
    {
        public int Start, Count;
        public string Time = "";
    }

    private readonly Dictionary<string, ReadRun> _runs = new();

    private void DbgEvent(string msg)
    {
        lock (_dbgGate)
        {
            FlushRunsLocked();
            EnqueueLocked($"{DateTime.Now:HH:mm:ss.fff}  {msg}");
        }
    }

    private void DbgReadRun(string source, int lba)
    {
        lock (_dbgGate)
        {
            if (_runs.TryGetValue(source, out var run))
            {
                if (lba == run.Start + run.Count)
                {
                    run.Count++;
                    return;
                }

                EnqueueLocked(RunLine(source, run));
            }

            _runs[source] = new ReadRun { Start = lba, Count = 1, Time = DateTime.Now.ToString("HH:mm:ss.fff") };
        }
    }

    private void FlushRunsLocked()
    {
        foreach (var (source, run) in _runs)
            EnqueueLocked(RunLine(source, run));
        _runs.Clear();
    }

    private void EnqueueLocked(string line)
    {
        _dbgEvents.Enqueue(line);
        while (_dbgEvents.Count > DbgMaxEvents) _dbgEvents.Dequeue();
    }

    private static string RunLine(string source, ReadRun run)
    {
        return run.Count == 1
            ? $"{run.Time}  {source} lba={run.Start}"
            : $"{run.Time}  {source} lba={run.Start}..{run.Start + run.Count - 1} ({run.Count} sectors)";
    }

    public void ClearDebugEvents()
    {
        lock (_dbgGate)
        {
            _dbgEvents.Clear();
            _runs.Clear();
        }
    }

    public void CaptureDebug(out CdDebug d, List<string> events)
    {
        d = new CdDebug
        {
            SeekLba = _seekLba,
            LastReadLba = _lastReadLba,
            Reading = _reading,
            StreamPending = _streamPending,
            DataReady = _dataReady,
            IrqFlags = _irqFlags,
            LastIrq = _lastIrq,
            Index = _index,
            PendingIrqCount = _pendingIrqs.Count,
            ParamCount = _paramFifo.Count,
            ResponseCount = _responseFifo.Count,
            DataFifoPos = _dataFifoPos,
            DataBufLength = _dataBuf.Length,
            SectorsRead = _sectorsRead
        };
        lock (_dbgGate)
        {
            events.Clear();
            events.AddRange(_dbgEvents);
            foreach (var (source, run) in _runs)
                events.Add(RunLine(source, run));
        }
    }

    private static string CmdName(byte cmd)
    {
        return cmd switch
        {
            0x01 => "GetStat",
            0x02 => "Setloc",
            0x03 => "Play",
            0x04 => "Forward",
            0x05 => "Backward",
            0x06 => "ReadN",
            0x07 => "Standby",
            0x08 => "Stop",
            0x09 => "Pause",
            0x0A => "Init",
            0x0B => "Mute",
            0x0C => "Demute",
            0x0D => "Setfilter",
            0x0E => "Setmode",
            0x0F => "Getparam",
            0x10 => "GetlocL",
            0x11 => "GetlocP",
            0x13 => "GetTN",
            0x14 => "GetTD",
            0x15 => "SeekL",
            0x16 => "SeekP",
            0x19 => "Test",
            0x1A => "GetID",
            0x1B => "ReadS",
            0x1E => "ReadTOC",
            _ => $"0x{cmd:X2}"
        };
    }

    public CdController(DiscFs fs, IMemory m)
    {
        _fs = fs;
        _m = m;
        BiosA.SetFs(fs);
        BiosA.SetCd(this);
        Runtime.Cd = this;
        Assets.AssetReplacerManager.Instance.LoadAll();
    }

    public void LoadToMemory(string path, uint address, int offset = 0, int length = -1)
    {
        var data = _fs.ReadFile(path);
        var count = length < 0 ? data.Length - offset : length;
        for (var i = 0; i < count; i++)
            _m.WriteU8(address + (uint)i, data[offset + i]);
        Log.Cd($"{path} -> 0x{address:X8} | {count} bytes");
        DbgEvent($"file {path} -> 0x{address:X8} ({count} bytes)");
        Dispatcher.TryLoad(CdUtils.OverlayName(CdUtils.ExtractFileName(path)));
    }

    public byte Read(uint phys)
    {
        return (phys & 3) switch
        {
            0 => (byte)((_index & 3) | (_paramFifo.Count == 0 ? 0x08 : 0) | 0x10 |
                        (_responseFifo.Count > 0 ? 0x20 : 0) | (_dataReady ? 0x40 : 0)),
            1 => _responseFifo.Count > 0 ? _responseFifo.Dequeue() : (byte)0,
            2 => _index == 1 ? _irqEnable : ReadDataByte(),
            _ => (byte)(0xE0 | ((_index & 1) != 0 ? _irqFlags : _irqEnable))
        };
    }

    public void Write(uint phys, byte val)
    {
        switch (phys & 3)
        {
            case 0:
                _index = (byte)(val & 3);
                break;
            case 1:
                if (_index == 0) ExecuteCommand(val);
                break;
            case 2:
                if (_index == 0) _paramFifo.Enqueue(val);
                else if (_index == 1)
                {
                    _irqEnable = (byte)(val & 0x1F);
                    SignalCdIrq();
                }
                break;
            case 3:
                if (_index == 0)
                {
                    if ((val & 0x80) != 0)
                    {
                        _dataFifoPos = 0;
                        _dataReady = true;
                    }
                    else
                    {
                        _dataReady = false;
                    }
                }
                else if (_index == 1)
                {
                    if ((val & 0x40) != 0) _paramFifo.Clear();
                    byte oldFlags = _irqFlags;
                    _irqFlags &= (byte)~(val & 7);
                    if (oldFlags != 0 && _irqFlags == 0) AfterAck();
                }

                break;
        }
    }

    private void ExecuteCommand(byte cmd)
    {
        Log.Cd($"cmd 0x{cmd:X2}");
        var prms = new List<byte>();
        while (_paramFifo.Count > 0) prms.Add(_paramFifo.Dequeue());
        DbgEvent(prms.Count > 0
            ? $"{CmdName(cmd)} ({string.Join(" ", prms.Select(p => p.ToString("X2")))}) lba={_seekLba}"
            : $"{CmdName(cmd)} lba={_seekLba}");

        if (cmd is 0x02 or 0x06 or 0x07 or 0x08 or 0x09 or 0x0A or 0x15 or 0x16 or 0x1B)
            TraceReadEnd(cmd);
        if (_commandTraceCount++ < 200)
            Console.WriteLine($"[CDCMD] cmd={cmd:X2} args={string.Join(" ", prms.Select(p => p.ToString("X2")))} lba={_seekLba} mode={_mode:X2}");
        // Discard only CDDA audio when a command takes ownership of the drive.
        if (cmd is 0x02 or 0x06 or 0x07 or 0x08 or 0x09 or 0x0A or 0x15 or 0x16 or 0x1B)
        {
            if (_cddaActive130) { StopCdda130(); _playing = false; }
        }
        switch (cmd)
        {
            case 0x01:
                QueueIrq(3, [DriveStatus()]);
                break;
            case 0x02: //Setloc
                if (prms.Count >= 3)
                    _seekLba = BcdToLba(prms[0], prms[1], prms[2]);
                QueueIrq(3, [DriveStatus()]);
                break;
            case 0x03: // cd-da play (not sure if it goes used in games?)
                _reading = false;
                _playing = true;
                if (prms.Count == 1 && prms[0] != 0 && _fs.TrackStartLba(BcdToInt(prms[0]), out var trackLba))
                    _seekLba = trackLba;
                StartCdda130();
                QueueIrq(3, [DriveStatus()]);
                break;
            case 0x04: // frwd
            case 0x05: // bkwrd
                QueueIrq(3, [DriveStatus()]);
                break;
            case 0x06: // ReadN
                if (IsAudioRegion(_seekLba) && (_mode & 0x01) == 0) //h40 if not da mode
                {
                    _reading = false;
                    QueueIrq(5, [(byte)(DriveStatus() | 0x01), 0x40]);
                    break;
                }

                _reading = true;
                _playing = false;
                _streamPending = false;
                _endOfTrack = false;
                _readCommand = cmd;
                _readStartLba = _seekLba;
                _readSectorCount = 0;
                _readDmaBytes = 0;
                _readStartTick = System.Diagnostics.Stopwatch.GetTimestamp();
                if (_readSummaryCount < 160)
                    Console.WriteLine($"[CDREAD118] begin cmd={cmd:X2} lba={_seekLba} mode={_mode:X2} fast={FastDataRead}");
                _xaFile = _xaChannel = -1;
                if ((_mode & 0x40) != 0) XaAudio.Reset();
                QueueIrq(3, [DriveStatus()]);
                _streamPending = true;
                _nextSectorTick = 0;
                _xaLateTicks159 = _xaRebases159 = 0;
                ScheduleSector();
                break;
            case 0x07: //standby
                QueueIrq(3, [DriveStatus()]);
                QueueIrq(2, [DriveStatus()]);
                break;
            case 0x08: //Stop
                _reading = false;
                _playing = false;
                _streamPending = false;
                QueueIrq(3, [DriveStatus()]);
                QueueIrq(2, [DriveStatus()]);
                break;
            case 0x09: // Pause
                _reading = false;
                _playing = false;
                _streamPending = false;
                QueueIrq(3, [DriveStatus()]);
                QueueIrq(2, [DriveStatus()]);
                break;
            case 0x0A:
                _mode = 0;
                _cddaMute130 = false;
                _reading = false;
                _playing = false;
                _streamPending = false;
                QueueIrq(3, [DriveStatus()]);
                QueueIrq(2, [DriveStatus()]);
                break;
            case 0x0B: // mute
                _cddaMute130 = true;
                QueueIrq(3, [DriveStatus()]);
                break;
            case 0x0C: // demute
                _cddaMute130 = false;
                QueueIrq(3, [DriveStatus()]);
                break;
            case 0x0D: // set filter
                if (prms.Count >= 2)
                {
                    _filterFile = prms[0];
                    _filterChannel = prms[1];
                }

                QueueIrq(3, [DriveStatus()]);
                break;
            case 0x0E: // set mode
                if (prms.Count >= 1) _mode = prms[0];
                QueueIrq(3, [DriveStatus()]);
                break;
            case 0x0F: // get param
                QueueIrq(3, [DriveStatus(), _mode, 0x00, _filterFile, _filterChannel]);
                break;
            case 0x10: // Getloc L
                QueueIrq(3, GetlocL());
                break;
            case 0x11: // Getloc P
                QueueIrq(3, GetlocP());
                break;
            case 0x13: // GetTN
                QueueIrq(3, [DriveStatus(), IntToBcd(_fs.FirstTrack), IntToBcd(_fs.LastTrack)]);
                break;
            case 0x14: // getTD
            {
                var track = prms.Count >= 1 ? BcdToInt(prms[0]) : 0;
                var lba = track == 0 || !_fs.TrackStartLba(track, out var tl) ? _fs.LeadoutLba : tl;
                LbaToMsf(lba + 150, out var tmm, out var tss, out _);
                QueueIrq(3, [DriveStatus(), tmm, tss]);
                break;
            }
            case 0x15: // seek L
                _seeking = true;
                QueueIrq(3, [DriveStatus()]);
                _seeking = false;
                //04h if outside
                if (IsAudioRegion(_seekLba))
                {
                    _reading = false;
                    _playing = false;
                    QueueIrq(5, [(byte)(DriveStatus() | 0x04), 0x04]);
                }
                else
                {
                    QueueIrq(2, [DriveStatus()]);
                }

                break;
            case 0x16: //seek P
                _seeking = true;
                QueueIrq(3, [DriveStatus()]);
                _seeking = false;
                QueueIrq(2, [DriveStatus()]);
                break;
            case 0x19: // tst
                if (prms.Count >= 1 && prms[0] == 0x20)
                    QueueIrq(3, [0x94, 0x09, 0x19, 0xC0]);
                else
                    QueueIrq(3, [DriveStatus()]);
                break;
            case 0x1A: // get id
                QueueIrq(3, [DriveStatus()]);
                QueueIrq(2, [0x02, 0x00, 0x20, 0x00, 0x53, 0x43, 0x45, 0x41]);
                break;
            case 0x1B: // read s
                //40h if outside
                if (IsAudioRegion(_seekLba) && (_mode & 0x01) == 0)
                {
                    _reading = false;
                    QueueIrq(5, [(byte)(DriveStatus() | 0x01), 0x40]);
                    break;
                }

                _reading = true;
                _playing = false;
                _streamPending = false;
                _endOfTrack = false;
                _readCommand = cmd;
                _readStartLba = _seekLba;
                _readSectorCount = 0;
                _readDmaBytes = 0;
                _readStartTick = System.Diagnostics.Stopwatch.GetTimestamp();
                if (_readSummaryCount < 160)
                    Console.WriteLine($"[CDREAD118] begin cmd={cmd:X2} lba={_seekLba} mode={_mode:X2} fast={FastDataRead}");
                _xaFile = _xaChannel = -1;
                if ((_mode & 0x40) != 0) XaAudio.Reset();
                QueueIrq(3, [DriveStatus()]);
                _streamPending = true;
                _nextSectorTick = 0;
                _xaLateTicks159 = _xaRebases159 = 0;
                ScheduleSector();
                break;
            case 0x1E: // Read toc
                QueueIrq(3, [DriveStatus()]);
                QueueIrq(2, [DriveStatus()]);
                break;
            default:
                Console.WriteLine($"[CD] command 0x{cmd:X2} is unknow");
                QueueIrq(5, [DriveStatus(), 0x40]);
                break;
        }
    }


    private void QueueIrq(byte irqType, byte[] response)
    {
        if (_irqFlags == 0 && _pendingIrqs.Count == 0)
            DeliverImmediate(irqType, response);
        else
            _pendingIrqs.Enqueue((irqType, response));
    }

    private void AfterAck()
    {
        if (_pendingIrqs.Count > 0)
        {
            DeliverNext();
            return;
        }

        if (_reading && _lastIrq == 1) _streamPending = true;
        // CPU interrupt handler owns its in-handler flag.
    }

    public void AdvanceStreaming()
    {
        PumpCdda130();
        if (!_reading || !_streamPending) return;
        if (_irqFlags != 0 || _pendingIrqs.Count > 0) return;
        if (System.Diagnostics.Stopwatch.GetTimestamp() < _nextSectorTick) return;
        _streamPending = false;
        if (_seekLba < 0 || _seekLba >= _fs.DataSectors)
        {
            _reading = false;
            _dataReady = false;
            if (!_endOfTrack)
            {
                _endOfTrack = true;
                Console.WriteLine($"[CDSTREAM] end of data track lba={_seekLba} limit={_fs.DataSectors}");
                DeliverImmediate(5, [(byte)(DriveStatus() | 1), 0x40]);
            }
            return;
        }
        if (ConsumeXaAudio(_seekLba)) return;
        ReadNextSector();
        _readSectorCount++;
        ScheduleSector();
        DeliverImmediate(1, [DriveStatus()]);
    }

    private void DeliverImmediate(byte irqType, byte[] response)
    {
        _responseFifo.Clear();
        foreach (var b in response) _responseFifo.Enqueue(b);
        _irqFlags = irqType;
        _lastIrq = irqType;
        SignalCdIrq();
    }

    private void DeliverNext()
    {
        var (irqType, response) = _pendingIrqs.Dequeue();
        _responseFifo.Clear();
        foreach (var b in response) _responseFifo.Enqueue(b);
        _irqFlags = irqType;
        _lastIrq = irqType;
        SignalCdIrq();
    }

    private byte ReadDataByte()
    {
        if (!_dataReady || _dataFifoPos >= _dataBuf.Length)
        {
            _dataReady = false;
            return 0;
        }

        var b = _dataBuf[_dataFifoPos++];
        if (_dataFifoPos >= _dataBuf.Length) _dataReady = false;
        return b;
    }

    public void DmaReadData(IMemory m, uint addr, uint byteCount)
    {
        if (_readStartTick != 0)
            _readDmaBytes += Math.Min((long)byteCount, Math.Max(0, _dataBuf.Length - _dataFifoPos));
        if (_dmaTraceCount++ < 160)
            Console.WriteLine($"[CDDMA] lba={_lastReadLba} dst={addr:X8} count={byteCount} pos={_dataFifoPos} available={_dataBuf.Length} first={Convert.ToHexString(_dataBuf.AsSpan(Math.Min(_dataFifoPos, _dataBuf.Length), Math.Min(16, Math.Max(0, _dataBuf.Length - _dataFifoPos))))}");
        for (uint i = 0; i < byteCount; i++)
            m.WriteU8(addr + i, _dataFifoPos < _dataBuf.Length ? _dataBuf[_dataFifoPos++] : (byte)0);
        if (_dataFifoPos >= _dataBuf.Length) _dataReady = false;
    }

    public void LoadSectorToFifo(byte[] data)
    {
        _dataBuf = (byte[])data.Clone();
        _dataFifoPos = 0;
        _dataReady = true;
    }

    private void SetInInterrupt(ushort val)
    {
        if (BiosB.IntrEnvInInterruptAddr != 0)
            _m.WriteU16(BiosB.IntrEnvInInterruptAddr, val);
    }

    private void ClearInInterrupt()
    {
        if (BiosB.IntrEnvInInterruptAddr != 0)
            _m.WriteU16(BiosB.IntrEnvInInterruptAddr, 0);
    }

    private void ReadNextSector()
    {
        try
        {
            int bytes = _reading && (_mode & 0x20) != 0 ? 2340 : 2048;
            _dataBuf = _fs.ReadSectorData(_seekLba, bytes);
            _dataFifoPos = 0;
            if (_sectorTraceCount++ < 100)
                Console.WriteLine($"[CDSECTOR] lba={_seekLba} mode={_mode:X2} bytes={_dataBuf.Length} first={Convert.ToHexString(_dataBuf.AsSpan(0, Math.Min(24, _dataBuf.Length)))}");
            DbgReadRun("read", _seekLba);
            _lastReadLba = _seekLba;
            _sectorsRead++;
            _seekLba++;
        }
        catch
        {
            Array.Clear(_dataBuf);
        }
    }

    public DiscFs Fs => _fs;

    public byte DriveStatusByte()
    {
        return DriveStatus();
    }

    public byte[] ReadSectorData(int lba)
    {
        _seekLba = lba;
        ReadNextSector();
        return (byte[])_dataBuf.Clone();
    }

    public byte[] ReadRawSector(int lba)
    {
        return _fs.ReadRawSector(lba);
    }

    public byte[] ReadSectorData(int lba, int size)
    {
        DbgReadRun(size == 2336 ? "readXA" : "read", lba);
        _lastReadLba = lba;
        _sectorsRead++;
        return _fs.ReadSectorData(lba, size);
    }

    public void QueueAsyncSeekL(byte mm, byte ss, byte ff)
    {
        _seekLba = BcdToLba(mm, ss, ff);
        DbgEvent($"async SeekL lba={_seekLba}");
        QueueIrq(3, [DriveStatus()]);
        QueueIrq(2, [DriveStatus()]);
    }

    public void QueueAsyncGetStatus()
    {
        QueueIrq(3, [DriveStatus()]);
    }

    public void QueueAsyncSetMode(byte mode)
    {
        DbgEvent($"async Setmode {mode:X2}");
        QueueIrq(3, [DriveStatus()]);
    }

    public void QueueAsyncReadSector(uint count, uint dstAddr, uint mode)
    {
        DbgEvent($"async ReadSector lba={_seekLba} count={count} dst=0x{dstAddr:X8}");
        for (uint i = 0; i < count; i++)
        {
            ReadNextSector();
            var sectorSize = (mode & 0x30) == 0 ? 2048 : 2048; //fix
            for (var j = 0; j < Math.Min(_dataBuf.Length, sectorSize); j++)
                _m.WriteU8(dstAddr + i * (uint)sectorSize + (uint)j, _dataBuf[j]);
            _seekLba++;
        }

        QueueIrq(3, [DriveStatus()]);
        QueueIrq(1, [DriveStatus()]);
        QueueIrq(2, [DriveStatus()]);
    }


    private bool IsAudioRegion(int lba)
    {
        return lba >= _fs.DataSectors;
    }

    private byte DriveStatus()
    {
        byte s = 0x02;
        if (_reading) s |= 0x20;
        if (_seeking) s |= 0x40;
        if (_playing) s |= 0x80;
        return s;
    }

    private byte[] GetlocL()
    {
        LbaToMsf(_lastReadLba + 150, out var amm, out var ass, out var aff);
        return [amm, ass, aff, _mode, _filterFile, _filterChannel, 0, 0];
    }

    private byte[] GetlocP()
    {
        var abs = _seekLba + 150;
        LbaToMsf(abs, out var amm, out var ass, out var aff);
        var track = 1;
        var rel = _seekLba;
        if (_fs.HasTracks)
            for (var t = _fs.FirstTrack; t <= _fs.LastTrack; t++)
                if (_fs.TrackStartLba(t, out var tl) && _seekLba >= tl)
                {
                    track = t;
                    rel = _seekLba - tl;
                }

        LbaToMsf(rel, out var rmm, out var rss, out var rff);
        return [IntToBcd(track), 0x01, rmm, rss, rff, amm, ass, aff];
    }

    private static byte IntToBcd(int n)
    {
        return (byte)(((n / 10) << 4) | (n % 10));
    }

    private static int BcdToInt(byte b)
    {
        return (b >> 4) * 10 + (b & 0xF);
    }

    //not sure if its correct
    private static void LbaToMsf(int lba, out byte mm, out byte ss, out byte ff)
    {
        if (lba < 0) lba = 0;
        ff = IntToBcd(lba % 75);
        ss = IntToBcd(lba / 75 % 60);
        mm = IntToBcd(lba / 75 / 60);
    }

    private static int BcdToLba(byte mm, byte ss, byte ff)
    {
        var m = (mm >> 4) * 10 + (mm & 0xF);
        var s = (ss >> 4) * 10 + (ss & 0xF);
        var f = (ff >> 4) * 10 + (ff & 0xF);
        return (m * 60 + s) * 75 + f - 150;
    }
}