// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class PropRow : ExcelRowBase
{
    [HsrField(Order = 7)] public int[] BoardShowList = [];
    [HsrField(Order = 14)] public string PerformanceType = "";
    [HsrField(Order = 9)] public AttackDamageType[] DamageTypeList = [];
    [HsrField(Order = 13)] public PropState[] PropStateList = [];
    [HsrField(Order = 12)] public string JsonPath = "";
    [HsrField(Order = 6)] public string PropIconPath = "";
    [HsrField(Order = 8)] public string ConfigEntityPath = "";
    [HsrField(Order = 11)] public PropStateIcon[] MiniMapStateIcons = [];
    [HsrField(Order = 5)] public HsrTextId PropTitle;
    [HsrField(Order = 3)] public uint PropParam;
    [HsrField(Order = 1)] public PropType PropType;
    [HsrField(Order = 10)] public uint MiniMapIconType;
    [HsrField(Order = 16)] public sbyte LodPriority;
    [HsrField(Order = 15)] public bool HasRendererComponent;
    [HsrField(Order = 2)] public bool IsMapContent;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 4)] public HsrTextId PropName;
    public override uint GetId() => unchecked((uint)(ID));
}
