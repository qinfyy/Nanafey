namespace Ellen.Game;

public abstract class PlayerLogicBase(Player player)
{
    protected Player Player { get; } = player;
    protected void MarkDirty() => Player.MarkDirty();
    protected internal virtual void OnCreate() { }
    protected internal virtual void OnLoad() { }
    protected internal virtual void OnLogin() { }
    protected internal virtual void BeforeSave() { }
    protected internal virtual void OnPlayerEvent(PlayerEventType type, int param1 = 0, int param2 = 0, int param3 = 0, object? state = null) { }
}

public sealed class PlayerActionException(int retcode, string message) : Exception(message)
{
    public int Retcode { get; } = retcode;
}
