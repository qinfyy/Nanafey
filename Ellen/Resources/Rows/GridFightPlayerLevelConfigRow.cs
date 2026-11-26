// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightPlayerLevelConfigRow : ExcelRowBase
{
    [HsrField(Order = 8)] public AvatarPropertyValue[] GeneralPropertyList = [];
    [HsrField(Order = 3)] public uint Rarity1Weight;
    [HsrField(Order = 0)] public uint PlayerLevel;
    [HsrField(Order = 6)] public uint Rarity4Weight;
    [HsrField(Order = 7)] public uint Rarity5Weight;
    [HsrField(Order = 2)] public uint AvatarMaxNumber;
    [HsrField(Order = 4)] public uint Rarity2Weight;
    [HsrField(Order = 5)] public uint Rarity3Weight;
    [HsrField(Order = 1)] public uint LevelUpExp;
    public override uint GetId() => unchecked((uint)((int)PlayerLevel));
}
