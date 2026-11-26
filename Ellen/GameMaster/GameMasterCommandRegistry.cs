using System.Collections.Frozen;
using Ellen.GameMaster.Commands;

namespace Ellen.GameMaster;

public sealed record GameMasterCommand(string Label, string[] Aliases, string Usage, string Description, bool RequireTarget, Action<CommandContext> Execute);

public static class GameMasterCommandRegistry
{
    public static IReadOnlyList<GameMasterCommand> Commands { get; } = Array.AsReadOnly<GameMasterCommand>([
        new("help", ["h", "?"], "help [命令]", "查看命令帮助", false, BasicCommands.Help),
        new("give", ["g", "item"], "give [@UID] 物品ID... [x数量 lv等级 r星魂或叠影 p突破 s行迹]", "给予物品或角色", true, GiveCommand.Execute),
        new("giveall", ["ga"], "giveall [@UID] materials|avatars|lightcones|relics|usables|food|skin [x数量 lv等级 r星魂或叠影 p突破 s行迹]",
            "批量给予物品或角色", true, GiveAllCommand.Execute),
        new("scene", ["sc"], "scene [@UID] 平面ID [楼层ID] | entry 入口ID | get | groups | state | refresh | fsv 名称 值 | reset | gp 组ID 属性 值",
            "场景传送与场景状态管理", true, SceneCommand.Execute),
        new("refill", ["rf", "mp", "refillmp"], "refill [@UID]", "补满秘技点", true, BasicCommands.RefillMP),
        new("energy", ["sp", "refillsp"], "energy [@UID]", "补满当前队伍角色能量", true, BasicCommands.RefillSP),
        new("worldlevel", ["wl"], "worldlevel [@UID] 0至6", "设置均衡等级", true, BasicCommands.WorldLevel),
        new("level", ["setlevel", "l"], "level [@UID] 等级", "设置开拓等级", true, BasicCommands.Level),
    ]);
    private static readonly FrozenDictionary<string, GameMasterCommand> ByLabel = Commands
        .SelectMany(command => command.Aliases.Prepend(command.Label).Select(label => (label, command)))
        .ToFrozenDictionary(item => item.label, item => item.command, StringComparer.OrdinalIgnoreCase);
    public static GameMasterCommand? Find(string label) => ByLabel.GetValueOrDefault(label);
}
