using IPC.Plc.Communication.Core;
using IPC.Plc.Framework;
using IPC.Runtime.Values;
using static IPCClient.MonitorUi;

namespace IPCClient;

public partial class MainForm
{
    private void RebuildGrid(MonitorPoint? select = null)
    {
        string filter = _active.Filter.Trim();
        _grid.CurrentCell = null;
        _grid.RowCount = 0;
        _visible.Clear();
        foreach (var point in _active.Points)
        {
            var d = point.Definition;
            if (filter.Length == 0 || d.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                d.Address.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                _visible.Add(point);
        }
        _grid.RowCount = _visible.Count;
        _grid.Invalidate();
        if (_visible.Count != 0)
        {
            int index = select == null ? 0 : Math.Max(0, _visible.IndexOf(select));
            _grid.CurrentCell = _grid[0, index];
        }
        UpdateActions();
    }

    private static string CurrentValue(PlcSnapshot? snapshot)
        => snapshot?.Quality is TagQuality.Good or TagQuality.Uncertain
            ? PlcValueFormatter.Format(snapshot.Value) : "—";

    private static string Quality(PlcSnapshot? snapshot)
        => snapshot == null ? "未监控" : snapshot.IsIsolated ? "已隔离" : QualityText(snapshot.Quality);

    private static string TypeCaption(PointDefinition point)
        => point.Type + (point.Length > 1 ? $"[{point.Length}]" : "") + (point.Offset > 0 ? $" +{point.Offset}" : "");

    private void Grid_Paint(object? sender, PaintEventArgs e)
    {
        if (_active == null || _visible.Count != 0) return;
        string text = _active.Points.Count == 0
            ? $"暂无监控点位  ·  {DataType} 地址示例  {DeviceCatalog.Example(_active.Driver, DataType)}"
            : "没有匹配的点位";
        var bounds = _grid.ClientRectangle;
        bounds.Y += _grid.ColumnHeadersHeight;
        bounds.Height -= _grid.ColumnHeadersHeight + SystemInformation.HorizontalScrollBarHeight;
        if (bounds.Height > 0)
            TextRenderer.DrawText(e.Graphics, text, _grid.Font, bounds, Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
    }

    private void Grid_CellValueNeeded(object? sender, DataGridViewCellValueEventArgs e)
    {
        if ((uint)e.RowIndex >= _visible.Count || e.ColumnIndex < 0) return;
        var point = _visible[e.RowIndex];
        var d = point.Definition;
        var snapshot = point.Tag?.Snapshot;
        var column = _grid.Columns[e.ColumnIndex];
        if (column == colPoint) e.Value = d.Name;
        else if (column == colAddress) e.Value = d.Address;
        else if (column == colType) e.Value = TypeCaption(d);
        else if (column == colPeriod) e.Value = d.Period == 0 ? _active.Period : d.Period;
        else if (column == colValue) e.Value = CurrentValue(snapshot);
        else if (column == colPrevious) e.Value = point.Stats.Previous;
        else if (column == colQuality) e.Value = Quality(snapshot);
        else if (column == colChanges) e.Value = point.Stats.Count;
        else if (column == colTime) e.Value = snapshot != null && snapshot.Timestamp != default
            ? snapshot.Timestamp.ToLocalTime().ToString("HH:mm:ss.fff") : "—";
        else if (column == colError) e.Value = snapshot?.LastError ?? "";
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if ((uint)e.RowIndex >= _visible.Count || e.CellStyle == null) return;
        var point = _visible[e.RowIndex];
        if (e.ColumnIndex == colQuality.Index)
        {
            var color = point.Tag?.Snapshot.Quality switch
            {
                TagQuality.Good => Green,
                TagQuality.Unknown or null => Muted,
                _ => Red
            };
            e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = color;
        }
        if (e.ColumnIndex != colValue.Index || point.Tag?.Snapshot.Quality != TagQuality.Good) return;
        if (!point.Stats.Highlight) return;
        e.CellStyle.BackColor = e.CellStyle.SelectionBackColor = Color.FromArgb(214, 249, 237);
        e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = Green;
    }

    private void ShowPoint(MonitorPoint point)
    {
        var d = point.Definition;
        var snapshot = point.Tag?.Snapshot;
        var stats = point.Stats;
        var lastError = snapshot?.LastError;
        var time = snapshot != null && snapshot.Timestamp != default
            ? snapshot.Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss.fff") : "—";
        using var dialog = new DetailDialog("点位详情 · " + d.Name,
            $"地址    {d.Address}\r\n类型    {d.Type}     长度    {d.Length}     偏移    {d.Offset}\r\n" +
            $"周期    {(d.Period > 0 ? d.Period : _active.Period)} ms\r\n" +
            $"质量    {Quality(snapshot)}     采样时间    {time}\r\n\r\n" +
            $"当前值\r\n{CurrentValue(snapshot)}\r\n\r\n上一次值（变化 {stats.Count} 次）\r\n{stats.Previous}\r\n\r\n" +
            $"最近错误\r\n{(string.IsNullOrEmpty(lastError) ? "无" : lastError)}");
        dialog.ShowDialog(this);
    }
}
