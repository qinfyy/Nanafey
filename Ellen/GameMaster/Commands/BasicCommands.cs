namespace Ellen.GameMaster.Commands;

public static class BasicCommands
{
    public static void Help(CommandContext context)
    {
        if (context.Args.Count > 1) throw new GameMasterCommandException("用法：help [命令]。");
        if (context.Args.Count == 1)
        {
            var command = GameMasterCommandRegistry.Find(context.Args[0]) ?? throw new GameMasterCommandException("未知命令。");
            context.SendMessage($"{command.Usage}\n{command.Description}"); return;
        }
        foreach (var command in GameMasterCommandRegistry.Commands) context.SendMessage($"{command.Usage}：{command.Description}");
    }
    public static void RefillMP(CommandContext context)
    {
        NoArguments(context); var player = context.Target;
        player.Lineups.RefillTechniquePoints(); player.Save(); player.Lineups.SendCurrent();
        context.SendMessage("秘技点已补满。");
    }
    public static void RefillSP(CommandContext context)
    {
        NoArguments(context); var player = context.Target;
        player.Lineups.RefillEnergy(); player.Save(); player.Lineups.SendCurrent();
        context.SendMessage("当前队伍能量已补满。");
    }
    public static void WorldLevel(CommandContext context)
    {
        if (context.Args.Count != 1) throw new GameMasterCommandException("用法：worldlevel [@UID] 0至6。");
        context.Target.Profile.SetWorldLevel(CommandContext.Number(context.Args[0], true));
        context.Target.Save(); context.Target.Sync();
        context.SendMessage($"均衡等级已设置为 {context.Target.SaveData.Profile.WorldLevel}。");
    }
    public static void Level(CommandContext context)
    {
        uint level = context.Level ?? (context.Args.Count == 1 ? CommandContext.Number(context.Args[0]) : throw new GameMasterCommandException("用法：level [@UID] 等级。"));
        if (context.Args.Count > (context.Level.HasValue ? 0 : 1)) throw new GameMasterCommandException("等级参数过多。");
        context.Target.Profile.SetLevel(level); context.SendMessage($"开拓等级已设置为 {level}。");
    }
    private static void NoArguments(CommandContext context)
    {
        if (context.Args.Count != 0 || context.Amount.HasValue || context.Level.HasValue || context.Rank.HasValue || context.Promotion.HasValue || context.Stage.HasValue)
            throw new GameMasterCommandException("此命令不接受额外参数。");
    }
}
