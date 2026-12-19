namespace RecompOne.Runtime.Hle;

// Diagnostic only. Called on the game thread; immutable snapshot read by the UI.
public static class DbzGround168
{
    private const int Size = 23;
    private struct Sample
    {
        public bool Seen, Sent;
        public uint Depth, Cutoff;
        public short Ax, Ay, Bx, By, Cx, Cy, Dx, Dy;
    }
    private static readonly Sample[] Work = new Sample[Size * Size];
    private const int HistorySize = 24;
    private static readonly Sample[][] History = new Sample[HistorySize][];
    private static readonly string[] Modes = new string[HistorySize];
    private static readonly long[] Frames = new long[HistorySize];
    private static readonly int[] Margins = new int[HistorySize];
    private static readonly long[] Serials175 = new long[HistorySize];
    private static readonly int[] ShiftXs175 = new int[HistorySize], ShiftZs175 = new int[HistorySize];
    private static int _shiftX175, _shiftZ175, _shiftLog175;
    private static long _serial175;
    private static int _next, _count;

    static DbzGround168()
    {
        for (int i = 0; i < HistorySize; i++) History[i] = new Sample[Size * Size];
    }
    private static readonly object Gate = new();
    private static string _mode = "";
    private static bool _active;
    private static long _frame;
    private static int _dumps;

    // The grid has 23x23 tiles, each 256 world units; UVs repeat every two tiles.
    // Translate the window by an even number of tiles, never scale the grid or its textures.
    // Control registers 3 (low) and 4 (low) are R31 and R33 of the CURRENT native GTE matrix.
    // Positive camera-space Z is forward; row maps to world Z and column to world X.
    // Only the two native ground routines call this before their original PushMatrix.
    public static void Recenter175(RecompOne.Runtime.Memory.IMemory mem, uint sp)
    {
        _shiftX175 = _shiftZ175 = 0;
        if (GpuHle.WideAspect <= 0f) return;
        int rx = unchecked((short)RecompOne.Runtime.Gte.ReadControl(3));
        int rz = unchecked((short)RecompOne.Runtime.Gte.ReadControl(4));
        int maximum = Math.Max(Math.Abs(rx), Math.Abs(rz));
        // A nearly vertical view does not have a meaningful horizontal forward direction.
        if (maximum < 256) return;
        _shiftX175 = 2 * (int)Math.Round(2.0 * rx / maximum, MidpointRounding.AwayFromZero);
        _shiftZ175 = 2 * (int)Math.Round(2.0 * rz / maximum, MidpointRounding.AwayFromZero);
        // Native origins are local signed 32-bit translations on the current stack.
        // The original call consumes them; no global camera or game memory is altered.
        uint x = sp + 0x30u, z = sp + 0x38u;
        mem.WriteU32(x, unchecked(mem.ReadU32(x) + (uint)(_shiftX175 * 256)));
        mem.WriteU32(z, unchecked(mem.ReadU32(z) + (uint)(_shiftZ175 * 256)));
        int n = ++_shiftLog175;
        if (n <= 24 || n % 600 == 0)
            Console.WriteLine($"[GRID175] frame={_frame+1} direction={rx},{rz} tiles={_shiftX175},{_shiftZ175}");
    }

    public static bool IsOuter175(uint row, uint col)
    {
        if (row <= 1u || row >= 21u || col <= 1u || col >= 21u) return true;
        int oldRow = (int)row + _shiftZ175, oldCol = (int)col + _shiftX175;
        return oldRow >= 0 && oldRow < Size && oldCol >= 0 && oldCol < Size &&
            (oldRow <= 1 || oldRow >= 21 || oldCol <= 1 || oldCol >= 21);
    }

    public static void Begin(string mode)
    {
        _active = GpuHle.WideAspect > 0f;
        if (!_active)
        {
            DbzTriangles172.Stop();
            lock (Gate) { _count = 0; _next = 0; }
            return;
        }
        _mode = mode;
        _serial175 = DbzTriangles172.Begin(mode, _frame + 1);
        DbzDecor176.BindGrid(_serial175, mode);
        Array.Clear(Work);
    }
    public static void Tile(RecompOne.Runtime.Memory.IMemory mem, uint p, uint depth, uint cutoff, uint row, uint col)
    {
        if (!_active || row >= Size || col >= Size) return;
        ref var t = ref Work[(int)row * Size + (int)col];
        t.Seen = true; t.Depth = depth; t.Cutoff = cutoff;
        t.Ax = unchecked((short)mem.ReadU16(p+4u)); t.Ay = unchecked((short)mem.ReadU16(p+6u));
        t.Bx = unchecked((short)mem.ReadU16(p+12u)); t.By = unchecked((short)mem.ReadU16(p+14u));
        t.Cx = unchecked((short)mem.ReadU16(p+20u)); t.Cy = unchecked((short)mem.ReadU16(p+22u));
        t.Dx = unchecked((short)mem.ReadU16(p+28u)); t.Dy = unchecked((short)mem.ReadU16(p+30u));
    }
    public static void Submitted(uint row, uint col)
    {
#if SCENE_TEST
        if (_active && row < Size && col < Size) { ref var t=ref Work[(int)row*Size+(int)col]; ContactAudit.Edge(t.Ax,t.Ay,t.Bx,t.By); ContactAudit.Edge(t.Ax,t.Ay,t.Cx,t.Cy); ContactAudit.Edge(t.Dx,t.Dy,t.Cx,t.Cy); ContactAudit.Edge(t.Dx,t.Dy,t.Bx,t.By); }
#endif
        if (_active && row < Size && col < Size) Work[(int)row * Size + (int)col].Sent = true;
    }
    public static void End()
    {
        if (!_active) return;
        lock (Gate)
        {
            if (_count > 0 && Modes[(_next + HistorySize - 1) % HistorySize] != _mode)
            {
                _count = 0; _next = 0;
            }
            Array.Copy(Work, History[_next], Work.Length);
            Modes[_next] = _mode;
            Frames[_next] = ++_frame;
            Margins[_next] = GpuHle.WideMargin(320);
            Serials175[_next] = _serial175;
            ShiftXs175[_next] = _shiftX175;
            ShiftZs175[_next] = _shiftZ175;
            _next = (_next + 1) % HistorySize;
            _count = Math.Min(HistorySize, _count + 1);
        }
        _active = false;
        DbzTriangles172.End();
    }
    public static void Dump()
    {
        if (GpuHle.WideAspect <= 0f) return;
        var wanted = DbzPixels173.RecentSerials175();
        DbzTriangles172.Dump(wanted);
        DbzDecor176.Dump(wanted);
        var copies = new System.Collections.Generic.List<(Sample[] Tiles, string Mode, long Frame, int Margin, long Serial, int ShiftX, int ShiftZ)>();
        int dump;
        lock (Gate)
        {
            if (_count == 0) return;
            dump = ++_dumps;
            for (int age = 0; age < _count; age++)
            {
                int i = (_next + HistorySize - 1 - age) % HistorySize;
                if (wanted.Length > 0 ? Array.IndexOf(wanted, Serials175[i]) < 0 : age >= 5) continue;
                copies.Add(((Sample[])History[i].Clone(), Modes[i], Frames[i], Margins[i], Serials175[i], ShiftXs175[i], ShiftZs175[i]));
            }
        }
        Console.WriteLine($"[GROUND170] CAPTURE {dump} frames={copies.Count} requested={wanted.Length}");
        for (int age = 0; age < copies.Count; age++)
        {
            var f = copies[age];
            DumpFrame(f.Tiles, f.Mode, f.Frame, f.Margin, dump, age, f.Serial, f.ShiftX, f.ShiftZ);
        }
        Console.WriteLine($"[GROUND170] CAPTURE END {dump}");
    }

    private static void DumpFrame(Sample[] copy, string mode, long frame, int margin, int dump, int age, long serial, int shiftX, int shiftZ)
    {
        Console.WriteLine($"[GROUND168] SNAPSHOT {mode} frame={frame} dump={dump} margin={margin} age={age} serial={serial} shiftX={shiftX} shiftZ={shiftZ}");
        for (int i=0; i<copy.Length; i++)
        {
            var t=copy[i];
            if (!t.Seen) continue;
            bool nativeDepth = unchecked((int)t.Cutoff) < unchecked((int)(t.Depth + 64u));
            Console.WriteLine($"[GROUND168] row={i/Size} col={i%Size} sent={(t.Sent?1:0)} nativeDepth={(nativeDepth?1:0)} ot={unchecked((int)t.Depth)} cutoff={unchecked((int)t.Cutoff)} xy={t.Ax},{t.Ay};{t.Bx},{t.By};{t.Cx},{t.Cy};{t.Dx},{t.Dy}");
        }
        Console.WriteLine("[GROUND168] END");
    }
}
