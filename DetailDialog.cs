namespace IPCClient
{
    public partial class DetailDialog : Form
    {
        public DetailDialog()
        {
            InitializeComponent();
        }

        internal DetailDialog(string title, string text) : this()
        {
            Text = title;
            _body.Text = text;
        }

        private void DetailDialog_Shown(object? sender, EventArgs e)
        {
            _body.Select(0, 0);
        }

        private void DetailDialog_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Escape) return;
            e.SuppressKeyPress = true;
            Close();
        }
    }
}
