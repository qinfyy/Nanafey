// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum SkillTreeTemplateType : int
{
    TYPE_NONE = 0,
    TYPE_INIT = 1,
    TYPE_MAX = 2,
    TYPE_CUSTOM = 3,
}
