using System.Text;
using AbcDumper.Proto;

namespace Ellen.Game;

public sealed class PlayerBasicLogic(Player player) : PlayerLogicBase(player)
{
    public const uint StarterActorId = 1000; // Nanafey
    private const string DefaultNickname = "Cyt";

    public override void OnCreate() => Player.SaveData.Nickname = DefaultNickname;

    public override void OnLoad()
    {
        if (!string.IsNullOrWhiteSpace(Player.SaveData.Nickname)) return;
        Player.SaveData.Nickname = DefaultNickname;
        Player.MarkDirty();
    }

    public PlayerBasicInfo BuildInfo() => new()
    {
        Nickname = Player.SaveData.Nickname,
        Level = 1,
        CreateTimestamp = checked((uint)(Player.SaveData.CreatedAt / 1000)),
        // Tag 1048 must be present even when the player has no records in it.
        B38EBBBE37EA7BCA = new()
    };

    public Retcode SetNickname(string nickname, out bool changed)
    {
        Player.RequireLock();
        changed = false;
        nickname = nickname.Trim();
        if (nickname.Length == 0 || nickname.Length > 64 || Encoding.UTF8.GetByteCount(nickname) > 64 || nickname.Any(char.IsControl))
            return Retcode.RetReqParaInvalid;
        if (nickname == Player.SaveData.Nickname) return Retcode.RetSucc;
        Player.SaveData.Nickname = nickname;
        Player.MarkDirty();
        changed = true;
        return Retcode.RetSucc;
    }
}
