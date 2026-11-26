using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Tables;

namespace Ellen.Gateway.Handlers;

public static class RecommendHandler
{
    public static void OnGetBigDataRecommendCsReq(GatewaySession session, byte[] bytes)
    {
        var request = GetBigDataRecommendCsReq.Parser.ParseFrom(bytes);
        var response = new GetBigDataRecommendScRsp
        {
            RecommendKeyId = request.RecommendKeyId,
            BigDataRecommendType = request.BigDataRecommendType,
            HasRecommended = true,
        };

        switch (request.BigDataRecommendType)
        {
            case BigDataRecommendType.Equipment:
                if (GameTableCatalog.Instance.TryGetTable<GridFightRoleRecommendEquipExcel>(out var equipmentTable))
                {
                    var equipmentIds = equipmentTable.GetRowsById(request.RecommendKeyId)
                        .Cast<Resources.Rows.GridFightRoleRecommendEquipConfigRow>()
                        .SelectMany(row => row.FirstRecommendEquipList.Concat(row.SecondRecommendEquipList))
                        .Where(id => id != 0).Distinct().ToArray();
                    var recommendations = new EquipmentRecommendList();
                    foreach (uint id in equipmentIds)
                        recommendations.EquipmentList.Add(new EquipmentRecommendInfo { EquipmentId = id });
                    response.RecommendedEquipmentList = recommendations;
                }
                break;
            case BigDataRecommendType.RelicSuit:
                if (GameTableCatalog.Instance.TryGetTable<AvatarRelicRecommendExcel>(out var relicTable) &&
                    relicTable.GetRowById(request.RecommendKeyId) is Resources.Rows.AvatarRelicRecommendRow relicRow)
                {
                    var recommendations = new RelicRecommendList();
                    foreach (uint outerSet in relicRow.Set4IDList.Where(id => id != 0).Distinct())
                    foreach (uint innerSet in relicRow.Set2IDList.Where(id => id != 0).Distinct())
                        recommendations.RelicList.Add(new RelicRecommendInfo { OuterRelicSet = outerSet, InnerRelicSet = innerSet });
                    response.RecommendedRelicList = recommendations;
                }
                break;
        }

        session.Send(CmdIds.GetBigDataRecommendScRsp, response);
    }

    public static void OnGetBigDataAllRecommendCsReq(GatewaySession session, byte[] bytes)
    {
        var request = GetBigDataAllRecommendCsReq.Parser.ParseFrom(bytes);
        var response = new GetBigDataAllRecommendScRsp { BigDataRecommendType = request.BigDataRecommendType };
        var catalog = GameTableCatalog.Instance;

        switch (request.BigDataRecommendType)
        {
            case BigDataRecommendType.RelicAvatar:
                var relicAvatar = new BigDataRecommendRelicAvatar();
                foreach (var avatar in catalog.GetTable<AvatarConfigExcel>().Rows)
                    relicAvatar.RecommendedAvatarInfoList.Add(new RecommendedAvatarInfo { RecommendAvatarId = avatar.AvatarID });
                response.RelicAvatar = relicAvatar;
                break;
            case BigDataRecommendType.AvatarRelic:
                if (catalog.TryGetTable<AvatarRelicRecommendExcel>(out var relicTable))
                {
                    var avatarRelic = new BigDataRecommendAvatarRelic();
                    foreach (var row in relicTable.Rows)
                        avatarRelic.RecommendedRelicInfoList.Add(new BigDataAvatarRelicRecommend { AvatarId = row.AvatarID });
                    response.AvatarRelic = avatarRelic;
                }
                break;
        }

        session.Send(CmdIds.GetBigDataAllRecommendScRsp, response);
    }
}
