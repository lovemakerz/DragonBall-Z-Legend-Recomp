using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using RecompOne.Runtime.Config;
using RecompOne.Runtime.Memory;
using RecompOne.UI;
using Runtime = RecompOne.Runtime.Runtime;

internal static class Program
{
    [DllImport("user32.dll", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int MessageBoxW(IntPtr owner, string text, string caption, uint type);

    private static void ValidateDiscFiles(string disc)
    {
        if (!File.Exists(disc)) throw new FileNotFoundException("Disque CUE introuvable. Copiez tout le dossier Jeu, y compris game.", disc);
        var directory = Path.GetDirectoryName(disc)!;
        int count = 0;
        foreach (string line in File.ReadLines(disc))
        {
            if (!Regex.IsMatch(line, @"^\s*FILE(?:\s|$)", RegexOptions.IgnoreCase)) continue;
            var match = Regex.Match(line, "^\\s*FILE\\s+\"([^\"]+)\"\\s+BINARY\\s*$", RegexOptions.IgnoreCase);
            if (!match.Success) throw new InvalidDataException("Ligne FILE invalide dans le CUE : " + line);
            string bin = Path.GetFullPath(match.Groups[1].Value, directory);
            if (!File.Exists(bin) || new FileInfo(bin).Length == 0)
                throw new FileNotFoundException("Piste BIN absente ou vide. Recopiez le dossier game complet.", bin);
            count++;
        }
        if (count == 0) throw new InvalidDataException("Aucune piste BIN dans le fichier CUE.");
        Console.WriteLine($"[PORTABLE158] {count} references BIN validees : {disc}");
    }

    private static string FindDisc()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "game");
        Directory.CreateDirectory(folder);
        var cues = Directory.EnumerateFiles(folder)
            .Where(f => string.Equals(Path.GetExtension(f), ".cue", StringComparison.OrdinalIgnoreCase))
            .Take(2).ToArray();
        return cues.Length switch
        {
            1 => cues[0],
            0 => throw new FileNotFoundException("Placez le CUE et ses BIN dans game/ (SLPS-00355). Place your CUE and BIN files in game/."),
            _ => throw new InvalidDataException("Plusieurs CUE dans game/. Specify one CUE on the command line.")
        };
    }

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            var input = args.Length > 0 ? args[0] : Environment.GetEnvironmentVariable("DBZ_CUE");
            string disc = string.IsNullOrWhiteSpace(input) ? FindDisc() : Path.GetFullPath(input);
            Directory.SetCurrentDirectory(AppContext.BaseDirectory);
            ValidateDiscFiles(disc);
            string title = File.ReadAllText("titre.txt").Trim();
            // Preserve the selected intro behavior even when launching the EXE directly.
            string introFile = Path.Combine(AppContext.BaseDirectory, "intro.txt");
            string intro = File.Exists(introFile) && File.ReadAllText(introFile).Trim() == "0" ? "0" : "1";
            Environment.SetEnvironmentVariable("RECOMPONE_INTRO", intro);
            Settings.EnsureLoaded();
            Settings.System.DiscPath = disc;
            DisplayOptions.Fullscreen.Value = Environment.GetEnvironmentVariable("DBZ_WINDOWED") != "1";
            InterfaceOptions.HideMenuBar.Value = true;
            InterfaceOptions.AutoHideMenuBar.Value = false;
            InterfaceOptions.ShowFps.Value = false;
            Settings.MarkDirty();
            Settings.SaveIfDirty();
            RecompOne.Runtime.Log.CdOn = Environment.GetEnvironmentVariable("DBZ_DIAG") == "1";
            RecompOne.Runtime.Log.IrqOn = Environment.GetEnvironmentVariable("DBZ_DIAG") == "1";
            RecompOne.Runtime.Log.SdkOn = Environment.GetEnvironmentVariable("DBZ_DIAG") == "1";
            RecompOne.Runtime.Log.BiosOn = Environment.GetEnvironmentVariable("DBZ_DIAG") == "1";
            Runtime.UserInterface = new DbzConsole157();
            Console.WriteLine($"[PortPC v1.1.72] Boot {title} : {disc}");
            if (Environment.GetEnvironmentVariable("DBZ_DIAG") != "1")
                Console.SetOut(TextWriter.Null);
            Runtime.Run(() => Recompiled.Entry.Run(new PSMemory(), disc, title));
            RecompOne.Runtime.Host.Audio.ReportDiagnostics126(true);
            Console.WriteLine("[PortPC] Fin du runtime.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            try { File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "ERREUR_DEMARRAGE.log"), ex.ToString()); } catch { }
            if (OperatingSystem.IsWindows()) try { MessageBoxW(IntPtr.Zero, "Impossible de lancer Dragon Ball Z Legends.\n\n" + ex.Message + "\n\nDetails : ERREUR_DEMARRAGE.log", "DBZ Legends - Recomp by LoVeMaKeRz", 0x10u); } catch { }
            return 1;
        }
    }
}