using System.Diagnostics;
using System.Reflection;
using AnimeSDK.HSR.DesignData;
using AnimeSDK.HSR.DesignData.Core;
using AnimeSDK.HSR.DesignData.Excel;
using Ellen.Configuration;
using Ellen.Resources.Config.Scene;
using Ellen.Resources.Tables;
using Serilog;

namespace Ellen.Resources;

public static class ResourcesLoader
{
    public static void Load(GameDataOptions options)
    {
        string stage = "挂载 DesignData", resource = options.GameDirectory;
        var previous = GameTableCatalog.Current;
        try
        {
            Log.Information("开始加载 DesignData");
            using var vfs = HsrDesignDataVfs.OpenGame(options.GameDirectory);
            stage = "读取 Excel"; resource = "扫描表类型";
            var types = typeof(ResourcesLoader).Assembly.GetTypes()
                .Where(type => !type.IsAbstract && !type.ContainsGenericParameters && type.IsDefined(typeof(HsrTableAttribute))
                    && type.GetCustomAttribute<BinaryTableAttribute>()?.Verified == true).ToArray();
            HsrTableReader reader = new(vfs);
            List<HsrExcelTableBase> tables = [];
            for (int index = 0; index < types.Length; index++)
            {
                var type = types[index]; resource = type.Name;
                if (Activator.CreateInstance(type) is not HsrExcelTableBase table) throw new InvalidDataException("无效游戏表：" + type);
                table.Load(reader, skipMissing: true); tables.Add(table);
                if (table.Files.Count == 0) Log.Warning("Skipped Excel：{Table}，资源未安装", resource);
                else Log.Information("Loaded Excel：{Table} ({Rows} rows)", resource, ((IExcelTable)table).Rows.Count);
            }
            stage = "构建表目录"; resource = nameof(GameTableCatalog);
            GameTableCatalog candidate = new(tables); GameTableCatalog.Current = candidate;
            stage = "OnLoad";
            foreach (IExcelTable table in tables)
            {
                resource = table.GetType().Name;
                foreach (var row in table.Rows) row.OnLoad();
            }
            stage = "OnFinalize";
            foreach (IExcelTable table in tables)
            {
                resource = table.GetType().Name;
                foreach (var row in table.Rows) row.OnFinalize(candidate);
            }
            stage = "Validate";
            foreach (IExcelTable table in tables)
            {
                resource = table.GetType().Name;
                foreach (var row in table.Rows) row.Validate(candidate);
            }
            stage = "加载 Scene"; resource = "RuntimeFloor / Group";
            Stopwatch sceneTimer = Stopwatch.StartNew();
            var requests = candidate.GetTable<MazePlaneExcel>().Rows
                .SelectMany(plane => plane.FloorIDList.Select(id => new SceneFloorRequest(plane.PlaneID, id))).Distinct().ToArray();
            candidate.Scenes = new SceneLoader(new(vfs, SceneSchemas.CreateSerializer())).Load(requests);
            Log.Information("Loaded Scene：{Floors} Floors，耗时 {ElapsedSeconds:F2} s", candidate.Scenes.Floors.Count, sceneTimer.Elapsed.TotalSeconds);
            stage = "校验初始配置"; resource = $"SceneEntry={options.InitialSceneEntryId}, Avatars=[{string.Join(", ", options.InitialAvatarIds)}]";
            var initialEntry = candidate.GetTable<MapEntranceExcel>().GetData(options.InitialSceneEntryId);
            if (!candidate.Scenes.Floors.TryGetValue(new(initialEntry.PlaneID, initialEntry.FloorID), out var initialFloor))
                throw new InvalidDataException("初始场景 Floor 未加载。");
            initialFloor.ResolveAnchor(initialFloor.DefaultDimensionID, initialEntry.StartGroupID, initialEntry.StartAnchorID);
            foreach (uint avatar in options.InitialAvatarIds) if (candidate.GetTable<AvatarConfigExcel>().GetRowById(avatar) is null) throw new InvalidDataException($"初始角色 {avatar} 不存在。");
        }
        catch (Exception error)
        {
            GameTableCatalog.Current = previous;
            Log.Error(error, "游戏资源加载失败：阶段 {Stage}，资源 {Resource}", stage, resource);
            throw;
        }
    }
}
