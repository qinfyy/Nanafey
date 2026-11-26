using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Database;

public sealed class PlayerSaveData
{
    [HsrField(Order = 0)] public uint Version = 1;
    [HsrField(Order = 1)] public uint Uid;
    [HsrField(Order = 2)] public string AccountId = "";
    [HsrField(Order = 3)] public int ChannelId;
    [HsrField(Order = 4)] public PlayerProfileData Profile = new();
    [HsrField(Order = 5)] public InventoryData Inventory = new();
    [HsrField(Order = 6)] public Dictionary<uint, AvatarData> Avatars = [];
    [HsrField(Order = 7)] public Dictionary<uint, LineupData> Lineups = [];
    [HsrField(Order = 8)] public uint CurrentLineup;
    [HsrField(Order = 9)] public SceneData Scene = new();
    [HsrField(Order = 10)] public MissionData Missions = new();
    [HsrField(Order = 11)] public long CreatedAt;
    [HsrField(Order = 12)] public long UpdatedAt;
    [HsrField(Order = 13)] public FriendData Friends = new();
    [HsrField(Order = 14)] public Dictionary<uint, uint> CurrentAvatarPaths = [];
    [HsrField(Order = 15)] public Dictionary<uint, ChatMessageSaveData[]> ChatHistory = [];
}

public sealed class ChatMessageSaveData
{
    [HsrField(Order = 0)] public uint FromUid;
    [HsrField(Order = 1)] public uint ToUid;
    [HsrField(Order = 2)] public ulong SentTime;
    [HsrField(Order = 3)] public uint MessageType;
    [HsrField(Order = 4)] public string Text = "";
    [HsrField(Order = 5)] public uint Emote;
}

public sealed class FriendData
{
    [HsrField(Order = 0)] public uint[] FriendUids = [];
    [HsrField(Order = 1)] public uint[] IncomingUids = [];
    [HsrField(Order = 2)] public uint[] OutgoingUids = [];
}

public sealed class PlayerProfileData
{
    [HsrField(Order = 0)] public string Nickname = "Cyt";
    [HsrField(Order = 1)] public string Signature = "";
    [HsrField(Order = 2)] public uint Level = 1;
    [HsrField(Order = 3)] public uint Exp;
    [HsrField(Order = 4)] public uint WorldLevel;
    [HsrField(Order = 5)] public uint Stamina;
    [HsrField(Order = 6)] public long LastStaminaRecover;
    [HsrField(Order = 7)] public uint Gender;
    [HsrField(Order = 8)] public uint Language;
    [HsrField(Order = 9)] public uint HeadIcon = 202001;
    [HsrField(Order = 10)] public long LastLogin;
    [HsrField(Order = 11)] public long LastNicknameChange;
    [HsrField(Order = 12)] public uint Birthday;
    [HsrField(Order = 13)] public uint[] TakenLevelRewards = [];
    [HsrField(Order = 14)] public uint ChatBubble;
    [HsrField(Order = 15)] public uint PhoneTheme;
    [HsrField(Order = 16)] public uint PhoneCase;
    [HsrField(Order = 17)] public uint PersonalCard;
}

public sealed class InventoryData
{
    [HsrField(Order = 0)] public Dictionary<uint, uint> Items = [];
    [HsrField(Order = 1)] public Dictionary<uint, EquipmentData> Equipment = [];
    [HsrField(Order = 2)] public uint NextUniqueId = 1;
    [HsrField(Order = 3)] public Dictionary<uint, RelicData> Relics = [];
    [HsrField(Order = 4)] public uint[] Formulas = [];
    [HsrField(Order = 5)] public Dictionary<uint, uint> ComposeCounts = [];
    [HsrField(Order = 6)] public Dictionary<uint, uint> FoodBuffs = [];
    [HsrField(Order = 7)] public Dictionary<uint, int> ComposePeriods = [];
}
public sealed class RelicData
{
    [HsrField(Order = 0)] public uint UniqueId;
    [HsrField(Order = 1)] public uint ItemId;
    [HsrField(Order = 2)] public uint Level;
    [HsrField(Order = 3)] public uint MainAffixId;
    [HsrField(Order = 4)] public RelicAffixData[] SubAffixes = [];
    [HsrField(Order = 5)] public uint AvatarId;
    [HsrField(Order = 6)] public bool Protected;
    [HsrField(Order = 7)] public uint Exp;
    [HsrField(Order = 8)] public bool Discarded;
    [HsrField(Order = 9)] public RelicAffixData[] ReforgeAffixes = [];
    [HsrField(Order = 10)] public uint BlockedAffix;
}
public sealed class RelicAffixData
{
    [HsrField(Order = 0)] public uint Id;
    [HsrField(Order = 1)] public uint Count;
    [HsrField(Order = 2)] public uint Step;
}
public sealed class EquipmentData
{
    [HsrField(Order = 0)] public uint UniqueId;
    [HsrField(Order = 1)] public uint ItemId;
    [HsrField(Order = 2)] public uint Level = 1;
    [HsrField(Order = 3)] public uint Exp;
    [HsrField(Order = 4)] public uint Promotion;
    [HsrField(Order = 5)] public uint Rank = 1;
    [HsrField(Order = 6)] public uint AvatarId;
    [HsrField(Order = 7)] public bool Protected;
}
public sealed class AvatarData
{
    [HsrField(Order = 0)] public uint AvatarId;
    [HsrField(Order = 1)] public uint Level = 1;
    [HsrField(Order = 2)] public uint Exp;
    [HsrField(Order = 3)] public uint Promotion;
    [HsrField(Order = 4)] public uint Rank;
    [HsrField(Order = 5)] public uint EquipmentId;
    [HsrField(Order = 6)] public uint Hp = 10000;
    [HsrField(Order = 7)] public uint Sp;
    [HsrField(Order = 8)] public long FirstMet;
    [HsrField(Order = 9)] public Dictionary<uint, uint> Skills = [];
    [HsrField(Order = 10)] public uint[] TakenPromotionRewards = [];
    [HsrField(Order = 11)] public bool Marked;
    [HsrField(Order = 12)] public uint SkinId;
    [HsrField(Order = 13)] public uint EnhancedId;
}
public sealed class LineupData
{
    [HsrField(Order = 0)] public uint Index;
    [HsrField(Order = 1)] public string Name = "";
    [HsrField(Order = 2)] public Dictionary<uint, uint> Slots = [];
    [HsrField(Order = 3)] public uint LeaderSlot;
    [HsrField(Order = 4)] public uint Mp = 5;
}
public sealed class SceneData
{
    [HsrField(Order = 0)] public uint EntryId;
    [HsrField(Order = 1)] public uint DimensionId;
    [HsrField(Order = 2)] public int PosX;
    [HsrField(Order = 3)] public int PosY;
    [HsrField(Order = 4)] public int PosZ;
    [HsrField(Order = 5)] public int RotY;
    [HsrField(Order = 6)] public Dictionary<string, uint> PropStates = [];
    [HsrField(Order = 7)] public uint[] VisitedEntries = [];
    [HsrField(Order = 8)] public Dictionary<string, uint[]> UnlockedTeleports = [];
    [HsrField(Order = 9)] public Dictionary<string, int> FloorValues = [];
    [HsrField(Order = 10)] public uint[] OpenedChests = [];
    [HsrField(Order = 11)] public uint RuntimeSequence;
    [HsrField(Order = 12)] public Dictionary<string, int> GroupProperties = [];
}
public sealed class MissionData
{
    [HsrField(Order = 0)] public Dictionary<uint, uint> MainMissions = [];
    [HsrField(Order = 1)] public Dictionary<uint, uint> SubMissions = [];
    [HsrField(Order = 2)] public uint[] ClaimedMainRewards = [];
    [HsrField(Order = 3)] public uint[] FinishedTutorials = [];
    [HsrField(Order = 4)] public uint[] FinishedTutorialGuides = [];
    [HsrField(Order = 5)] public uint[] UnlockedTutorials = [];
}
