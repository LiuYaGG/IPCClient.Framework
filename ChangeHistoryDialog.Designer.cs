namespace IPCClient
{
    partial class ChangeHistoryDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this._layout = new System.Windows.Forms.TableLayoutPanel();
            this._hint = new System.Windows.Forms.Label();
            this._pause = new System.Windows.Forms.CheckBox();
            this._list = new System.Windows.Forms.DataGridView();
            this._timeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._addressColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._previousColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._currentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._timer = new System.Windows.Forms.Timer(this.components);
            this._layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this._list).BeginInit();
            this.SuspendLayout();
            //
            // _layout
            //
            this._layout.ColumnCount = 2;
            this._layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this._layout.Controls.Add(this._hint, 0, 0);
            this._layout.Controls.Add(this._pause, 1, 0);
            this._layout.Controls.Add(this._list, 0, 1);
            this._layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._layout.Location = new System.Drawing.Point(16, 16);
            this._layout.Margin = new System.Windows.Forms.Padding(0);
            this._layout.Name = "_layout";
            this._layout.RowCount = 2;
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._layout.Size = new System.Drawing.Size(828, 448);
            this._layout.TabIndex = 0;
            //
            // _hint
            //
            this._hint.AutoEllipsis = true;
            this._hint.Dock = System.Windows.Forms.DockStyle.Fill;
            this._hint.ForeColor = System.Drawing.Color.FromArgb(83, 105, 132);
            this._hint.Location = new System.Drawing.Point(0, 0);
            this._hint.Margin = new System.Windows.Forms.Padding(0);
            this._hint.Name = "_hint";
            this._hint.Size = new System.Drawing.Size(708, 44);
            this._hint.TabIndex = 0;
            this._hint.Text = "暂无数值变化记录";
            this._hint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._hint.UseMnemonic = false;
            //
            // _pause
            //
            this._pause.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this._pause.AutoSize = true;
            this._pause.Location = new System.Drawing.Point(741, 10);
            this._pause.Name = "_pause";
            this._pause.Size = new System.Drawing.Size(84, 24);
            this._pause.TabIndex = 1;
            this._pause.Text = "暂停刷新";
            this._pause.UseVisualStyleBackColor = true;
            //
            // _list
            //
            this._list.AllowUserToAddRows = false;
            this._list.AllowUserToDeleteRows = false;
            this._list.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(249, 251, 254);
            this._list.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._list.BackgroundColor = System.Drawing.Color.White;
            this._list.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._list.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._list.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(240, 244, 249);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(83, 105, 132);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(7, 0, 2, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(240, 244, 249);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(83, 105, 132);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._list.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._list.ColumnHeadersHeight = 38;
            this._list.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._list.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this._timeColumn, this._nameColumn, this._addressColumn, this._previousColumn, this._currentColumn });
            this._layout.SetColumnSpan(this._list, 2);
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(25, 43, 67);
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(7, 0, 2, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(231, 241, 255);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(25, 43, 67);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._list.DefaultCellStyle = dataGridViewCellStyle3;
            this._list.Dock = System.Windows.Forms.DockStyle.Fill;
            this._list.EnableHeadersVisualStyles = false;
            this._list.GridColor = System.Drawing.Color.FromArgb(229, 236, 244);
            this._list.Location = new System.Drawing.Point(0, 44);
            this._list.Margin = new System.Windows.Forms.Padding(0);
            this._list.MultiSelect = false;
            this._list.Name = "_list";
            this._list.ReadOnly = true;
            this._list.RowHeadersVisible = false;
            this._list.RowTemplate.Height = 39;
            this._list.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._list.Size = new System.Drawing.Size(828, 404);
            this._list.TabIndex = 2;
            this._list.VirtualMode = true;
            this._list.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.List_CellDoubleClick);
            this._list.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.List_CellValueNeeded);
            //
            // _timeColumn
            //
            this._timeColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._timeColumn.FillWeight = 155F;
            this._timeColumn.HeaderText = "变化时间";
            this._timeColumn.MinimumWidth = 182;
            this._timeColumn.Name = "_timeColumn";
            this._timeColumn.ReadOnly = true;
            this._timeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // _nameColumn
            //
            this._nameColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._nameColumn.HeaderText = "点位名称";
            this._nameColumn.MinimumWidth = 115;
            this._nameColumn.Name = "_nameColumn";
            this._nameColumn.ReadOnly = true;
            this._nameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // _addressColumn
            //
            this._addressColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._addressColumn.HeaderText = "地址";
            this._addressColumn.MinimumWidth = 106;
            this._addressColumn.Name = "_addressColumn";
            this._addressColumn.ReadOnly = true;
            this._addressColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // _previousColumn
            //
            this._previousColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._previousColumn.FillWeight = 128F;
            this._previousColumn.HeaderText = "变化前";
            this._previousColumn.MinimumWidth = 114;
            this._previousColumn.Name = "_previousColumn";
            this._previousColumn.ReadOnly = true;
            this._previousColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // _currentColumn
            //
            this._currentColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(0, 127, 94);
            this._currentColumn.DefaultCellStyle = dataGridViewCellStyle4;
            this._currentColumn.FillWeight = 128F;
            this._currentColumn.HeaderText = "变化后";
            this._currentColumn.MinimumWidth = 114;
            this._currentColumn.Name = "_currentColumn";
            this._currentColumn.ReadOnly = true;
            this._currentColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // _timer
            //
            this._timer.Interval = 500;
            this._timer.Tick += new System.EventHandler(this.Timer_Tick);
            //
            // ChangeHistoryDialog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(860, 480);
            this.Controls.Add(this._layout);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(620, 300);
            this.Name = "ChangeHistoryDialog";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "变化记录";
            this.Load += new System.EventHandler(this.ChangeHistoryDialog_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ChangeHistoryDialog_KeyDown);
            this._layout.ResumeLayout(false);
            this._layout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this._list).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _layout;
        private System.Windows.Forms.Label _hint;
        private System.Windows.Forms.CheckBox _pause;
        private System.Windows.Forms.DataGridView _list;
        private System.Windows.Forms.DataGridViewTextBoxColumn _timeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _addressColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _previousColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _currentColumn;
        private System.Windows.Forms.Timer _timer;
    }
}
