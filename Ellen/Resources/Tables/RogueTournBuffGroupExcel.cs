// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Resources.Custom;
// using Ellen.Util;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournBuffGroup.json")]
// public partial class RogueTournBuffGroupExcel : BaseRogueBuffGroupExcel
// {
//     public int RogueBuffGroupID { get; set; }
//     public List<int> RogueBuffDrop { get; set; } = [];
//
//     public override void Loaded()
//     {
//         GroupId = RogueBuffGroupID;
//         GameData.RogueBuffGroupData.Add(GetId(), this);
//         LoadBuff();
//     }
//
//     public override void AfterAllDone()
//     {
//         LoadBuff();
//     }
//
//     public void LoadBuff()
//     {
//         if (IsLoaded) return;
//         var count = 0;
//         foreach (var buffId in RogueBuffDrop)
//         {
//             List<RogueTournBuffExcel> buffs =
//             [
//                 .. GameData.RogueBuffData.Where(x => x.Value is RogueTournBuffExcel).Select(x =>
//                     (x.Value as RogueTournBuffExcel)!).ToList()
//             ];
//             if (buffs.FirstOrDefault(x => x.RogueBuffTag == buffId) is { } buff)
//             {
//                 BuffList.SafeAdd(buff);
//                 count++;
//             }
//             else
//             {
//                 // might is group id
//                 if (!GameData.RogueBuffGroupData.TryGetValue(buffId, out var group)) continue;
//                 if (group is not RogueTournBuffGroupExcel e) continue;
//                 e.LoadBuff();
//                 BuffList.SafeAddRange(e.BuffList);
//                 count++;
//             }
//         }
//
//         if (count == RogueBuffDrop.Count) IsLoaded = true;
//     }
// }
