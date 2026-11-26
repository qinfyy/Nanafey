// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class AIAvatarBaseTypeSelector : AISelector
{
    [HsrField(Order = 0)] public AvatarBaseType[] BaseTypeList = [];
    [HsrField(Order = 1)] public AvatarBaseTypeKind BaseTypeKind = (AvatarBaseTypeKind)7U;
    [HsrField(Order = 2)] public bool InverseResultFlag;
}
