using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using AnimeSDK.HSR.DesignData;
using AnimeSDK.HSR.DesignData.Excel;

namespace Ellen.Resources;

public interface IExcelTable
{
    IReadOnlyList<ExcelRowBase> Rows { get; }
    ExcelRowBase? GetRowById(uint id);
    IEnumerable<ExcelRowBase> GetRowsById(uint id);
}

public abstract class ExcelTableBase<TRow> : HsrExcelTableBase<TRow>, IExcelTable where TRow : ExcelRowBase
{
    private FrozenDictionary<uint, TRow> _rowsById = FrozenDictionary<uint, TRow>.Empty;
    private FrozenSet<uint> _duplicateIds = FrozenSet<uint>.Empty;
    protected virtual bool AllowDuplicateIds => false;

    protected override void Commit(IReadOnlyList<TRow> rows, IReadOnlyList<HsrTableFileInfo> files, HsrTableSchema<TRow> schema, CancellationToken cancellation)
    {
        Dictionary<uint, TRow> byId = new(rows.Count);
        HashSet<uint> duplicateIds = [];
        for (int index = 0; index < rows.Count; index++)
        {
            cancellation.ThrowIfCancellationRequested();
            uint id = rows[index].GetId();
            if (byId.TryAdd(id, rows[index])) continue;
            if (!AllowDuplicateIds) throw new InvalidDataException($"{TableType.Name} 的 ID {id} 在第 {index} 行重复。");
            duplicateIds.Add(id);
        }
        var indexById = byId.ToFrozenDictionary();
        var duplicates = duplicateIds.ToFrozenSet();
        cancellation.ThrowIfCancellationRequested();
        _rowsById = indexById; _duplicateIds = duplicates;
        base.Commit(rows, files, schema, cancellation);
    }

    public TRow? GetRowById(uint id)
    {
        if (_duplicateIds.Contains(id)) throw new InvalidOperationException($"{TableType.Name} 的 ID {id} 对应多行，请使用 GetRowsById。");
        return _rowsById.GetValueOrDefault(id);
    }

    public IEnumerable<TRow> GetRowsById(uint id)
    {
        if (!_rowsById.TryGetValue(id, out var row)) return [];
        return _duplicateIds.Contains(id) ? Rows.Where(value => value.GetId() == id) : [row];
    }

    public TRow GetData(uint id) => GetRowById(id) ?? throw new KeyNotFoundException($"{TableType.Name} 未找到 ID {id}。");
    public bool TryGetData(uint id, [NotNullWhen(true)] out TRow? row) { row = GetRowById(id); return row is not null; }
    IReadOnlyList<ExcelRowBase> IExcelTable.Rows => Rows;
    ExcelRowBase? IExcelTable.GetRowById(uint id) => GetRowById(id);
    IEnumerable<ExcelRowBase> IExcelTable.GetRowsById(uint id) => GetRowsById(id);
}
