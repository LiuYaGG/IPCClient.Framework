using System.Drawing;
using System.Windows.Forms;

namespace IPCClient
{
    partial class ImportDialog
    {
        private Label _summary;
        private Label _info;
        private DataGridView _preview;
        private Button _append;
        private Button _replace;
        private Button _cancel;

        private void InitializeComponent()
        {
            _summary = new Label();
            _info = new Label();
            _preview = new DataGridView();
            _append = new Button();
            _replace = new Button();
            _cancel = new Button();
            ((System.ComponentModel.ISupportInitialize)_preview).BeginInit();
            SuspendLayout();
            //
            // _summary
            //
            _summary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _summary.AutoEllipsis = true;
            _summary.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            _summary.Location = new Point(16, 14);
            _summary.Name = "_summary";
            _summary.Size = new Size(752, 28);
            _summary.Text = "导入预览";
            _summary.UseMnemonic = false;
            //
            // _info
            //
            _info.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _info.AutoEllipsis = true;
            _info.ForeColor = Color.FromArgb(83, 105, 132);
            _info.Location = new Point(16, 48);
            _info.Name = "_info";
            _info.Size = new Size(752, 50);
            _info.Text = "请核对目标设备和点位。";
            _info.UseMnemonic = false;
            //
            // _preview
            //
            _preview.AllowUserToAddRows = false;
            _preview.AllowUserToDeleteRows = false;
            _preview.AllowUserToResizeRows = false;
            _preview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _preview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _preview.BackgroundColor = Color.White;
            _preview.BorderStyle = BorderStyle.None;
            _preview.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _preview.ColumnHeadersHeight = 34;
            _preview.GridColor = Color.FromArgb(211, 221, 234);
            _preview.Location = new Point(16, 102);
            _preview.Name = "_preview";
            _preview.ReadOnly = true;
            _preview.RowHeadersVisible = false;
            _preview.RowTemplate.Height = 30;
            _preview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _preview.Size = new Size(752, 288);
            _preview.TabIndex = 0;
            //
            // _append
            //
            _append.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _append.BackColor = Color.FromArgb(37, 99, 235);
            _append.DialogResult = DialogResult.Yes;
            _append.FlatStyle = FlatStyle.Flat;
            _append.ForeColor = Color.White;
            _append.Location = new Point(458, 402);
            _append.Name = "_append";
            _append.Size = new Size(100, 36);
            _append.TabIndex = 1;
            _append.Text = "追加点位";
            _append.UseVisualStyleBackColor = false;
            //
            // _replace
            //
            _replace.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _replace.BackColor = Color.White;
            _replace.DialogResult = DialogResult.OK;
            _replace.FlatAppearance.BorderColor = Color.FromArgb(149, 183, 227);
            _replace.FlatStyle = FlatStyle.Flat;
            _replace.Location = new Point(568, 402);
            _replace.Name = "_replace";
            _replace.Size = new Size(100, 36);
            _replace.TabIndex = 2;
            _replace.Text = "替换点表";
            _replace.UseVisualStyleBackColor = false;
            //
            // _cancel
            //
            _cancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _cancel.BackColor = Color.White;
            _cancel.DialogResult = DialogResult.Cancel;
            _cancel.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            _cancel.FlatStyle = FlatStyle.Flat;
            _cancel.Location = new Point(678, 402);
            _cancel.Name = "_cancel";
            _cancel.Size = new Size(90, 36);
            _cancel.TabIndex = 3;
            _cancel.Text = "取消";
            _cancel.UseVisualStyleBackColor = false;
            //
            // ImportDialog
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(240, 244, 249);
            CancelButton = _cancel;
            ClientSize = new Size(784, 454);
            Controls.Add(_summary);
            Controls.Add(_info);
            Controls.Add(_preview);
            Controls.Add(_append);
            Controls.Add(_replace);
            Controls.Add(_cancel);
            Font = new Font("Microsoft YaHei UI", 10F);
            ForeColor = Color.FromArgb(25, 43, 67);
            MinimumSize = new Size(694, 380);
            Name = "ImportDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "导入预览";
            ((System.ComponentModel.ISupportInitialize)_preview).EndInit();
            ResumeLayout(false);
        }
    }
}
