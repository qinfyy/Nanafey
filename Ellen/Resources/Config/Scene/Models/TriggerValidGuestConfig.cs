// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class TriggerValidGuestConfig
{
    [HsrField(Order = 0)] public TriggerValidGuestConfigType ConfigType;
    [HsrField(Order = 1)] public bool Npc;
    [HsrField(Order = 2)] public bool NpcMonster;
    [HsrField(Order = 3)] public bool LocalPlayer = true;
    [HsrField(Order = 4)] public bool Teammember = true;
    [HsrField(Order = 5)] public bool FakePlayer;
    [HsrField(Order = 6)] public TriggerValidGuestSingleTargetConfig[] TargetList = [];
}
