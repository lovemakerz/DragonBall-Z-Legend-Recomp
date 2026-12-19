using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Silk.NET.OpenGL;

namespace RecompOne.Runtime.Hle;

// Read-only diagnostic. Captures raw game pixels, never the desktop or menus.
// Calls are made on the OpenGL owner thread, before/after the ground batch and at presentation.
public sealed class DbzPixels173
{
    private const int HistoryLimit = 10, FileFrameLimit = 120;
    private sealed record Image(int W, int H, byte[] Rgba);
    private sealed class Pair
    {
        public long Serial, RenderFrame;
        public int X, Y, Batches;
        public Image? Before, After;
    }
    private sealed record Snapshot(long Serial, long RenderFrame, int X, int Y, int Batches,
        Image Before, Image After, Image Final);
    private readonly Dictionary<(int X, int Y), Pair> _pairs = new();
    private static readonly object Gate = new();
    private static readonly Queue<Snapshot> History = new();
    private static readonly HashSet<long> Saved = new();
    private static int _dumps;
    private static long _lastPresented;
    private uint _fbo, _tex;
    private int _w, _h;
    private bool _failed = Environment.GetEnvironmentVariable("DBZ_DIAG") != "1";

    private unsafe Image Read(GL gl, uint source, int sw, int sh, int w, int h)
    {
        // Both callers disable scissor, and re-establish their normal draw state afterwards.
        try
        {
            if (_fbo == 0)
            {
                _tex = gl.GenTexture();
                _fbo = gl.GenFramebuffer();
            }
            if (_w != w || _h != h)
            {
                gl.ActiveTexture(TextureUnit.Texture0);
                gl.BindTexture(TextureTarget.Texture2D, _tex);
                gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba8, (uint)w, (uint)h, 0,
                    PixelFormat.Rgba, PixelType.UnsignedByte, null);
                gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)GLEnum.Nearest);
                gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)GLEnum.Nearest);
                gl.BindFramebuffer(FramebufferTarget.Framebuffer, _fbo);
                gl.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0,
                    TextureTarget.Texture2D, _tex, 0);
                if ((uint)gl.CheckFramebufferStatus(FramebufferTarget.Framebuffer) != 0x8CD5u)
                    throw new InvalidOperationException("diagnostic framebuffer incomplete");
                _w = w; _h = h;
            }
            gl.BindFramebuffer(FramebufferTarget.ReadFramebuffer, source);
            gl.BindFramebuffer(FramebufferTarget.DrawFramebuffer, _fbo);
            gl.BlitFramebuffer(0, 0, sw, sh, 0, 0, w, h,
                ClearBufferMask.ColorBufferBit, BlitFramebufferFilter.Nearest);
            gl.BindFramebuffer(FramebufferTarget.ReadFramebuffer, _fbo);
            var pixels = new byte[checked(w * h * 4)];
            gl.ReadPixels(0, 0, (uint)w, (uint)h, PixelFormat.Rgba, PixelType.UnsignedByte, pixels.AsSpan());
            return new Image(w, h, pixels);
        }
        finally
        {
            gl.BindFramebuffer(FramebufferTarget.Framebuffer, source);
        }
    }
    private void Fail(Exception ex)
    {
        _failed = true;
        Console.WriteLine($"[PIX173] diagnostic disabled: {ex.Message}");
    }
    public void Ground(GL gl, uint fbo, int sw, int sh, int w, int h, int x, int y,
        long token, long renderFrame, bool before)
    {
        if (_failed || token == 0 || GpuHle.WideAspect <= 0f || w <= 0 || h <= 0 || w > 640 || h > 512) return;
        try
        {
            long serial = token >> 16;
            var key = (x, y);
            if (!_pairs.TryGetValue(key, out var p) || p.Serial != serial)
            {
                p = new Pair { Serial = serial, RenderFrame = renderFrame, X = x, Y = y };
                _pairs[key] = p;
            }
            if (before)
            {
                if (p.Before == null) p.Before = Read(gl, fbo, sw, sh, w * 2, h * 2);
                p.Batches++;
            }
            else if (p.Before != null)
                p.After = Read(gl, fbo, sw, sh, w * 2, h * 2);
        }
        catch (Exception ex) { Fail(ex); }
    }
    public void Present(GL gl, uint fbo, int sw, int sh, int w, int h, int x, int y)
    {
        if (_failed || GpuHle.WideAspect <= 0f || w <= 0 || h <= 0 || w > 640 || h > 512) return;
        try
        {
            if (!_pairs.TryGetValue((x, y), out var p) || p.Before == null || p.After == null || p.Serial <= _lastPresented ||
                p.Before.W != w * 2 || p.Before.H != h * 2) return;
            var final = Read(gl, fbo, sw, sh, w * 2, h * 2);
            lock (Gate)
            {
                History.Enqueue(new Snapshot(p.Serial, p.RenderFrame, x, y, p.Batches, p.Before, p.After, final));
                while (History.Count > HistoryLimit) History.Dequeue();
                _lastPresented = p.Serial;
            }
        }
        catch (Exception ex) { Fail(ex); }
    }
    // Top-down 24-bit BMP: matches the PS1 coordinate convention (row 0 = game top).
    private static void SaveBmp(string file, Image img)
    {
        int stride = (img.W * 3 + 3) & ~3;
        using var stream = File.Create(file);
        using var writer = new BinaryWriter(stream);
        writer.Write((ushort)0x4D42); writer.Write(54 + stride * img.H);
        writer.Write(0); writer.Write(54); writer.Write(40); writer.Write(img.W); writer.Write(-img.H);
        writer.Write((ushort)1); writer.Write((ushort)24); writer.Write(0); writer.Write(stride * img.H);
        writer.Write(0); writer.Write(0); writer.Write(0); writer.Write(0);
        var row = new byte[stride];
        for (int y = 0; y < img.H; y++)
        {
            for (int x = 0; x < img.W; x++)
            {
                int src = (y * img.W + x) * 4, dst = x * 3;
                row[dst] = img.Rgba[src + 2]; row[dst + 1] = img.Rgba[src + 1]; row[dst + 2] = img.Rgba[src];
            }
            writer.Write(row);
        }
    }
    public static long[] RecentSerials175()
    {
        lock (Gate) return History.Select(f => f.Serial).ToArray();
    }
    public static void Dump()
    {
        if (GpuHle.WideAspect <= 0f) return;
        try
        {
            Snapshot[] frames; int dump;
            lock (Gate) { frames = History.ToArray(); dump = ++_dumps; }
            var folder = Path.Combine(AppContext.BaseDirectory, "DIAG_PIXELS173");
            Directory.CreateDirectory(folder);
            Console.WriteLine($"[PIX173] CAPTURE {dump} frames={frames.Length}");
            foreach (var f in frames)
            {
                var name = $"grid_{f.Serial:D8}";
                Console.WriteLine($"[PIX173] frame={f.Serial} glframe={f.RenderFrame} target={f.X},{f.Y} batches={f.Batches} size={f.Final.W}x{f.Final.H} file={name}");
                if (Saved.Contains(f.Serial)) continue;
                if (Saved.Count >= FileFrameLimit) { Console.WriteLine("[PIX173] disk limit reached"); break; }
                SaveBmp(Path.Combine(folder, name + "_01_before.bmp"), f.Before);
                SaveBmp(Path.Combine(folder, name + "_02_ground.bmp"), f.After);
                SaveBmp(Path.Combine(folder, name + "_03_final.bmp"), f.Final);
                Saved.Add(f.Serial);
            }
            Console.WriteLine($"[PIX173] CAPTURE END {dump}");
        }
        catch (Exception ex) { Console.WriteLine($"[PIX173] capture error: {ex.Message}"); }
    }
    public void Dispose(GL gl)
    {
        if (_fbo != 0) gl.DeleteFramebuffer(_fbo);
        if (_tex != 0) gl.DeleteTexture(_tex);
        _fbo = _tex = 0;
        _pairs.Clear();
        lock (Gate) { History.Clear(); _lastPresented = 0; }
    }
}
