using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using AnimeSDK.HSR.DesignData.Excel;
using Ellen.Resources.Config.Scene;

namespace Ellen.Resources;

public sealed class GameTableCatalog
{
    internal static GameTableCatalog? Current { get; set; }
    public static GameTableCatalog Instance => Current ?? throw new InvalidOperationException("游戏资源尚未初始化。");
    private readonly FrozenDictionary<Type, HsrExcelTableBase> _tables;
    internal GameTableCatalog(IEnumerable<HsrExcelTableBase> tables) => _tables = tables.ToFrozenDictionary(table => table.TableType);
    public int LoadedTableCount => _tables.Count;
    public SceneCatalog Scenes { get; internal set; } = SceneCatalog.Empty;
    public T GetTable<T>() where T : HsrExcelTableBase => TryGetTable<T>(out var table) ? table : throw new KeyNotFoundException("表未加载：" + typeof(T));
    public bool TryGetTable<T>([NotNullWhen(true)] out T? table) where T : HsrExcelTableBase
    {
        table = _tables.TryGetValue(typeof(T), out var value) ? (T)value : null; return table is not null;
    }
    public ExcelRowBase? GetRowById<T>(uint id) where T : HsrExcelTableBase, IExcelTable => GetTable<T>().GetRowById(id);
    public IEnumerable<ExcelRowBase> GetRowsById<T>(uint id) where T : HsrExcelTableBase, IExcelTable => GetTable<T>().GetRowsById(id);
}
