// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Resources.Custom;
// using Ellen.Util;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueBuffGroup.json")]
// public partial class RogueBuffGroupExcel : BaseRogueBuffGroupExcel
// {
//     [JsonProperty("IDLBMIHBAPB")] public int GroupID { get; set; }
//     [JsonProperty("GNGDPDOMDFH")] public List<int> BuffTagList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return GroupID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueBuffGroupData[GetId()] = this;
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
//         foreach (var buffId in BuffTagList)
//         {
//             List<RogueBuffExcel> buffs =
//             [
//                 .. GameData.RogueBuffData.Where(x => x.Value is RogueBuffExcel).Select(x =>
//                     (x.Value as RogueBuffExcel)!).ToList()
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
//                 if (group is not RogueBuffGroupExcel e) continue;
//                 e.LoadBuff();
//                 BuffList.SafeAddRange(e.BuffList);
//                 count++;
//             }
//         }
//
//         if (count == BuffTagList.Count) IsLoaded = true;
//     }
// }
