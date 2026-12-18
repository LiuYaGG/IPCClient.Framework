namespace IPCClient
{
    partial class DriverSettingsDialog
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
            this._driverName = new System.Windows.Forms.Label();
            this._scroll = new System.Windows.Forms.Panel();
            this._parameters = new System.Windows.Forms.TableLayoutPanel();
            this._parameterCaption = new System.Windows.Forms.Label();
            this._valueCaption = new System.Windows.Forms.Label();
            this._footer = new System.Windows.Forms.Panel();
            this._requiredHint = new System.Windows.Forms.Label();
            this._cancelButton = new System.Windows.Forms.Button();
            this._saveButton = new System.Windows.Forms.Button();
            this._scroll.SuspendLayout();
            this._parameters.SuspendLayout();
            this._footer.SuspendLayout();
            this.SuspendLayout();
            //
            // _driverName
            //
            this._driverName.AutoEllipsis = true;
            this._driverName.BackColor = System.Drawing.Color.FromArgb(20, 39, 65);
            this._driverName.Dock = System.Windows.Forms.DockStyle.Top;
            this._driverName.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            this._driverName.ForeColor = System.Drawing.Color.White;
            this._driverName.Location = new System.Drawing.Point(0, 0);
            this._driverName.Name = "_driverName";
            this._driverName.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this._driverName.Size = new System.Drawing.Size(600, 48);
            this._driverName.TabIndex = 0;
            this._driverName.Text = "设备协议";
            this._driverName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._driverName.UseMnemonic = false;
            //
            // _scroll
            //
            this._scroll.AutoScroll = true;
            this._scroll.Controls.Add(this._parameters);
            this._scroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scroll.Location = new System.Drawing.Point(0, 48);
            this._scroll.Name = "_scroll";
            this._scroll.Size = new System.Drawing.Size(600, 457);
            this._scroll.TabIndex = 1;
            //
            // _parameters
            //
            this._parameters.AutoSize = true;
            this._parameters.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._parameters.ColumnCount = 2;
            this._parameters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39F));
            this._parameters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61F));
            this._parameters.Controls.Add(this._parameterCaption, 0, 0);
            this._parameters.Controls.Add(this._valueCaption, 1, 0);
            this._parameters.Dock = System.Windows.Forms.DockStyle.Top;
            this._parameters.Location = new System.Drawing.Point(0, 0);
            this._parameters.Name = "_parameters";
            this._parameters.Padding = new System.Windows.Forms.Padding(20, 14, 20, 16);
            this._parameters.RowCount = 1;
            this._parameters.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._parameters.Size = new System.Drawing.Size(600, 50);
            this._parameters.TabIndex = 0;
            //
            // _parameterCaption
            //
            this._parameterCaption.AutoSize = true;
            this._parameterCaption.ForeColor = System.Drawing.Color.FromArgb(83, 105, 132);
            this._parameterCaption.Location = new System.Drawing.Point(20, 14);
            this._parameterCaption.Margin = new System.Windows.Forms.Padding(0);
            this._parameterCaption.Name = "_parameterCaption";
            this._parameterCaption.Size = new System.Drawing.Size(65, 20);
            this._parameterCaption.TabIndex = 0;
            this._parameterCaption.Text = "参数名称";
            //
            // _valueCaption
            //
            this._valueCaption.AutoSize = true;
            this._valueCaption.ForeColor = System.Drawing.Color.FromArgb(83, 105, 132);
            this._valueCaption.Location = new System.Drawing.Point(238, 14);
            this._valueCaption.Margin = new System.Windows.Forms.Padding(0);
            this._valueCaption.Name = "_valueCaption";
            this._valueCaption.Size = new System.Drawing.Size(51, 20);
            this._valueCaption.TabIndex = 1;
            this._valueCaption.Text = "参数值";
            //
            // _footer
            //
            this._footer.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this._footer.Controls.Add(this._requiredHint);
            this._footer.Controls.Add(this._cancelButton);
            this._footer.Controls.Add(this._saveButton);
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footer.Location = new System.Drawing.Point(0, 505);
            this._footer.Name = "_footer";
            this._footer.Size = new System.Drawing.Size(600, 55);
            this._footer.TabIndex = 2;
            //
            // _requiredHint
            //
            this._requiredHint.AutoSize = true;
            this._requiredHint.ForeColor = System.Drawing.Color.FromArgb(83, 105, 132);
            this._requiredHint.Location = new System.Drawing.Point(20, 17);
            this._requiredHint.Name = "_requiredHint";
            this._requiredHint.Size = new System.Drawing.Size(82, 20);
            this._requiredHint.TabIndex = 0;
            this._requiredHint.Text = "* 为必填项";
            //
            // _cancelButton
            //
            this._cancelButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this._cancelButton.BackColor = System.Drawing.Color.White;
            this._cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._cancelButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this._cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cancelButton.Location = new System.Drawing.Point(386, 10);
            this._cancelButton.Name = "_cancelButton";
            this._cancelButton.Size = new System.Drawing.Size(92, 35);
            this._cancelButton.TabIndex = 2;
            this._cancelButton.Text = "取消";
            this._cancelButton.UseVisualStyleBackColor = false;
            //
            // _saveButton
            //
            this._saveButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this._saveButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._saveButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._saveButton.ForeColor = System.Drawing.Color.White;
            this._saveButton.Location = new System.Drawing.Point(488, 10);
            this._saveButton.Name = "_saveButton";
            this._saveButton.Size = new System.Drawing.Size(92, 35);
            this._saveButton.TabIndex = 1;
            this._saveButton.Text = "确定";
            this._saveButton.UseVisualStyleBackColor = false;
            this._saveButton.Click += new System.EventHandler(this.SaveButton_Click);
            //
            // DriverSettingsDialog
            //
            this.AcceptButton = this._saveButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._cancelButton;
            this.ClientSize = new System.Drawing.Size(600, 560);
            this.Controls.Add(this._scroll);
            this.Controls.Add(this._footer);
            this.Controls.Add(this._driverName);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(420, 240);
            this.Name = "DriverSettingsDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "协议参数";
            this._scroll.ResumeLayout(false);
            this._scroll.PerformLayout();
            this._parameters.ResumeLayout(false);
            this._parameters.PerformLayout();
            this._footer.ResumeLayout(false);
            this._footer.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label _driverName;
        private System.Windows.Forms.Panel _scroll;
        private System.Windows.Forms.TableLayoutPanel _parameters;
        private System.Windows.Forms.Label _parameterCaption;
        private System.Windows.Forms.Label _valueCaption;
        private System.Windows.Forms.Panel _footer;
        private System.Windows.Forms.Label _requiredHint;
        private System.Windows.Forms.Button _cancelButton;
        private System.Windows.Forms.Button _saveButton;
    }
}
