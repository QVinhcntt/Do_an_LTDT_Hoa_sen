namespace LTDT_demo
{
    partial class frmKetQua
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKetQua));
            this.dgvBangBuoc = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangBuoc)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvBangBuoc
            // 
            this.dgvBangBuoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBangBuoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBangBuoc.Location = new System.Drawing.Point(0, 0);
            this.dgvBangBuoc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvBangBuoc.Name = "dgvBangBuoc";
            this.dgvBangBuoc.RowHeadersWidth = 62;
            this.dgvBangBuoc.RowTemplate.Height = 28;
            this.dgvBangBuoc.Size = new System.Drawing.Size(711, 360);
            this.dgvBangBuoc.TabIndex = 0;
            // 
            // frmKetQua
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 360);
            this.Controls.Add(this.dgvBangBuoc);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmKetQua";
            this.Text = "frmKetQua";
            this.Load += new System.EventHandler(this.frmKetQua_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangBuoc)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvBangBuoc;
    }
}