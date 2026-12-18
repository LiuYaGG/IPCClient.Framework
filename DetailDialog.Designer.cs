namespace IPCClient
{
    partial class DetailDialog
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
            this._body = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            //
            // _body
            //
            this._body.BackColor = System.Drawing.Color.White;
            this._body.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._body.Dock = System.Windows.Forms.DockStyle.Fill;
            this._body.Location = new System.Drawing.Point(16, 16);
            this._body.Multiline = true;
            this._body.Name = "_body";
            this._body.ReadOnly = true;
            this._body.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._body.Size = new System.Drawing.Size(588, 288);
            this._body.TabIndex = 0;
            //
            // DetailDialog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(620, 320);
            this.Controls.Add(this._body);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.Name = "DetailDialog";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "详情";
            this.Shown += new System.EventHandler(this.DetailDialog_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DetailDialog_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox _body;
    }
}
