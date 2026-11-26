using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[] { "BakedConfig/ExcelOutput/TutorialGuideGroup.bytes", "BakedConfig/ExcelOutput/TutorialGuideGroupLD.bytes" }, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.TutorialGuideGroupExcelTable", Verified = true, UnavailableReason = "")]
public sealed class TutorialGuideGroupExcel : ExcelTableBase<TutorialGuideGroupRow>;
