using System.Text;
using AbcDumper.Proto;
using Ellen.Database;

namespace Ellen.Game;

public sealed class PlayerBasicLogic(Player player) : PlayerLogicBase(player)
{
    private PlayerBasicCompBin Data => Player.SaveData.BasicComp;

    public PlayerBasicInfo BuildInfo() => new()
    {
        Nickname = Data.Nickname,
        Level = 1,
        CreateTimestamp = Data.CreateTimestamp,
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
        if (nickname == Data.Nickname) return Retcode.RetSucc;
        Data.Nickname = nickname;
        MarkDirty();
        changed = true;
        return Retcode.RetSucc;
    }
}
