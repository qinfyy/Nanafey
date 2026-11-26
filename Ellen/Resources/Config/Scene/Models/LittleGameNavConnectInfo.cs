// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LittleGameNavConnectInfo
{
    [HsrField(Order = 0)] public LittleGameNavConnectType ConnectionType;
    [HsrField(Order = 1)] public uint LevelGroupID;
    [HsrField(Order = 2)] public uint LevelInstanceID;
    [HsrField(Order = 3)] public uint LittleGameEntityID;
    [HsrField(Order = 4)] public LevelNavNodeConditionInfos[] ConditionInfos = [];
}
