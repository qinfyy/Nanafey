using AbcDumper.Proto;
using Ellen.Database;

namespace Ellen.Game;

public sealed class AdventureSceneLogic(Player player) : PlayerLogicBase(player)
{
    private const uint StarterSceneId = 700;
    private const uint ScenePosVersion = 1;
    private ulong ActorEntityId => ((ulong)Player.Uid << 32) | 1UL;
    private AdventureSceneCompBin Data => Player.SaveData.AdventureSceneComp;

    protected internal override void OnPlayerEvent(PlayerEventType type, int param1, int param2, int param3, object? state)
    {
        if (type != PlayerEventType.Login || Data.Position is not null) return;
        // 0.75.2 场景 700 的第二个出生点；出生点不是传送点 ID。
        Data.Position = new() { X = 2.42f, Y = -1.8985f, Z = 41.331f, RotationY = -148.874f };
        MarkDirty();
    }

    public SceneInfo BuildInfo()
    {
        Player.RequireLock();
        AdventurePositionBin position = GetPosition();
        SceneInfo info = new() { SceneId = StarterSceneId, OwnerUid = Player.Uid, ScenePosVersion = ScenePosVersion };
        info.SceneEntityList.Add(new()
        {
            EntityId = ActorEntityId,
            EntityType = SceneEntityType.EntityActor,
            OwnerUid = Player.Uid,
            SceneActor = new() { ConfigId = InitialPlayerTemplate.StarterActorId, PlayerUid = Player.Uid },
            Motion = new()
            {
                Position = new() { X = position.X, Y = position.Y, Z = position.Z },
                Rotation = new() { X = position.RotationX, Y = position.RotationY, Z = position.RotationZ }
            }
        });
        return info;
    }

    public Retcode Move(SceneEntityMoveReq request)
    {
        Player.RequireLock();
        if (request.ScenePosVersion != ScenePosVersion) return Retcode.RetScenePosVersionNotMatch;
        if (request.EntityMotionList.Count != 1 || request.EntityMotionList[0] is not { Motion: { } motion } entity || entity.EntityId != ActorEntityId)
            return Retcode.RetReqParaInvalid;

        if (!IsValid(motion.Position) || !IsValid(motion.Rotation)) return Retcode.RetReqParaInvalid;
        AdventurePositionBin position = GetPosition();
        if (motion.Position is { } p && (position.X, position.Y, position.Z) != (p.X, p.Y, p.Z))
        {
            (position.X, position.Y, position.Z) = (p.X, p.Y, p.Z);
            MarkDirty();
        }
        if (motion.Rotation is { } r && (position.RotationX, position.RotationY, position.RotationZ) != (r.X, r.Y, r.Z))
        {
            (position.RotationX, position.RotationY, position.RotationZ) = (r.X, r.Y, r.Z);
            MarkDirty();
        }
        return Retcode.RetSucc;
    }

    private AdventurePositionBin GetPosition() => Data.Position ?? throw new InvalidOperationException("冒险场景尚未初始化。");
    private static bool IsValid(SceneVector? value) => value is null || InBounds(value.X) && InBounds(value.Y) && InBounds(value.Z);
    private static bool InBounds(float value) => value is >= -1_000_000 and <= 1_000_000;
}
