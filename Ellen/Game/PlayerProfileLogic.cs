using Ellen.Database;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Tables;

namespace Ellen.Game;

public sealed class PlayerProfileLogic(Player player) : PlayerLogicBase(player)
{
    private PlayerProfileData Data => Player.SaveData.Profile;
    public override void OnCreate()
    {
        SetMaximumLevel();
        Data.Stamina = StaminaLimit; Data.LastStaminaRecover = DateTimeOffset.UtcNow.ToUnixTimeSeconds(); Player.MarkDirty(false);
    }
    public override void OnLoad() { }
    private void SetMaximumLevel()
    {
        // 与 LC 的开拓等级上限和均衡等级上限一致，同时兼容已创建的玩家。
        uint maximum = GameTableCatalog.Instance.GetTable<PlayerLevelConfigExcel>().Rows.Max(row => row.Level);
        if (Data.Level == maximum && Data.WorldLevel == 6) return;
        Data.Level = maximum; Data.Exp = 0; Data.WorldLevel = 6; Player.MarkDirty(false);
    }
    public void SetLevel(uint level)
    {
        Player.RequireLock();
        if (GameTableCatalog.Instance.GetTable<PlayerLevelConfigExcel>().GetRowById(level) is null) throw new PlayerActionException(1, "开拓等级不存在。");
        Data.Level = level; Data.Exp = 0; Player.MarkDirty();
    }
    public void SetWorldLevel(uint level)
    {
        Player.RequireLock();
        if (level > 6) throw new PlayerActionException(1, "均衡等级必须为 0 至 6。");
        Data.WorldLevel = level; Player.MarkDirty();
    }
    public uint StaminaLimit => GameTableCatalog.Instance.GetTable<PlayerLevelConfigExcel>().GetRowById(Data.Level)?.StaminaLimit ?? throw new InvalidDataException("玩家等级资源缺失。");
    public override void OnLogin() { RecoverStamina(); Data.LastLogin = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); Player.MarkDirty(false); }
    public void RecoverStamina()
    {
        Player.RequireLock(); long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (Data.Stamina >= StaminaLimit) { if (Data.LastStaminaRecover != now) { Data.LastStaminaRecover = now; Player.MarkDirty(false); } return; }
        long recovered = Math.Max(0, now - Data.LastStaminaRecover) / 360;
        if (recovered == 0) return;
        Data.Stamina = (uint)Math.Min(StaminaLimit, Data.Stamina + recovered); Data.LastStaminaRecover += recovered * 360; Player.MarkDirty();
    }
    public void SetNickname(string nickname)
    {
        Player.RequireLock(); nickname = nickname.Trim();
        if (nickname.Length is < 1 or > 20 || nickname.Any(char.IsControl)) throw new PlayerActionException(1, "昵称无效。");
        Data.Nickname = nickname; Data.LastNicknameChange = DateTimeOffset.UtcNow.ToUnixTimeSeconds(); Player.MarkDirty();
    }
    public void SetSignature(string signature)
    {
        if (signature.Length > 80 || signature.Any(char.IsControl)) throw new PlayerActionException(1, "签名无效。");
        Data.Signature = signature; Player.MarkDirty();
    }
    public void SetGender(uint gender)
    {
        if (gender is not (1 or 2) || Data.Gender != 0 && Data.Gender != gender) throw new PlayerActionException(1, "性别不可更改。");
        Player.Characters.SetTrailblazerGender(gender);
        Data.Gender = gender; Player.MarkDirty();
    }
    public void SetLanguage(uint language)
    {
        Player.RequireLock(); if (language > 20) throw new PlayerActionException(1, "语言编号无效。");
        if (Data.Language != language) { Data.Language = language; Player.MarkDirty(false); }
    }
    public void AddExperience(uint count)
    {
        ulong exp = (ulong)Data.Exp + count;
        while (true)
        {
            var level = GameTableCatalog.Instance.GetTable<PlayerLevelConfigExcel>().GetRowById(Data.Level) ?? throw new InvalidDataException("等级表缺失。");
            if (level.PlayerExp == 0 || exp < level.PlayerExp || GameTableCatalog.Instance.GetTable<PlayerLevelConfigExcel>().GetRowById(Data.Level + 1) is null) break;
            exp -= level.PlayerExp; Data.Level++; Data.Stamina = checked(Data.Stamina + level.RewardStamina);
        }
        Data.Exp = checked((uint)exp); Player.MarkDirty();
    }
    public void ConsumeStamina(uint count)
    {
        Player.RequireLock(); if (Data.Stamina < count) throw new PlayerActionException(1, "开拓力不足。");
        if (Data.Stamina >= StaminaLimit) Data.LastStaminaRecover = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        Data.Stamina -= count; Player.MarkDirty();
    }
    public void AddStamina(uint count) { Player.RequireLock(); RecoverStamina(); Data.Stamina = checked(Data.Stamina + count); Player.MarkDirty(); }
    public ItemList TakeLevelReward(uint level)
    {
        if (level == 0 || level > Data.Level || Data.TakenLevelRewards.Contains(level)) throw new PlayerActionException(1, "等级奖励不可领取。");
        var row = GameTableCatalog.Instance.GetTable<PlayerLevelConfigExcel>().GetData(level);
        if (row.LevelRewardID == 0) throw new PlayerActionException(1, "该等级没有可领取奖励。");
        var reward = Player.Inventory.GrantReward(row.LevelRewardID); Data.TakenLevelRewards = [.. Data.TakenLevelRewards, level]; Player.MarkDirty(); return reward;
    }
    public PlayerBasicInfo ToProto() => new()
    {
        Nickname = Data.Nickname, Level = Data.Level, Exp = Data.Exp, WorldLevel = Data.WorldLevel, Stamina = Data.Stamina,
        Hcoin = Player.Inventory.Count(1), Scoin = Player.Inventory.Count(2), Mcoin = Player.Inventory.Count(3)
    };
}
