using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTDT_demo
{
    public partial class frmSuaTram : Form
    {
        public frmSuaTram()
        {
            InitializeComponent();
        }
        string tenDinhCu;
        public static string tenDinhMoi = "";
        public frmSuaTram(string tenCu)
        {
            tenDinhCu = tenCu;
            InitializeComponent();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            tenDinhMoi = txtBoxSuaTram.Text;
            if (tenDinhMoi == "")
            {
                MessageBox.Show("Bạn chưa nhập tên trạm.", "Thông báo", MessageBoxButtons.OK);
                txtBoxSuaTram.Focus();
                return;
            }
            else if (tenDinhMoi == tenDinhCu)
            {
                MessageBox.Show("Tên trạm mới không được trùng với tên trạm cũ!", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBoxSuaTram.Focus();
                return;
            }
            this.Close();
        }
    }
}
