using System.Numerics;
using System.Globalization;

namespace RecompOne.UI;

// Console-style presentation of the original game. No timing or emulation changes.
public sealed class DbzConsole157 : ImGuiInterface
{
    private const string Credit = "Recomp by LoVeMaKeRz";

    private bool _backWasDown;
    protected override bool KeepsLayout => false;

    protected override void RegisterPopups()
    {
        base.RegisterPopups();
        PopupManager.Register(new ConsoleOptions157());
    }

    protected override void RegisterMenus()
    {
        Localization.Merge("""{"strings":{"dbz157.options":{"fr-FR":"Options PC","en":"PC Options"},"dbz157.resume":{"fr-FR":"Reprendre le jeu","en":"Resume game"},"dbz157.settings":{"fr-FR":"Paramètres","en":"Settings"},"dbz157.shaders":{"fr-FR":"Shaders","en":"Shaders"},"dbz157.packs":{"fr-FR":"Mods et packs de textures","en":"Mods and texture packs"},"dbz157.mods":{"fr-FR":"Gestion des mods","en":"Manage mods"},"dbz157.cheats":{"fr-FR":"Cheats (appliqués au titre / à la sélection)","en":"Cheats (applied at title / selection)"},"dbz157.characters":{"fr-FR":"Tous les personnages","en":"Unlock all characters"},"dbz157.characters_pending":{"fr-FR":"Tous les personnages - en attente","en":"Unlock all characters - pending"},"dbz157.sp":{"fr-FR":"Débloquer le mode SP","en":"Unlock SP mode"},"dbz157.sp_pending":{"fr-FR":"Débloquer le mode SP - en attente","en":"Unlock SP mode - pending"},"dbz157.restart":{"fr-FR":"Redémarrer le jeu","en":"Restart game"},"dbz157.quit":{"fr-FR":"Quitter le jeu","en":"Quit game"},"dbz157.shortcut":{"fr-FR":"START + SELECT / Échap : ouvrir ou fermer","en":"START + SELECT / Esc: open or close"},"dbz157.nav":{"fr-FR":"Croix / A : valider   Cercle / B : retour","en":"Cross / A: confirm   Circle / B: back"},"dbz157.background":{"fr-FR":"Le jeu continue en arrière-plan.","en":"The game continues in the background."},"dbz157.language_auto":{"fr-FR":"Langue : Auto ({0})","en":"Language: Auto ({0})"},"dbz157.language_fr":{"fr-FR":"Langue : Français","en":"Language: French"},"dbz157.language_en":{"fr-FR":"Langue : Anglais","en":"Language: English"},"dbz157.langname_fr":{"fr-FR":"Français","en":"French"},"dbz157.langname_en":{"fr-FR":"Anglais","en":"English"}}}""");
    }

    protected override void Configure()
    {
        base.Configure();
        ApplyLanguage164();
    }

    internal static string Preference164 => InterfaceOptions.Language.Value switch
    {
        "fr-FR" or "fr" => "fr-FR",
        "en" => "en",
        _ => ""
    };
    private static string SystemLanguage164 => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "fr" ? "fr-FR" : "en";
    internal static void ApplyLanguage164()
    {
        var preference = Preference164;
        Localization.SetLanguage(preference.Length == 0 ? SystemLanguage164 : preference);
        Console.WriteLine($"[UI164] language={Localization.CurrentCode} preference={(preference.Length == 0 ? "auto" : preference)}");
    }
    internal static string LanguageLabel164 => Preference164 switch
    {
        "fr-FR" => Localization.T("dbz157.language_fr"),
        "en" => Localization.T("dbz157.language_en"),
        _ => Localization.T("dbz157.language_auto", Localization.T(SystemLanguage164 == "fr-FR" ? "dbz157.langname_fr" : "dbz157.langname_en"))
    };
    internal static void NextLanguage164()
    {
        InterfaceOptions.Language.Value = Preference164 switch { "" => "fr-FR", "fr-FR" => "en", _ => "" };
        ApplyLanguage164();
        Settings.SaveIfDirty();
    }

    public override void BeginFrame(double delta)
    {
        var root = PopupManager.Get<ConsoleOptions157>();
        var pad = InputManager.MenuPad;
        if (InputManager.ConsumeConsoleToggle157())
        {
            if (root?.IsOpen == true)
            {
                PopupManager.CloseAll();
                Console.WriteLine("[UI164] options closed by shortcut");
            }
            else if (!PopupManager.AnyOpen && root != null)
            {
                root.Open();
                RecompOne.Runtime.Hle.DbzGround168.Dump();
                RecompOne.Runtime.Hle.DbzPixels173.Dump();
                Console.WriteLine("[UI164] options opened by shortcut");
            }
            else if (PopupManager.AnyOpen && !PopupManager.TopChildWasOpen)
                PopupManager.CloseTop();
        }
        // B / Circle closes the top menu, not the entire options stack.
        // Let ImGui close a combo or other child widget first.
        if (pad.Back && !_backWasDown && PopupManager.AnyOpen && !PopupManager.TopChildWasOpen)
            PopupManager.CloseTop();
        _backWasDown = pad.Back;
        InputManager.ConsoleCapture157 = PopupManager.AnyOpen;
        bool rootNavigation165 = root?.IsOpen == true && PopupManager.TopIndex == 0 && !PopupManager.TopChildWasOpen;
        root?.Navigate165(pad, rootNavigation165, delta);
        FeedPad(pad, PopupManager.AnyOpen, rootNavigation165);
        base.BeginFrame(delta);
        HostWindow.ClearColor = Vector3.Zero;
    }

    private static void FeedPad(in MenuPadState pad, bool active, bool rootNavigation165)
    {
        var io = ImGui.GetIO();
        io.ConfigFlags |= ImGuiConfigFlags.NavEnableGamepad | ImGuiConfigFlags.NavEnableKeyboard;
        if (InputManager.IsPadConnected(0) || InputManager.IsPadConnected(1))
            io.BackendFlags |= ImGuiBackendFlags.HasGamepad;
        else
            io.BackendFlags &= ~ImGuiBackendFlags.HasGamepad;
        io.AddKeyEvent(ImGuiKey.GamepadDpadUp, active && !rootNavigation165 && pad.Up);
        io.AddKeyEvent(ImGuiKey.GamepadDpadDown, active && !rootNavigation165 && pad.Down);
        io.AddKeyEvent(ImGuiKey.GamepadDpadLeft, active && !rootNavigation165 && pad.Left);
        io.AddKeyEvent(ImGuiKey.GamepadDpadRight, active && !rootNavigation165 && pad.Right);
        io.AddKeyEvent(ImGuiKey.GamepadFaceDown, active && !rootNavigation165 && pad.Accept);
        io.AddKeyEvent(ImGuiKey.GamepadFaceRight, active && pad.Back);
        io.AddKeyEvent(ImGuiKey.GamepadFaceLeft, active && pad.Alternate);
        io.AddKeyEvent(ImGuiKey.GamepadFaceUp, active && pad.Extra);
        io.AddKeyEvent(ImGuiKey.GamepadL1, active && pad.LeftShoulder);
        io.AddKeyEvent(ImGuiKey.GamepadR1, active && pad.RightShoulder);
        Stick(io, ImGuiKey.GamepadLStickLeft, active && !rootNavigation165 ? -pad.LeftX : 0f);
        Stick(io, ImGuiKey.GamepadLStickRight, active && !rootNavigation165 ? pad.LeftX : 0f);
        Stick(io, ImGuiKey.GamepadLStickUp, active && !rootNavigation165 ? -pad.LeftY : 0f);
        Stick(io, ImGuiKey.GamepadLStickDown, active && !rootNavigation165 ? pad.LeftY : 0f);
    }

    private static void Stick(ImGuiIOPtr io, ImGuiKey key, float value)
    {
        var amount = value > 0.2f ? value : 0f;
        io.AddKeyAnalogEvent(key, amount > 0.5f, amount);
    }

    public override void Draw()
    {
        // Same aspect-fit and texture path as the original OutputPanel,
        // without a docking host, frame, title bar or menu bar.
        var viewport = ImGui.GetMainViewport();
        ImGui.SetNextWindowPos(viewport.Pos, ImGuiCond.Always);
        ImGui.SetNextWindowSize(viewport.Size, ImGuiCond.Always);
        ImGui.SetNextWindowViewport(viewport.ID);
        const ImGuiWindowFlags flags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoCollapse |
            ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoDocking |
            ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoInputs | ImGuiWindowFlags.NoScrollbar |
            ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.NoBringToFrontOnFocus;
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 0f);
        ImGui.PushStyleColor(ImGuiCol.WindowBg, new Vector4(0f, 0f, 0f, 1f));
        bool visible = ImGui.Begin("##DBZConsoleOutput157", flags);
        ImGui.PopStyleVar(3);
        if (visible)
        {
            if (HostWindow.Starting)
            {
                var dl = ImGui.GetWindowDrawList();
                var center = viewport.Pos + viewport.Size * 0.5f;
                float unit = ImGui.GetFontSize();
                var half = new Vector2(15f, 6f) * unit;
                dl.AddRectFilled(viewport.Pos, viewport.Pos + viewport.Size, 0xFF0D0703u);
                dl.AddRectFilled(center - half, center + half, 0xFF241710u);
                dl.AddRectFilled(center - half, center + new Vector2(half.X, -half.Y + 4f), 0xFF3498FFu);
                void Line(string text, float row, uint color)
                {
                    var pos = center + new Vector2(0, row * unit) - ImGui.CalcTextSize(text) * 0.5f;
                    dl.AddText(pos, color, text);
                }
                Line("DRAGON BALL Z LEGENDS", -4, 0xFF59ADFFu);
                Line(Credit, -2.3f, 0xFFF6E5DCu);
                Line(Localization.CurrentCode == "fr-FR" ? "Menu   /   SELECT + START ou Échap" : "Menu   /   SELECT + START or Esc", 0, 0xFF90EB6Fu);
                Line(Localization.T("dbz157.nav"), 2, 0xFFFCF6F2u);
                Line(Localization.CurrentCode == "fr-FR" ? "F11   /   Plein écran" : "F11   /   Fullscreen", 4, 0xFFF6E5DCu);
            }
            var output = HostOutput.Display;
            if (!HostWindow.Starting && output.IsValid && output.Aspect > 0f)
            {
                var avail = ImGui.GetContentRegionAvail();
                var aspect = new Vector2(output.Aspect, 1f);
                var fit = MathF.Min(avail.X / aspect.X, avail.Y / aspect.Y);
                if (fit > 0f)
                {
                    var size = aspect * fit;
                    var scale = ImGui.GetIO().DisplayFramebufferScale;
                    HostOutput.ViewWidth = (int)MathF.Round(size.X * scale.X);
                    HostOutput.ViewHeight = (int)MathF.Round(size.Y * scale.Y);
                    ImGui.SetCursorPos(ImGui.GetCursorPos() + (avail - size) * 0.5f);
                    var pos = ImGui.GetCursorScreenPos();
                    ImGui.Image(ImGuiUtils.Tex((nint)output.Id), size);
                    GameStatsOverlay.Draw(pos, size);

                }
            }
        }
        ImGui.End();
        ImGui.PopStyleColor();
        PopupManager.Draw();
        // Closing via an on-screen button releases input once the popup stack has drained.
        InputManager.ConsoleCapture157 = PopupManager.AnyOpen;
    }

    public override void Close()
    {
        InputManager.ConsoleCapture157 = false;
        base.Close();
    }
}

internal sealed class ConsoleOptions157 : Popup
{
    private static string T(string key) => Localization.T("dbz157." + key);
    protected override string TitleKey => "dbz157.options";
    protected override Vector2 Size => new(490f, 0f);
    private const int ItemCount165 = 11;
    private int _selected165, _focus165 = -1, _direction165;
    private double _repeat165;
    private bool _acceptWasDown168, _activate168;
    private bool _keyboardNav168;
    protected override void OnOpened()
    {
        _selected165 = _focus165 = 0;
        _acceptWasDown168 = InputManager.MenuPad.Accept;
        _activate168 = false;
        _direction165 = 0;
        _repeat165 = 0;
    }
    internal void Navigate165(in MenuPadState pad, bool active, double delta)
    {
        _activate168 = active && pad.Accept && !_acceptWasDown168;
        _acceptWasDown168 = pad.Accept;
        _keyboardNav168 = active && (InputManager.IsKeyDown(Silk.NET.Input.Key.Up) || InputManager.IsKeyDown(Silk.NET.Input.Key.Down) || InputManager.IsKeyDown(Silk.NET.Input.Key.Tab));
        if (!active) { _direction165 = 0; _repeat165 = 0; return; }
        bool up = pad.Up || pad.LeftY < -0.5f;
        bool down = pad.Down || pad.LeftY > 0.5f;
        int direction = up == down ? 0 : up ? -1 : 1;
        if (direction == 0) { _direction165 = 0; _repeat165 = 0; return; }
        bool move = direction != _direction165;
        if (move) _repeat165 = 0.35;
        else
        {
            _repeat165 -= Math.Clamp(delta, 0.0, 0.1);
            if (_repeat165 <= 0) { move = true; _repeat165 = 0.11; }
        }
        _direction165 = direction;
        if (move)
        {
            _selected165 = (_selected165 + direction + ItemCount165) % ItemCount165;
            _focus165 = _selected165;
        }
    }
    private bool MenuButton165(int index, string label, Vector2 size)
    {
        if (_focus165 == index) ImGui.SetKeyboardFocusHere();
        bool highlighted = _selected165 == index;
        if (highlighted)
            ImGui.PushStyleColor(ImGuiCol.Button, ImGui.GetStyle().Colors[(int)ImGuiCol.ButtonHovered]);
        bool clicked = ImGui.Button(label, size);
        if (highlighted) ImGui.PopStyleColor();
        if (_keyboardNav168 && ImGui.IsItemFocused()) _selected165 = index;
        if (clicked) _selected165 = index;
        if (_activate168 && highlighted)
        {
            _activate168 = false;
            return true;
        }
        return clicked;
    }


    protected override void DrawContent()
    {
        ImGui.TextUnformatted("DRAGON BALL Z LEGENDS");
        ImGui.TextUnformatted("Recomp by LoVeMaKeRz");
        ImGui.Separator();
        var width = ImGui.GetContentRegionAvail().X;
        var button = new Vector2(width, 32f * Theme.Scale);
        if (MenuButton165(0, T("resume") + "###dbz-resume", button)) Close();
        if (MenuButton165(1, T("settings") + "###dbz-settings", button)) PopupManager.Open<SettingsPopup>();
        var aspect = RecompOne.Runtime.Hle.GpuHle.DbzWideEnabled132 ? "16:9" : "4:3";
        string label = Localization.CurrentCode == "fr-FR" ? "Format des combats" : "Battle aspect ratio";
        if (MenuButton165(2, $"{label}   {aspect}###dbz-aspect", button))
            RecompOne.Runtime.Hle.GpuHle.ToggleCombatAspect();
        if (MenuButton165(3, T("shaders") + "###dbz-shaders", button)) PopupManager.Open<ShadersPopup>();
        if (MenuButton165(4, T("packs") + "###dbz-packs", button)) PopupManager.Open<AssetPacksPopup>();
        if (MenuButton165(5, T("mods") + "###dbz-mods", button)) PopupManager.Open<ModsPopup>();
        if (MenuButton165(6, DbzConsole157.LanguageLabel164 + "###dbz-language", button)) DbzConsole157.NextLanguage164();
        ImGui.Separator();
        ImGui.TextUnformatted(T("cheats"));
        if (MenuButton165(7, T(DbzOptions146.CharactersPending ? "characters_pending" : "characters") + "###dbz-characters", button))
            DbzOptions146.SetCharacters(true);
        if (MenuButton165(8, T(DbzOptions146.SpPending ? "sp_pending" : "sp") + "###dbz-sp", button))
            DbzOptions146.SetSp(true);
        ImGui.Separator();
        if (MenuButton165(9, T("restart") + "###dbz-restart", button))
        {
            Close();
            RecompOne.Runtime.Runtime.HardReset();
        }
        if (MenuButton165(10, T("quit") + "###dbz-quit", button)) QuitPrompt.Ask();
        ImGui.Spacing();
        ImGui.TextUnformatted(T("shortcut"));
        ImGui.TextUnformatted(T("nav"));
        ImGui.TextUnformatted(T("background"));
        _focus165 = -1;
        _activate168 = false;
    }
}
