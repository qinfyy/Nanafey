// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianV2IntersectionMechaWarehouseInfo : LevelPedestrianV2IntersectionInfo
{
    [HsrField(Order = 7)] public string BindFloorSignName = "";
    [HsrField(Order = 8)] public string BindFenceSignName = "";
    [HsrField(Order = 9)] public string MechaWarehouseBlockAlias = "";
    [HsrField(Order = 10)] public string MechaWarehousePrefabAlias = "";
    [HsrField(Order = 11)] public string FollowAttachPointName = "";
    [HsrField(Order = 12)] public bool IsInbound;
    [HsrField(Order = 13)] public int MechaWarehouseRoadIndex;
    [HsrField(Order = 14)] public int EmitSpeed;
    [HsrField(Order = 15)] public string DynamicEmitSpeedBindFSVName = "";
}
