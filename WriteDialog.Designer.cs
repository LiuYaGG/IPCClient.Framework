namespace IPCClient
{
    partial class WriteDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._deviceLabel = new System.Windows.Forms.Label();
            this._target = new System.Windows.Forms.TextBox();
            this._typeLabel = new System.Windows.Forms.Label();
            this._currentLabel = new System.Windows.Forms.Label();
            this._current = new System.Windows.Forms.TextBox();
            this._valueLabel = new System.Windows.Forms.Label();
            this._editor = new System.Windows.Forms.Panel();
            this._input = new System.Windows.Forms.TextBox();
            this._boolean = new System.Windows.Forms.ComboBox();
            this._hint = new System.Windows.Forms.Label();
            this._notice = new System.Windows.Forms.Label();
            this._confirm = new System.Windows.Forms.Button();
            this._cancel = new System.Windows.Forms.Button();
            this._editor.SuspendLayout();
            this.SuspendLayout();
            //
            // _deviceLabel
            //
            this._deviceLabel.Location = new System.Drawing.Point(22, 15);
            this._deviceLabel.Name = "_deviceLabel";
            this._deviceLabel.Size = new System.Drawing.Size(496, 23);
            this._deviceLabel.TabIndex = 10;
            this._deviceLabel.AutoEllipsis = true;
            this._deviceLabel.ForeColor = System.Drawing.Color.FromArgb(83, 105, 132);
            this._deviceLabel.Text = "设备与连接地址";
            this._deviceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._deviceLabel.UseMnemonic = false;
            //
            // _target
            //
            this._target.Location = new System.Drawing.Point(22, 45);
            this._target.Name = "_target";
            this._target.Size = new System.Drawing.Size(496, 26);
            this._target.TabIndex = 5;
            this._target.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._target.BackColor = System.Drawing.Color.White;
            this._target.ForeColor = System.Drawing.Color.FromArgb(25, 43, 67);
            this._target.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold);
            this._target.ReadOnly = true;
            this._target.TabStop = false;
            this._target.Text = "点位名称    ·    地址";
            //
            // _typeLabel
            //
            this._typeLabel.Location = new System.Drawing.Point(22, 76);
            this._typeLabel.Name = "_typeLabel";
            this._typeLabel.Size = new System.Drawing.Size(496, 23);
            this._typeLabel.TabIndex = 12;
            this._typeLabel.AutoEllipsis = true;
            this._typeLabel.ForeColor = System.Drawing.Color.FromArgb(83, 105, 132);
            this._typeLabel.Text = "数据类型与长度";
            this._typeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._typeLabel.UseMnemonic = false;
            //
            // _currentLabel
            //
            this._currentLabel.Location = new System.Drawing.Point(22, 111);
            this._currentLabel.Name = "_currentLabel";
            this._currentLabel.Size = new System.Drawing.Size(496, 23);
            this._currentLabel.TabIndex = 13;
            this._currentLabel.AutoEllipsis = true;
            this._currentLabel.ForeColor = System.Drawing.Color.FromArgb(25, 43, 67);
            this._currentLabel.Text = "当前值";
            this._currentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._currentLabel.UseMnemonic = false;
            //
            // _current
            //
            this._current.Location = new System.Drawing.Point(22, 139);
            this._current.Name = "_current";
            this._current.Size = new System.Drawing.Size(496, 52);
            this._current.TabIndex = 4;
            this._current.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);
            this._current.ForeColor = System.Drawing.Color.FromArgb(25, 43, 67);
            this._current.Multiline = true;
            this._current.ReadOnly = true;
            this._current.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._current.TabStop = false;
            //
            // _valueLabel
            //
            this._valueLabel.Location = new System.Drawing.Point(22, 202);
            this._valueLabel.Name = "_valueLabel";
            this._valueLabel.Size = new System.Drawing.Size(496, 23);
            this._valueLabel.TabIndex = 15;
            this._valueLabel.AutoEllipsis = true;
            this._valueLabel.ForeColor = System.Drawing.Color.FromArgb(25, 43, 67);
            this._valueLabel.Text = "写入值";
            this._valueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._valueLabel.UseMnemonic = false;
            //
            // _editor
            //
            this._editor.Controls.Add(this._input);
            this._editor.Controls.Add(this._boolean);
            this._editor.Location = new System.Drawing.Point(22, 231);
            this._editor.Name = "_editor";
            this._editor.Size = new System.Drawing.Size(496, 60);
            this._editor.TabIndex = 0;
            //
            // _input
            //
            this._input.Location = new System.Drawing.Point(0, 0);
            this._input.Name = "_input";
            this._input.Size = new System.Drawing.Size(496, 60);
            this._input.TabIndex = 0;
            this._input.Dock = System.Windows.Forms.DockStyle.Fill;
            this._input.MaxLength = 0;
            this._input.Multiline = true;
            this._input.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // _boolean
            //
            this._boolean.Items.AddRange(new object[] { "1  (True)", "0  (False)" });
            this._boolean.Location = new System.Drawing.Point(0, 0);
            this._boolean.Name = "_boolean";
            this._boolean.Size = new System.Drawing.Size(496, 27);
            this._boolean.TabIndex = 1;
            this._boolean.Dock = System.Windows.Forms.DockStyle.Top;
            this._boolean.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._boolean.FormattingEnabled = true;
            this._boolean.Visible = false;
            //
            // _hint
            //
            this._hint.Location = new System.Drawing.Point(22, 298);
            this._hint.Name = "_hint";
            this._hint.Size = new System.Drawing.Size(496, 23);
            this._hint.TabIndex = 19;
            this._hint.AutoEllipsis = true;
            this._hint.ForeColor = System.Drawing.Color.FromArgb(83, 105, 132);
            this._hint.Text = "请按点位类型填写。";
            this._hint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._hint.UseMnemonic = false;
            //
            // _notice
            //
            this._notice.Location = new System.Drawing.Point(22, 325);
            this._notice.Name = "_notice";
            this._notice.Size = new System.Drawing.Size(496, 23);
            this._notice.TabIndex = 20;
            this._notice.AutoEllipsis = true;
            this._notice.ForeColor = System.Drawing.Color.FromArgb(164, 82, 10);
            this._notice.Text = "";
            this._notice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._notice.UseMnemonic = false;
            //
            // _confirm
            //
            this._confirm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._confirm.Location = new System.Drawing.Point(413, 370);
            this._confirm.Name = "_confirm";
            this._confirm.Size = new System.Drawing.Size(105, 36);
            this._confirm.TabIndex = 2;
            this._confirm.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._confirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this._confirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._confirm.ForeColor = System.Drawing.Color.White;
            this._confirm.Text = "确认写入";
            this._confirm.UseVisualStyleBackColor = false;
            this._confirm.Click += new System.EventHandler(this.Confirm_Click);
            //
            // _cancel
            //
            this._cancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(211, 221, 234);
            this._cancel.Location = new System.Drawing.Point(319, 370);
            this._cancel.Name = "_cancel";
            this._cancel.Size = new System.Drawing.Size(84, 36);
            this._cancel.TabIndex = 1;
            this._cancel.BackColor = System.Drawing.Color.White;
            this._cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this._cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cancel.ForeColor = System.Drawing.Color.FromArgb(25, 43, 67);
            this._cancel.Text = "取消";
            this._cancel.UseVisualStyleBackColor = false;
            this._cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            //
            // WriteDialog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._cancel;
            this.ClientSize = new System.Drawing.Size(540, 426);
            this.Controls.Add(this._deviceLabel);
            this.Controls.Add(this._target);
            this.Controls.Add(this._typeLabel);
            this.Controls.Add(this._currentLabel);
            this.Controls.Add(this._current);
            this.Controls.Add(this._valueLabel);
            this.Controls.Add(this._editor);
            this.Controls.Add(this._hint);
            this.Controls.Add(this._notice);
            this.Controls.Add(this._confirm);
            this.Controls.Add(this._cancel);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WriteDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "写入点位";
            this._editor.ResumeLayout(false);
            this._editor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _deviceLabel;
        private System.Windows.Forms.TextBox _target;
        private System.Windows.Forms.Label _typeLabel;
        private System.Windows.Forms.Label _currentLabel;
        private System.Windows.Forms.TextBox _current;
        private System.Windows.Forms.Label _valueLabel;
        private System.Windows.Forms.Panel _editor;
        private System.Windows.Forms.TextBox _input;
        private System.Windows.Forms.ComboBox _boolean;
        private System.Windows.Forms.Label _hint;
        private System.Windows.Forms.Label _notice;
        private System.Windows.Forms.Button _confirm;
        private System.Windows.Forms.Button _cancel;
    }
}
