using System.Globalization;

namespace Ellen.GameMaster.Commands;

public static class SceneCommand
{
    public static void Execute(CommandContext context)
    {
        var args = context.Args; var scene = context.Target.Scene; var admin = scene.Administration;
        if (args.Count == 0) throw new GameMasterCommandException(GameMasterCommandRegistry.Find("scene")!.Usage);
        switch (args[0].ToLowerInvariant())
        {
            case "get" when args.Count == 1: context.SendMessage(admin.Describe()); return;
            case "groups" when args.Count == 1:
                foreach (string group in admin.DescribeGroups()) context.SendMessage(group);
                return;
            case "state" when args.Count == 1: context.SendMessage(admin.DescribeState()); return;
            case "refresh" when args.Count == 1: admin.Refresh(); break;
            case "entry" when args.Count == 2: scene.Enter(CommandContext.Number(args[1]), 0); break;
            case "fsv" when args.Count == 2 && args[1].Equals("all", StringComparison.OrdinalIgnoreCase): admin.UnlockFloorValues(); break;
            case "fsv" when args.Count == 3: admin.SetFloorValue(args[1], Signed(args[2])); break;
            case "reset" when args.Count is 1 or 2: admin.ResetFloorValues(args.Count == 2 ? CommandContext.Number(args[1]) : null); break;
            case "gp" when args.Count == 4: admin.SetGroupProperty(CommandContext.Number(args[1]), args[2], Signed(args[3])); break;
            default:
                if (args.Count is < 1 or > 2 || !uint.TryParse(args[0], out uint planeId)) throw new GameMasterCommandException(GameMasterCommandRegistry.Find("scene")!.Usage);
                admin.EnterPlane(planeId, args.Count == 2 ? CommandContext.Number(args[1]) : null); break;
        }
        context.SendMessage(admin.Describe());
    }
    private static int Signed(string value) => int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int result)
        ? result : throw new GameMasterCommandException("场景状态值无效。");
}
