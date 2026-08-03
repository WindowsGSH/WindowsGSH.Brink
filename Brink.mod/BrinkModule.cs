using System.Text;
using System.Text.RegularExpressions;
using WindowsGSH.Core.Modules;

namespace WindowsGSH.Modules.Brink;

public sealed class BrinkModule : ManifestBackedGameServerModule, IModuleExistingServerImportCapability
{
    private const string ConfigPath = @"base\windowsgsh.cfg";
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);
    private static readonly Regex Command = new(@"^(?<indent>\s*)(?<key>[A-Za-z_][A-Za-z0-9_]*)\s+(?<value>.*?)(?<tail>\s*(?://.*)?)$", RegexOptions.Compiled);

    public bool CanImport(string path) => ExistingInstallImport.CanImport(this, path);
    public Task<ModuleExistingServerImportProbe> PreviewImportAsync(string path, CancellationToken token) => ExistingInstallImport.PreviewAsync(this, path, token);

    public override Task<IReadOnlyDictionary<string, object?>> ReadConfigFileSettingsAsync(ServerInstance instance, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var path = Path.Combine(instance.InstallPath, ConfigPath);
        if (!File.Exists(path)) return Task.FromResult<IReadOnlyDictionary<string, object?>>(result);
        foreach (var line in File.ReadLines(path))
        {
            var match = Command.Match(line); if (!match.Success || line.TrimStart().StartsWith("//")) continue;
            var value = Unquote(match.Groups["value"].Value.Trim());
            switch (match.Groups["key"].Value.ToLowerInvariant())
            {
                case "si_name": result["server.name"] = value; break;
                case "si_maxplayers": result["server.maxPlayers"] = value; break;
                case "si_rules": result["server.rules"] = value; break;
                case "net_serverremoteconsolepassword": result["admin.remotePassword"] = value; break;
                case "spawnserver": result["server.map"] = value.EndsWith(".entities", StringComparison.OrdinalIgnoreCase) ? value[..^9] : value; break;
            }
        }
        return Task.FromResult<IReadOnlyDictionary<string, object?>>(result);
    }

    public override Task WriteConfigFileSettingsAsync(ServerInstance instance, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var path = Path.Combine(instance.InstallPath, ConfigPath);
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();
        Set(lines, "si_name", Quote(GetSetting(instance, "server.name", "BRINK Dedicated Server")));
        Set(lines, "si_maxPlayers", GetSetting(instance, "server.maxPlayers", "16"));
        Set(lines, "si_maxPlayersHuman", GetSetting(instance, "server.maxPlayers", "16"));
        Set(lines, "si_rules", GetSetting(instance, "server.rules", "sdGameRulesStopWatch"));
        Set(lines, "si_onlineMode", "3");
        Set(lines, "net_serverRemoteConsolePassword", Quote(GetSetting(instance, "admin.remotePassword", "")));
        Set(lines, "spawnServer", GetSetting(instance, "server.map", "mp/ccity") + ".entities");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + ".windowsgsh.tmp";
        try { File.WriteAllLines(temporary, lines, Utf8NoBom); File.Move(temporary, path, true); }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
        return Task.CompletedTask;
    }

    private static void Set(List<string> lines, string key, string value)
    {
        for (var i=0;i<lines.Count;i++) { var match=Command.Match(lines[i]); if(match.Success && match.Groups["key"].Value.Equals(key,StringComparison.OrdinalIgnoreCase)) { lines[i]=$"{match.Groups["indent"].Value}{key} {value}{match.Groups["tail"].Value}"; return; } }
        lines.Add($"{key} {value}");
    }
    private static string Quote(string value) => $"\"{value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\"";
    private static string Unquote(string value) => value.Length>=2 && value[0]=='"' && value[^1]=='"' ? value[1..^1].Replace("\\\"","\"",StringComparison.Ordinal).Replace("\\\\","\\",StringComparison.Ordinal) : value;
}
