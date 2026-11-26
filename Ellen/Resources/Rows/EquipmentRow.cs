// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class EquipmentRow : ExcelRowBase
{
    [HsrField(Order = 12)] public uint[] RankUpCostList = [];
    [HsrField(Order = 13)] public string ThumbnailPath = "";
    [HsrField(Order = 18)] public float[] GachaResultOffset = [];
    [HsrField(Order = 15)] public float[] ItemRightPanelOffset = [];
    [HsrField(Order = 17)] public float[] BattleDialogOffset = [];
    [HsrField(Order = 16)] public float[] AvatarDetailOffset = [];
    [HsrField(Order = 14)] public string ImagePath = "";
    [HsrField(Order = 3)] public HsrTextId EquipmentDesc;
    [HsrField(Order = 8)] public uint ExpType;
    [HsrField(Order = 4)] public CombatPowerLightconeRarityType Rarity;
    [HsrField(Order = 1)] public bool Release;
    [HsrField(Order = 11)] public uint CoinCost;
    [HsrField(Order = 0)] public uint EquipmentID;
    [HsrField(Order = 7)] public uint MaxRank;
    [HsrField(Order = 2)] public HsrTextId EquipmentName;
    [HsrField(Order = 9)] public uint SkillID;
    [HsrField(Order = 5)] public AvatarBaseType AvatarBaseType;
    [HsrField(Order = 6)] public uint MaxPromotion;
    [HsrField(Order = 10)] public uint ExpProvide;
    public override uint GetId() => unchecked((uint)(EquipmentID));
}
