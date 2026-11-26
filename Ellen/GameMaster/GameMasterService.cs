using Ellen.Database;
using Ellen.Game;
using Ellen.Gateway;
using Serilog;

namespace Ellen.GameMaster;

public sealed record GmCommandResult(int Retcode, IReadOnlyList<string> Messages)
{
    public static GmCommandResult Failure(string message) => new(1, [message]);
}

public static class GameMasterService
{
    public static GmCommandResult Execute(string content, GatewaySession? sender = null)
    {
        try
        {
            CommandContext context = new(content, sender);
            var command = GameMasterCommandRegistry.Find(context.Label) ?? throw new GameMasterCommandException("未知命令，使用 help 查看帮助。");
            if (sender is not null && (sender.IsClosed || !sender.IsLoggedIn || sender.Player is null)) return GmCommandResult.Failure("会话未登录。");
            if (!command.RequireTarget)
            {
                command.Execute(context);
                return new(0, context.Messages);
            }
            uint uid = context.TargetUid ?? sender?.Player?.Uid ?? throw new GameMasterCommandException("请使用 @UID 指定在线玩家。");
            var target = GameDatabase.Instance.GetLoadedPlayers().FirstOrDefault(player => player.Uid == uid)
                ?? throw new GameMasterCommandException("玩家尚未登录，请先进入游戏。");
            lock (target.SyncRoot)
            {
                if (target.Session is not { IsClosed: false, IsLoggedIn: true }) return GmCommandResult.Failure("目标玩家不在线。");
                if (ReferenceEquals(target, sender?.Player) && !ReferenceEquals(target.Session, sender)) return GmCommandResult.Failure("会话已被替换。");
                context.Target = target;
                command.Execute(context);
                target.Save(); target.Sync();
            }
            return new(0, context.Messages.Count == 0 ? ["执行成功。"] : context.Messages);
        }
        catch (Exception exception) when (exception is GameMasterCommandException or PlayerActionException or KeyNotFoundException or OverflowException)
        {
            return GmCommandResult.Failure(exception is OverflowException ? "数量超出上限。" : exception.Message);
        }
        catch (Exception exception)
        {
            Log.Error(exception, "GM 命令执行或保存失败");
            return GmCommandResult.Failure("执行或保存失败，请查看服务器日志。");
        }
    }
}
