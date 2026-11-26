// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class SO_MoveTo : SOTaskConfig
{
    [HsrField(Order = 1)] public SO_PositionType PositionType;
    [HsrField(Order = 2)] public CharacterMotionFlag MoveStance;
    [HsrField(Order = 3)] public bool SkipStartTurn;
    [HsrField(Order = 4)] public bool FinishAfterStop;
    [HsrField(Order = 5)] public bool AccurateStop;
    [HsrField(Order = 6)] public bool AlignRotation;
}
