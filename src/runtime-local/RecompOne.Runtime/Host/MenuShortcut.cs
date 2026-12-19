namespace RecompOne.Runtime.Host;

// The Steam desktop layout can send Escape just before or after a pad event.
internal struct MenuShortcut
{
    private bool escapeHeld, pending, chordHeld, f1Held;
    private long escapeAt, blockedUntil;
    public bool Poll(long now, bool escape, bool f1, int p1, int p2)
    {
        bool chord = p1 == 3 || p2 == 3;
        bool toggle = (chord && !chordHeld) || (f1 && !f1Held);
        if ((p1 | p2) != 0 || f1)
        {
            blockedUntil = now + 150;
            pending = false;
        }
        if (escape && !escapeHeld && now >= blockedUntil)
        {
            escapeAt = now;
            pending = true;
        }
        if (pending && now - escapeAt >= 95)
        {
            toggle = true;
            pending = false;
        }
        escapeHeld = escape;
        chordHeld = chord;
        f1Held = f1;
        return toggle;
    }
}

// As in Run and Gun, allow 95 ms to complete the chord and preserve taps.
internal struct PadPair
{
    private int pending, active;
    private long since, until;
    public int Poll(int buttons, long now)
    {
        if (buttons == 3) { this = default; return 0; }
        if (pending != 0 && (buttons != pending || now - since >= 95))
        {
            active = pending;
            until = now + 55;
            pending = 0;
        }
        if (now >= until && buttons != active) active = 0;
        if (buttons != 0 && pending == 0 && buttons != active)
        {
            pending = buttons;
            since = now;
        }
        return active;
    }
}
