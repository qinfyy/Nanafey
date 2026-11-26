using System.Globalization;
using System.Text;
using Ellen.Game;
using Ellen.Gateway;

namespace Ellen.GameMaster;

public sealed class GameMasterCommandException(string message) : Exception(message);

public sealed class CommandContext
{
    public string Label { get; }
    public IReadOnlyList<string> Args { get; }
    public GatewaySession? Sender { get; }
    public uint? TargetUid { get; }
    public Player Target { get; internal set; } = null!;
    public uint? Amount { get; }
    public uint? Level { get; }
    public uint? Rank { get; }
    public uint? Promotion { get; }
    public uint? Stage { get; }
    public List<string> Messages { get; } = [];
    public CommandContext(string commandLine, GatewaySession? sender)
    {
        if (commandLine.Length > 4096) throw new GameMasterCommandException("命令过长。");
        Sender = sender;
        string line = commandLine.Trim(); if (HasPrefix(line)) line = line[1..];
        var tokens = Tokenize(line);
        Label = tokens.Count == 0 ? "help" : tokens[0];
        List<string> args = []; HashSet<string> seen = [];
        foreach (string token in tokens.Skip(1))
        {
            string lower = token.ToLowerInvariant();
            string? prefix = new[] { "@", "at", "lvl", "lv", "x", "r", "p", "s" }
                .FirstOrDefault(value => lower.StartsWith(value, StringComparison.Ordinal) && lower.Length > value.Length && char.IsAsciiDigit(lower[value.Length]));
            if (prefix is null) { args.Add(token); continue; }
            string key = prefix switch { "at" => "@", "lvl" => "lv", _ => prefix };
            if (!seen.Add(key)) throw new GameMasterCommandException($"重复参数：{prefix}。");
            uint number = Number(lower[prefix.Length..], key is "p" or "r");
            switch (key)
            {
                case "@": TargetUid = number; break;
                case "lv": Level = number; break;
                case "x": Amount = number; break;
                case "r": Rank = number; break;
                case "p": Promotion = number; break;
                case "s": Stage = number; break;
            }
        }
        Args = args;
    }
    public static bool HasPrefix(string value) => value.Length > 0 && value[0] is '!' or '/' or '\\';
    public static uint Number(string value, bool allowZero = false)
    {
        if (!uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out uint number) || !allowZero && number == 0)
            throw new GameMasterCommandException($"数值无效：{value}。");
        return number;
    }
    public void SendMessage(string message) => Messages.Add(message);
    private static List<string> Tokenize(string line)
    {
        List<string> tokens = [];
        for (int i = 0; i < line.Length;)
        {
            if (char.IsWhiteSpace(line[i])) { i++; continue; }
            StringBuilder value = new(); bool quoted = line[i] == '"', closed = !quoted;
            if (quoted) i++;
            while (i < line.Length)
            {
                char c = line[i++];
                if (quoted && c == '"') { closed = true; break; }
                if (!quoted && char.IsWhiteSpace(c)) break;
                if (quoted && c == '\\' && i < line.Length && line[i] is '"' or '\\') c = line[i++];
                value.Append(c);
            }
            if (!closed || quoted && i < line.Length && !char.IsWhiteSpace(line[i])) throw new GameMasterCommandException("引号参数格式错误。");
            tokens.Add(value.ToString());
        }
        return tokens;
    }
}
