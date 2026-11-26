// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelGroupAtmosphereSavedValueCondition : LevelGroupAtmosphereLoadCondition
{
    [HsrField(Order = 0)] public string SavedValueName = "";
    [HsrField(Order = 1)] public CompareType Operation = (CompareType)4;
    [HsrField(Order = 2)] public short Value;
}
