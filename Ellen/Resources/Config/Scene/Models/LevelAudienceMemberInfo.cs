// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelAudienceMemberInfo
{
    [HsrField(Order = 0)] public string Identity = "";
    [HsrField(Order = 1)] public string ClipGroupName = "";
    [HsrField(Order = 2)] public string AudienceLayoutConfig = "";
    [HsrField(Order = 3)] public string AudienceStanceConfig = "";
    [HsrField(Order = 4)] public System.Numerics.Vector2[] ExcludeAreaRange = [];
    [HsrField(Order = 5)] public bool UseCollider;
    [HsrField(Order = 6)] public uint LayoutCurveRef;
    [HsrField(Order = 7)] public LevelAudienceMemberCurveInfo[] LayoutCurveInfo = [];
    [HsrField(Order = 8)] public LevelAudienceMemberRendererInfo[] MemberRendererInfo = [];
}
