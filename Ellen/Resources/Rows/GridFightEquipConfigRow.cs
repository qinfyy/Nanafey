// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightEquipConfigRow : ExcelRowBase
{
    [HsrField(Order = 10)] public AvatarPropertyValue[] GeneralPropertyList = [];
    [HsrField(Order = 9)] public HsrFixPoint[] ParamList = [];
    [HsrField(Order = 14)] public string JsonPath = "";
    [HsrField(Order = 3)] public uint[] DressRuleParamList = [];
    [HsrField(Order = 15)] public HsrFixPoint[] EffectParamList = [];
    [HsrField(Order = 8)] public string AbilityName = "";
    [HsrField(Order = 11)] public uint[] EquipmentTagList = [];
    [HsrField(Order = 7)] public uint[] EquipFuncParamList = [];
    [HsrField(Order = 4)] public HsrTextId EquipDesc;
    [HsrField(Order = 1)] public GridFightEquipType EquipType;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 6)] public GridFightEquipFuncType EquipFunc;
    [HsrField(Order = 5)] public GridFightEquipCategory EquipCategory;
    [HsrField(Order = 12)] public bool IsDisplaySpecialParam;
    [HsrField(Order = 2)] public GridFightEquipDressType DressRule;
    [HsrField(Order = 13)] public GridFightEquipDisplaySpecialParamType DisplaySpecialParam;
    public override uint GetId() => unchecked((uint)((int)ID));
}
