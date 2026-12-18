namespace IPCClient
{
    public partial class ChangeHistoryDialog : Form
    {
        private readonly DeviceSession? _session;
        private Change[] _rows = [];

        public ChangeHistoryDialog()
        {
            InitializeComponent();
        }

        internal ChangeHistoryDialog(DeviceSession session) : this()
        {
            _session = session;
            Text = $"{Text} · {session}";
        }

        private void ChangeHistoryDialog_Load(object? sender, EventArgs e)
        {
            if (_session == null) return;
            RefreshList();
            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            RefreshList();
        }

        private void RefreshList()
        {
            if (_session == null || _pause.Checked) return;
            _rows = _session.Recent();
            _hint.Text = _rows.Length == 0
                ? "暂无数值变化记录"
                : $"最近 {_rows.Length} 条变化  ·  保留本程序运行期间该协议的最近 500 条";
            if (_list.RowCount != _rows.Length) _list.RowCount = _rows.Length;
            _list.Invalidate();
        }

        private void List_CellValueNeeded(object? sender, DataGridViewCellValueEventArgs e)
        {
            if ((uint)e.RowIndex >= _rows.Length) return;
            var change = _rows[e.RowIndex];
            var column = _list.Columns[e.ColumnIndex];
            if (column == _timeColumn) e.Value = change.Time.ToString("MM-dd HH:mm:ss.fff");
            else if (column == _nameColumn) e.Value = change.Name;
            else if (column == _addressColumn) e.Value = change.Address;
            else if (column == _previousColumn) e.Value = change.Previous;
            else if (column == _currentColumn) e.Value = change.Current;
        }

        private void List_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if ((uint)e.RowIndex >= _rows.Length) return;
            var change = _rows[e.RowIndex];
            using var dialog = new DetailDialog("变化详情 · " + change.Name,
                $"{change.Time:yyyy-MM-dd HH:mm:ss.fff}    {change.Address}\r\n\r\n" +
                $"变化前\r\n{change.Previous}\r\n\r\n变化后\r\n{change.Current}");
            dialog.ShowDialog(this);
        }

        private void ChangeHistoryDialog_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Escape) return;
            e.SuppressKeyPress = true;
            Close();
        }
    }
}
