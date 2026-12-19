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
            this.dgvBangBuoc = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangBuoc)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvBangBuoc
            // 
            this.dgvBangBuoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBangBuoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBangBuoc.Location = new System.Drawing.Point(0, 0);
            this.dgvBangBuoc.Name = "dgvBangBuoc";
            this.dgvBangBuoc.RowHeadersWidth = 62;
            this.dgvBangBuoc.RowTemplate.Height = 28;
            this.dgvBangBuoc.Size = new System.Drawing.Size(800, 450);
            this.dgvBangBuoc.TabIndex = 0;
            // 
            // frmKetQua
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvBangBuoc);
            this.Name = "frmKetQua";
            this.Text = "frmKetQua";
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangBuoc)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvBangBuoc;
    }
}