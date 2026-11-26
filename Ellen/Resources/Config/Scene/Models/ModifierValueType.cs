// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum ModifierValueType : int
 {
    Count = 0,
    Layer = 1,
    LifeTime = 2,
    Amount = 3,
    CurrentShield = 4,
    MaxLayer = 5,
    RawDeltaStackingLayer = 6,
    DeltaStackingLayer = 7,
}
