using AnimeSDK.HSR.DesignData.Core;
using Ellen.Resources.Config.Scene.Models;

namespace Ellen.Resources.Config.Scene;

public static class SceneSchemas
{
    public static HsrSerializer CreateSerializer()
    {
        HsrSchemaRegistry schemas = new();
        // 4.7.51 FloorCustomValueConfig.OJNNBEJLDIJ 的原生分发表。
        schemas.RegisterPolymorphic<FloorCustomValueConfig>(schema => schema
            .Add<FloorCustomValueConfig>(0).Add<FloorCustomBoolConfig>(1).Add<FloorCustomFloatConfig>(2)
            .Add<FloorCustomStringConfig>(3).Add<FloorTargetAgentConfig>(4));
        schemas.RegisterPolymorphic<RtLevelGroupInfoBase>(schema => schema
            .Add<RtLevelGroupInfoBase>(0).Add<LevelGroupInfo>(1).Add<RtLevelGroupInfo>(2));
        schemas.RegisterPolymorphic<SharedValue>(schema => schema.Add<SharedValue>(0).Add<SharedBool>(1)
            .Add<SharedFloat>(2).Add<SharedInt>(3).Add<SharedJsonConfig>(4).Add<SharedJsonConfigList>(5)
            .Add<SharedString>(6).Add<SharedStringList>(7).Add<SharedUint>(8));
        schemas.RegisterPolymorphic<AIVariable>(schema => schema.Add<AIVariable>(0).Add<AIVariableBool>(1)
            .Add<AIVariableDefaultSelectorConfigList>(2).Add<AIVariableFixPoint>(3).Add<AIVariableFloat>(4)
            .Add<AIVariableInt>(5).Add<AIVariableString>(6));
        schemas.RegisterPolymorphic<LevelDimensionFilterExpression>(schema => schema.Add<LevelDimensionFilterExpression>(0)
            .Add<LevelDimensionFilterCategoryExpression>(1).Add<LevelDimensionFilterHoyoTagExpression>(2).Add<LevelDimensionFilterIDExpression>(3));
        schemas.RegisterPolymorphic<LevelGroupAtmosphereLoadCondition>(schema => schema
            .Add<LevelGroupAtmosphereMainMissionCompleteCondition>(1).Add<LevelGroupAtmosphereSavedValueCondition>(2)
            .Add<LevelGroupMissionSavedValueCondition>(3).Add<LevelGroupSubMissionCompleteCondition>(4));
        schemas.RegisterPolymorphic<LevelPropParameter>(schema => schema.Add<LevelPropParameter>(0).Add<LevelPropDecalParam>(1)
            .Add<LevelPropMapHeliobusChallengeParam>(2).Add<LevelPropTimeRewindParameter>(3));
        schemas.RegisterPolymorphic<LevelEntitySpawnConfig>(schema => schema.Add<LevelEntitySpawnConfig>(0)
            .Add<LevelMonsterSpawnConfig>(1).Add<LevelNPCSpawnConfig>(2).Add<LevelPropSpawnConfig>(3));
        schemas.RegisterPolymorphic<PropTagComponent>(schema => schema.Add<PropTagComponent>(0).Add<PropSmellPathComponent>(1)
            .Add<PropTagBindTimeRewindControllerComponent>(2).Add<PropTagTimeRewindEntityComponent>(3));
        schemas.RegisterPolymorphic<SOTaskConfig>(schema => schema.Add<SO_FaceTo>(2).Add<SO_KeepDistanceMoveTo>(3)
            .Add<SO_MoveTo>(4).Add<SO_PlayFreeStyle>(5).Add<SO_PlayInteractOnPoint>(6).Add<SO_SendMessage>(7)
            .Add<SO_Sequence>(8).Add<SO_TriggerCustomString>(9).Add<SO_TriggerGroupEvent>(10).Add<SO_Wait>(11).Add<SO_WeightedSelector>(12));
        schemas.RegisterPolymorphic<LevelNPCNearbyConfig>(schema => schema.Add<LevelNPCNearbyAnimConfig>(1).Add<LevelNPCNearbyEventConfig>(2));
        schemas.RegisterPolymorphic<LevelEntityReferenceInfo>(schema => schema.Add<LevelEntityReferenceInfo>(0).Add<LevelEntityTypedReferenceInfo>(1));
        schemas.RegisterPolymorphic<LevelPedestrianV2IntersectionInfo>(schema => schema.Add<LevelPedestrianV2IntersectionInfo>(0)
            .Add<LevelPedestrianV2IntersectionChenLingFactoryInfo>(1).Add<LevelPedestrianV2IntersectionChenLingTribeInfo>(2)
            .Add<LevelPedestrianV2IntersectionCrosswalkInfo>(3).Add<LevelPedestrianV2IntersectionCrowdInfo>(4)
            .Add<LevelPedestrianV2IntersectionEscalatorInfo>(5).Add<LevelPedestrianV2IntersectionMechaWarehouseInfo>(6)
            .Add<LevelPedestrianV2IntersectionStationInfo>(7));
        schemas.RegisterPolymorphic<LevelPedestrianV2IntersectionChenLingFactoryStateInfo>(schema => schema
            .Add<LevelPedestrianV2IntersectionChenLingFactoryStateInfo>(0)
            .Add<LevelPedestrianV2IntersectionChenLingFactoryStateInfo_Possession>(1)
            .Add<LevelPedestrianV2IntersectionChenLingFactoryStateInfo_Throw>(2));
        schemas.RegisterPolymorphic<LevelAnchorParameter>(schema => schema.Add<LevelAnchorParameter>(0)
            .Add<LevelAnchorCameraParameter>(1).Add<LevelAnchorCoin40Parameter>(2));
        schemas.RegisterPolymorphic<LevelNPCOverrideBehaviorParameter>(schema => schema.Add<LevelNPCOverrideBehaviorParameter>(0).Add<LevelNPCTrainPassengerParam>(1));
        schemas.RegisterPolymorphic<LittleGameLevelVarBindingExtraInfo>(schema => schema.Add<FiveDimLevelVarBindingExtraInfo>(1));
        schemas.RegisterPolymorphic<DynamicJsonConfig>(schema => schema.Add<DynamicJsonConfig>(0).Add<AudienceGroupMemberInfo>(1)
            .Add<GameLevelObjectRefConfig>(2).Add<MunicipalChatEntityInfo>(3));
        schemas.RegisterValueCodec<System.Numerics.Vector2>(reader => new(reader.ReadSingle(), reader.ReadSingle()),
            (writer, value) => { writer.WriteSingle(value.X); writer.WriteSingle(value.Y); });
        schemas.RegisterValueCodec<System.Numerics.Vector3>(reader => new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()),
            (writer, value) => { writer.WriteSingle(value.X); writer.WriteSingle(value.Y); writer.WriteSingle(value.Z); });
        schemas.RegisterValueCodec<JsonEnum>(reader => new() { Category = reader.ReadInt32(), Value = reader.ReadInt32() },
            (writer, value) => { writer.WriteInt32(value.Category); writer.WriteInt32(value.Value); });
        schemas.RegisterValueCodec<DynamicFloat>(ReadDynamicFloat, WriteDynamicFloat);
        schemas.RegisterObject(new UnsupportedSceneSchema<TaskConfig>());
        schemas.RegisterObject(new UnsupportedSceneSchema<AISelector>());
        schemas.RegisterObject(new UnsupportedSceneSchema<TargetSeqOperation>());
        schemas.RegisterObject(new UnsupportedSceneSchema<TargetEvaluator>());
        schemas.RegisterObject(new UnsupportedSceneSchema<BaseSortConfig>());
        return new(schemas);
    }

    private sealed class UnsupportedSceneSchema<T> : HsrObjectSchema<T>
    {
        public override bool HasPresenceMask => false;
        public override IReadOnlyList<HsrFieldSchema> Fields => [];
        public override T Read(HsrReader reader) => throw new NotSupportedException($"{typeof(T).Name} 的完整类型分派尚未恢复（byte {reader.Position}）。");
        public override void Write(HsrWriter writer, T value) => throw new NotSupportedException($"{typeof(T).Name} 的完整类型分派尚未恢复。");
    }

    private static DynamicFloat ReadDynamicFloat(HsrReader reader)
    {
        if (!reader.ReadBoolean()) return new() { fixedValue = reader.ReadFixPoint() };
        DynamicFloatExpression expression = new();
        expression.Operations = new byte[reader.ReadByte()];
        foreach (ref byte operation in expression.Operations.AsSpan()) operation = reader.ReadByte();
        expression.Constants = new HsrFixPoint[reader.ReadByte()];
        foreach (ref HsrFixPoint constant in expression.Constants.AsSpan()) constant = reader.ReadFixPoint();
        expression.Parameters = new int[reader.ReadByte()];
        foreach (ref int parameter in expression.Parameters.AsSpan()) parameter = reader.ReadInt32();
        return new() { postfixExpr = expression };
    }

    private static void WriteDynamicFloat(HsrWriter writer, DynamicFloat value)
    {
        if (value.postfixExpr is not { } expression) { writer.WriteBoolean(false); writer.WriteFixPoint(value.fixedValue); return; }
        if (expression.Operations.Length > byte.MaxValue || expression.Constants.Length > byte.MaxValue || expression.Parameters.Length > byte.MaxValue)
            throw new InvalidDataException("DynamicFloat 表达式数组不能超过 255 项。");
        writer.WriteBoolean(true);
        writer.WriteByte((byte)expression.Operations.Length);
        writer.WriteBytes(expression.Operations);
        writer.WriteByte((byte)expression.Constants.Length);
        foreach (var constant in expression.Constants) writer.WriteFixPoint(constant);
        writer.WriteByte((byte)expression.Parameters.Length);
        foreach (int parameter in expression.Parameters) writer.WriteInt32(parameter);
    }
}
