using System.Collections.Frozen;

namespace Ellen.GameMaster;

public sealed record GameMasterCommand(string Label, string[] Aliases, string Usage, string Description, bool RequireTarget, Action<CommandContext> Execute);

public static class GameMasterCommandRegistry
{
    public static IReadOnlyList<GameMasterCommand> Commands { get; } = Array.AsReadOnly<GameMasterCommand>([
        new("help", ["h", "?"], "help [命令]", "查看命令帮助", false, Help),
    ]);
    private static readonly FrozenDictionary<string, GameMasterCommand> ByLabel = Commands
        .SelectMany(command => command.Aliases.Prepend(command.Label).Select(label => (label, command)))
        .ToFrozenDictionary(item => item.label, item => item.command, StringComparer.OrdinalIgnoreCase);
    public static GameMasterCommand? Find(string label) => ByLabel.GetValueOrDefault(label);

    private static void Help(CommandContext context)
    {
        if (context.Args.Count > 1) throw new GameMasterCommandException("用法：help [命令]。");
        if (context.Args.Count == 1)
        {
            var command = Find(context.Args[0]) ?? throw new GameMasterCommandException("未知命令。");
            context.SendMessage($"{command.Usage}：{command.Description}");
            return;
        }
        foreach (var command in Commands) context.SendMessage($"{command.Usage}：{command.Description}");
    }
}
