namespace RecompOne.Runtime.Hle;

public static class GpuHle
{
    public static bool Active { get; set; }
    public static IGpuBackend? Backend { get; set; }

    private static volatile float _wideAspect132;
    public static float WideAspect { get => _wideAspect132; set => _wideAspect132 = value; }

    private static bool _combat;
    private static bool? _wide;
    public static bool DbzWideEnabled132 => _wide ??= Environment.GetEnvironmentVariable("DBZ_43") != "1"
        && Config.Settings.Get("dbz.wideCombat", true);
    public static void ToggleCombatAspect()
    {
        _wide = !DbzWideEnabled132;
        Config.Settings.Set("dbz.wideCombat", _wide.Value);
        Config.Settings.SaveIfDirty();
        SetDbzWide132(_combat);
    }
    public static void SetDbzWide132(bool combat)
    {
        _combat = combat;
        float wanted = DbzWideEnabled132 && combat ? 16f / 9f : 0f;
        if (WideAspect == wanted) return;
        WideAspect = wanted;
        Console.WriteLine(wanted > 0f ? "[WIDE132] combat: native 16:9 margins" : "[WIDE132] original 4:3");
    }
    private static readonly System.Collections.Generic.HashSet<uint> DbzHudPackets133 = new();
    private static int _hudMarks133, _hudHits133;
    private static readonly System.Collections.Generic.Dictionary<uint, int> DbzHudSides137 = new();
    public static void MarkDbzTeamHud137(uint packet, uint index)
    {
        if (WideAspect <= 0f || index >= 12u) return;
        lock (DbzHudPackets133) DbzHudSides137[(packet + 4u) & RecompOne.Runtime.Runtime.RamWordMask] = index < 6u ? -1 : 1;
    }
    public static int DbzHudSide137(uint command)
    {
        if (WideAspect <= 0f || command == 0u) return 0;
        lock (DbzHudPackets133)
            return DbzHudSides137.TryGetValue(command & RecompOne.Runtime.Runtime.RamWordMask, out var side) ? side : 0;
    }
    public static void BeginDbzFrame133()
    {
        DbzDecor176.BeginFrame();
#if SCENE_TEST
        Host.Replay.Combat++;
#endif
        DbzGroundSummary138();
        lock (GroundPackets164) GroundPackets164.Clear();
        lock (DbzHudPackets133)
        {
            DbzHudPackets133.Clear();
            DbzHudSides137.Clear();
        }
    }
    public static void MarkDbzHud133(uint packet)
    {
        if (WideAspect <= 0f) return;
        lock (DbzHudPackets133) DbzHudPackets133.Add((packet + 4u) & RecompOne.Runtime.Runtime.RamWordMask);
        if (System.Threading.Interlocked.Increment(ref _hudMarks133) <= 8)
            Console.WriteLine($"[WIDE133] HUD packet={packet:X8}");
    }
    public static bool IsDbzHud133(uint command)
    {
        if (WideAspect <= 0f || command == 0u) return false;
        bool found;
        lock (DbzHudPackets133) found = DbzHudPackets133.Contains(command & RecompOne.Runtime.Runtime.RamWordMask);
        if (found && System.Threading.Interlocked.Increment(ref _hudHits133) <= 8)
            Console.WriteLine($"[WIDE133] HUD clip command={command:X8}");
        return found;
    }
    public static bool DbzVisibleX133(uint x)
    {
        if (WideAspect <= 0f) return x < 320u;
        int signed = unchecked((short)x);
        int margin = WideMargin(320);
        return signed >= -margin && signed < 320 + margin;
    }
    private static int _groundAdded134, _flashSeen134, _flashRejected134;
    // The original terrain grid accepts a quad only if at least one vertex
    // passes its unsigned 520x440 test. Keep that path unchanged and admit
    // additional signed quads whose bounds intersect the extended viewport.
    public static bool DbzGroundExtra134(RecompOne.Runtime.Memory.IMemory mem, uint p)
    {
        if (WideAspect <= 0f) return false;
        int x0 = 32767, x1 = -32768, y0 = 32767, y1 = -32768;
        for (uint i = 0; i < 4; i++)
        {
            ushort ux = mem.ReadU16(p + 4u + i * 8u);
            ushort uy = mem.ReadU16(p + 6u + i * 8u);
            if (ux < 520 && uy < 440) return false; // original test accepts it
            int x = unchecked((short)ux), y = unchecked((short)uy);
            x0 = Math.Min(x0, x); x1 = Math.Max(x1, x);
            y0 = Math.Min(y0, y); y1 = Math.Max(y1, y);
        }
        int margin = WideMargin(320);
        bool visible = x1 >= -margin && x0 < 320 + margin && y1 >= 0 && y0 < 240;
        if (visible && System.Threading.Interlocked.Increment(ref _groundAdded134) <= 24)
            Console.WriteLine($"[WIDE134] extra ground quad x={x0}..{x1} y={y0}..{y1} margin={margin}");
        return visible;
    }
    // Known GT4 effect in VS/GAME: 2x1 white-pattern texture, original
    // rectangle (-2,-2)..(322,242). Do not touch UVs, RGB, blend or OT.
    public static void DbzFlashPacket134(RecompOne.Runtime.Memory.IMemory mem, uint p, uint expected)
    {
        if (p != expected) return;
        byte cmd = mem.ReadU8(p + 7u);
        if ((cmd & 0xFE) != 0x3E ||
            unchecked((short)mem.ReadU16(p + 10u)) != -2 ||
            unchecked((short)mem.ReadU16(p + 22u)) != -2 ||
            mem.ReadU16(p + 34u) != 242 || mem.ReadU16(p + 46u) != 242)
        {
            if (WideAspect > 0f && System.Threading.Interlocked.Increment(ref _flashRejected134) <= 8)
                Console.WriteLine($"[WIDE134] flash packet rejected p={p:X8} cmd={cmd:X2} y={mem.ReadU16(p+10u):X4},{mem.ReadU16(p+22u):X4},{mem.ReadU16(p+34u):X4},{mem.ReadU16(p+46u):X4}");
            return;
        }
        int margin = WideMargin(320);
        // Restore original coordinates in 4:3, including after a mode switch.
        ushort left = unchecked((ushort)(-2 - margin));
        ushort right = (ushort)(322 + margin);
        mem.WriteU16(p + 8u, left); mem.WriteU16(p + 20u, right);
        mem.WriteU16(p + 32u, left); mem.WriteU16(p + 44u, right);
        if (margin > 0 && System.Threading.Interlocked.Increment(ref _flashSeen134) <= 24)
            Console.WriteLine($"[WIDE134] textured flash p={p:X8} x={-2-margin}..{322+margin} rgb={mem.ReadU8(p+4u)},{mem.ReadU8(p+5u)},{mem.ReadU8(p+6u)} cmd={cmd:X2}");
    }
    private static int _groundDepth135, _flashFt135, _flashFtRejected135;
    // Extra far tiles are allowed only in the newly exposed lateral bands.
    // Never change the central scene, the original ordering-table index or near clipping.
    private static int _groundNew138, _groundRejected138, _groundEdge138;
    private static int _groundAdded152, _groundOuter169, _groundInterior171;
    private static int _groundSide164, _groundDepthInvalid164, _groundRasterReject164, _horizon165, _horizonReject165, _horizonHalf167, _horizonFold167;
    private static readonly System.Collections.Generic.HashSet<uint> GroundPackets164 = new();
    public static void MarkDbzGround164(uint packet)
    {
        if (WideAspect <= 0f) return;
        lock (GroundPackets164) GroundPackets164.Add((packet + 4u) & RecompOne.Runtime.Runtime.RamWordMask);
    }
    public static void GroundRasterReject164(uint command, int ax, int ay, int bx, int by, int cx, int cy)
    {
        if (WideAspect <= 0f || command == 0u) return;
        lock (GroundPackets164)
            if (!GroundPackets164.Contains(command & RecompOne.Runtime.Runtime.RamWordMask)) return;
        if (System.Threading.Interlocked.Increment(ref _groundRasterReject164) <= 64)
            Console.WriteLine($"[GROUND164] PS1 triangle size reject packet={command:X8} a={ax},{ay} b={bx},{by} c={cx},{cy}");
    }
    private static int _groundFrame138, _groundExtraFrame138, _groundRejectFrame138, _groundEdgeFrame138;
    private static int _groundMaxGap138;
    public static bool DbzGroundDepth135(RecompOne.Runtime.Memory.IMemory mem, uint p, uint ot, uint cutoff, uint row, uint col)
    {
        if (WideAspect <= 0f) return false;
        bool invalidDepth164 = ot >= 2048u || cutoff > 2048u || ot + 64u > cutoff;
        int x0 = 32767, x1 = -32768, y0 = 32767, y1 = -32768;
        for (uint i = 0; i < 4; i++)
        {
            int x = unchecked((short)mem.ReadU16(p + 4u + i * 8u));
            int y = unchecked((short)mem.ReadU16(p + 6u + i * 8u));
            x0 = Math.Min(x0, x); x1 = Math.Max(x1, x);
            y0 = Math.Min(y0, y); y1 = Math.Max(y1, y);
        }
        int margin = WideMargin(320);
        bool inView = x1 >= -margin && x0 < 320 + margin && y1 >= 0 && y0 < 240;
        if (invalidDepth164)
        {
            if (inView && x1 > x0 && y1 > y0 && System.Threading.Interlocked.Increment(ref _groundDepthInvalid164) <= 64)
                Console.WriteLine($"[GROUND164] depth reject row={row} col={col} x={x0}..{x1} y={y0}..{y1} ot={unchecked((int)ot)} cutoff={unchecked((int)cutoff)}");
            return false;
        }
        uint gap = cutoff - (ot + 64u);
        bool oldVisible = gap <= 192u && (x0 < 0 && x1 <= 12 || x1 > 320 && x0 >= 308) && inView;
        if (oldVisible)
        {
            if (System.Threading.Interlocked.Increment(ref _groundDepth135) <= 32)
                Console.WriteLine($"[WIDE135] extra far ground x={x0}..{x1} y={y0}..{y1} ot={ot} cutoff={cutoff}");
            return true;
        }
        // A tile can bridge the old screen edge and the new side band. Permit
        // one margin of overlap plus the old 12 px, not arbitrary central tiles.
        bool lateral = x0 < 0 || x1 > 320;
        // V169: snapshot evidence: 24 rejected, coherent small outer-ring quads, gap 10..441.
        // Keep existing projection, UVs and OT; do not admit large/saturated or back-facing quads.
        // V171: capture 3 shows a hole surrounded by submitted outer-ring tiles.
        // Recover small, correctly wound interior quads near the original depth cutoff.
        // Keep the existing outer-ring allowance; interior allowance is only 192.
        bool outer171 = DbzGround168.IsOuter175(row, col);
        if (inView && !lateral && (outer171 ? gap <= 512u : gap <= 192u) &&
            x1 - x0 >= 4 && x1 - x0 <= 96 && y1 - y0 >= 1 && y1 - y0 <= 16)
        {
            int aX169 = unchecked((short)mem.ReadU16(p+4u)), aY169 = unchecked((short)mem.ReadU16(p+6u));
            int bX169 = unchecked((short)mem.ReadU16(p+12u)), bY169 = unchecked((short)mem.ReadU16(p+14u));
            int cX169 = unchecked((short)mem.ReadU16(p+20u)), cY169 = unchecked((short)mem.ReadU16(p+22u));
            int dX169 = unchecked((short)mem.ReadU16(p+28u)), dY169 = unchecked((short)mem.ReadU16(p+30u));
            long areaA169 = (long)(bX169-aX169)*(cY169-aY169) - (long)(bY169-aY169)*(cX169-aX169);
            long areaB169 = (long)(cX169-bX169)*(dY169-bY169) - (long)(cY169-bY169)*(dX169-bX169);
            if (areaA169 < 0 && areaB169 > 0)
            {
                _groundExtraFrame138++;
                if (outer171)
                {
                    if (System.Threading.Interlocked.Increment(ref _groundOuter169) <= 128)
                        Console.WriteLine($"[GROUND169] outer tile restored row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap} areas={areaA169},{areaB169}");
                }
                else if (System.Threading.Interlocked.Increment(ref _groundInterior171) <= 128)
                    Console.WriteLine($"[GROUND171] interior tile restored row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap} areas={areaA169},{areaB169}");
                return true;
            }
        }
        // A very thin distant grid-edge tile may cross the centre of the new view.
        // Keep native coordinates/UVs and ordering; never admit a folded or degenerate quad.
        bool horizon165 = inView && DbzGround168.IsOuter175(row, col) &&
            x1 - x0 >= 4 && x1 - x0 <= 96 && y1 - y0 >= 1 && y1 - y0 <= 3;
        if (horizon165 && !lateral && gap <= 512u)
        {
            int ax = unchecked((short)mem.ReadU16(p+4u)), ay = unchecked((short)mem.ReadU16(p+6u));
            int bx = unchecked((short)mem.ReadU16(p+12u)), by = unchecked((short)mem.ReadU16(p+14u));
            int cx = unchecked((short)mem.ReadU16(p+20u)), cy = unchecked((short)mem.ReadU16(p+22u));
            int dx = unchecked((short)mem.ReadU16(p+28u)), dy = unchecked((short)mem.ReadU16(p+30u));
            long area1 = (long)(bx-ax)*(cy-ay) - (long)(by-ay)*(cx-ax);
            long area2 = (long)(cx-bx)*(dy-by) - (long)(cy-by)*(dx-bx);
            // V167: integer PS1 projection can collapse one half of a distant quad.
            // Its other half is still drawable. Keep rejecting a folded quad or two zero-area halves.
            bool singleHalf167 = (area1 == 0) != (area2 == 0);
            bool coherent167 = area1 != 0 && area2 != 0 && (area1 > 0) != (area2 > 0);
            if (singleHalf167 || coherent167)
            {
                _groundExtraFrame138++;
                if (singleHalf167 && System.Threading.Interlocked.Increment(ref _horizonHalf167) <= 64)
                    Console.WriteLine($"[GROUND167] one drawable half row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap} areas={area1},{area2}");
                if (System.Threading.Interlocked.Increment(ref _horizon165) <= 64)
                    Console.WriteLine($"[GROUND165] thin horizon tile row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap}");
                return true;
            }
            if (System.Threading.Interlocked.Increment(ref _horizonFold167) <= 64)
                Console.WriteLine($"[GROUND167] still rejected row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap} areas={area1},{area2} xy={ax},{ay};{bx},{by};{cx},{cy};{dx},{dy}");
        }
        if (horizon165 && !lateral && System.Threading.Interlocked.Increment(ref _horizonReject165) <= 64)
            Console.WriteLine($"[GROUND165] horizon rejected row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap}");
        if (!inView || !lateral || x1 <= x0 || y1 <= y0) return false;
        int overlap = margin + 12;
        bool candidate = (x0 < 0 && x1 <= overlap || x1 > 320 && x0 >= 320 - overlap);
        bool edge = row == 0u || row == 22u || col == 0u || col == 22u;
        _groundMaxGap138 = Math.Max(_groundMaxGap138, (int)gap);
        // V152: extend only the physical grid edge, where V151 measured
        // six rejected visible candidates with depth gaps 394..427.
        uint depthLimit152 = 512u; // V154: includes the four rejected interior lateral tiles
        // V164: a small far tile wholly in the new side band cannot cover the
        // original picture. Allow an extra 128 depth units only for such tiles.
        bool sideOnly164 = (x1 <= 0 || x0 >= 320) && x1 - x0 <= 128 && y1 - y0 <= 128;
        if (sideOnly164 && gap > depthLimit152 && gap <= 640u)
        {
            _groundExtraFrame138++;
            if (System.Threading.Interlocked.Increment(ref _groundSide164) <= 64)
                Console.WriteLine($"[GROUND164] extra side-only tile row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap}");
            return true;
        }
        if (candidate && gap <= depthLimit152)
        {
            _groundExtraFrame138++;
            if (gap > 384u && System.Threading.Interlocked.Increment(ref _groundAdded152) <= 32)
                Console.WriteLine($"[WIDE154] lateral tile restored row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap} limit={depthLimit152}");
            if (System.Threading.Interlocked.Increment(ref _groundNew138) <= 32)
                Console.WriteLine($"[WIDE138] extra tile row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap}");
            return true;
        }
        _groundRejectFrame138++;
        if (System.Threading.Interlocked.Increment(ref _groundRejected138) <= 32)
            Console.WriteLine($"[WIDE138] rejected tile row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap} overlapOk={candidate}");
        if (edge)
        {
            _groundEdgeFrame138++;
            if (System.Threading.Interlocked.Increment(ref _groundEdge138) <= 16)
                Console.WriteLine($"[WIDE138] rejected physical edge row={row} col={col} x={x0}..{x1} y={y0}..{y1} gap={gap}");
        }
        return false;
    }
    private static void DbzGroundSummary138()
    {
        if (WideAspect <= 0f || ++_groundFrame138 < 120) return;
        Console.WriteLine($"[WIDE138] last 120 frames extra={_groundExtraFrame138} rejected={_groundRejectFrame138} rejectedGridEdge={_groundEdgeFrame138} maxGap={_groundMaxGap138}");
        _groundFrame138 = _groundExtraFrame138 = _groundRejectFrame138 = _groundEdgeFrame138 = _groundMaxGap138 = 0;
    }
    // Second, independent screen overlay: FT4 packet (9 GP0 words), constant UV.
    // Restore 4:3 coordinates if the same packet is used after switching modes.
    public static void DbzFlashFt135(RecompOne.Runtime.Memory.IMemory mem, uint p, uint expected)
    {
        if (p != expected) return;
        byte cmd = mem.ReadU8(p + 7u);
        if ((mem.ReadU32(p) >> 24) != 9u || (cmd & 0xFE) != 0x2E) return;
        int left = unchecked((short)mem.ReadU16(p + 8u));
        int right = unchecked((short)mem.ReadU16(p + 16u));
        if (left != unchecked((short)mem.ReadU16(p + 24u)) || right != unchecked((short)mem.ReadU16(p + 32u)) ||
            (left != 0 && left != -54) || right != 320 - left ||
            mem.ReadU16(p + 10u) != 0 || mem.ReadU16(p + 18u) != 0 ||
            mem.ReadU16(p + 26u) != 240 || mem.ReadU16(p + 34u) != 240 ||
            mem.ReadU8(p + 12u) != mem.ReadU8(p + 20u) || mem.ReadU8(p + 12u) != mem.ReadU8(p + 28u) ||
            mem.ReadU8(p + 12u) != mem.ReadU8(p + 36u))
        {
            if (WideAspect > 0f && System.Threading.Interlocked.Increment(ref _flashFtRejected135) <= 8)
                Console.WriteLine($"[WIDE135] FT4 rejected p={p:X8} xy={left},{right} cmd={cmd:X2}");
            return;
        }
        int margin = WideMargin(320);
        ushort l = unchecked((ushort)-margin), r = (ushort)(320 + margin);
        mem.WriteU16(p + 8u, l); mem.WriteU16(p + 16u, r);
        mem.WriteU16(p + 24u, l); mem.WriteU16(p + 32u, r);
        if (margin > 0 && System.Threading.Interlocked.Increment(ref _flashFt135) <= 32)
            Console.WriteLine($"[WIDE135] FT4 full-screen p={p:X8} x={-margin}..{320+margin} rgb={mem.ReadU8(p+4u)},{mem.ReadU8(p+5u)},{mem.ReadU8(p+6u)}");
    }
    public static float OutputAspect { get; set; } = 4f / 3f;

    public static float SourceAspect { get; set; } = 4f / 3f;
    public static int LastDisplayW { get; set; }
    public static int LastDisplayH { get; set; }
    public static float TargetAspect { get; set; } = 4f / 3f;
    public const float BaseAspect = 4f / 3f;

    public struct DispRect
    {
        public int X, Y, W, H;
        public long Stamp;
        public bool Valid;
    }

    private static readonly DispRect[] _rects = new DispRect[2];
    private static readonly DispRect[] _frozen = new DispRect[2];
    private static long _stamp;
    private static long _frozenVersion;
    private static bool _holding;
    
    public static void Hold()
    {
        Array.Copy(_rects, _frozen, _rects.Length);
        _frozenVersion = RectVersion;
        _holding = true;
    }
    
    public static void Release()
    {
        _holding = false;
    }

    public static void NotifyDisplay(int x, int y, int w, int h)
    {
        if (w <= 0 || h <= 0) return;
        var slot = -1;
        for (var i = 0; i < _rects.Length; i++)
            if (_rects[i].Valid && _rects[i].X == x && _rects[i].Y == y)
            {
                slot = i;
                break;
            }

        if (slot < 0)
        {
            slot = 0;
            for (var i = 1; i < _rects.Length; i++)
                if (!_rects[i].Valid || _rects[i].Stamp < _rects[slot].Stamp)
                    slot = i;
        }

        _rects[slot] = new DispRect { X = x, Y = y, W = w, H = h, Stamp = ++_stamp, Valid = true };
        RectVersion++;
    }

    public static long RectVersion { get; private set; }
    
    public static long ViewVersion => _holding ? _frozenVersion : RectVersion;

    public static int RectCount => _rects.Length;

    public static DispRect GetRect(int i)
    {
        return _holding ? _frozen[i] : _rects[i];
    }

    public static int WideMargin(int w)
    {
        if (WideAspect <= 0f) return 0;
        var source = SourceAspect > 0f ? SourceAspect : BaseAspect;
        var wide = (int)MathF.Ceiling(w * WideAspect / source);
        return Math.Max(0, (wide - w + 1) / 2);
    }
}