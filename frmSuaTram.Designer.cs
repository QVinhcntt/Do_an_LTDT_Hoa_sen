
namespace LTDT_demo
{
    partial class frmSuaTram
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSuaTram));
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.lbSuaTram = new System.Windows.Forms.Label();
            this.txtBoxSuaTram = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnXacNhan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(98, 105);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(95, 33);
            this.btnXacNhan.TabIndex = 0;
            this.btnXacNhan.Text = "Xác nhận";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // lbSuaTram
            // 
            this.lbSuaTram.AutoSize = true;
            this.lbSuaTram.Location = new System.Drawing.Point(41, 47);
            this.lbSuaTram.Name = "lbSuaTram";
            this.lbSuaTram.Size = new System.Drawing.Size(98, 18);
            this.lbSuaTram.TabIndex = 1;
            this.lbSuaTram.Text = "Tên trạm mới";
            // 
            // txtBoxSuaTram
            // 
            this.txtBoxSuaTram.Location = new System.Drawing.Point(155, 44);
            this.txtBoxSuaTram.Name = "txtBoxSuaTram";
            this.txtBoxSuaTram.Size = new System.Drawing.Size(100, 26);
            this.txtBoxSuaTram.TabIndex = 2;
            // 
            // frmSuaTram
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(299, 154);
            this.Controls.Add(this.txtBoxSuaTram);
            this.Controls.Add(this.lbSuaTram);
            this.Controls.Add(this.btnXacNhan);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSuaTram";
            this.Text = "Sửa trạm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Label lbSuaTram;
        private System.Windows.Forms.TextBox txtBoxSuaTram;
    }
}