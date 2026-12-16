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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        int soDinh;
        string diemNguon, diemDich;
        string dinhDau, dinhCuoi;
        int chiPhi;
        List<string> dsDinh = new List<string>();
        List<Canh> dsCanh = new List<Canh>();
        private void frmMain_Load(object sender, EventArgs e)
        {
            dgvDSCanh.AutoGenerateColumns = false;
            dgvDSCanh.RowHeadersVisible = false;
            dgvDSCanh.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
            dgvDSCanh.DefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Regular);
            dgvDSCanh.Columns["TramDau"].Width = 97;
            dgvDSCanh.Columns["TramCuoi"].Width = 97;
            dgvDSCanh.Columns["_ChiPhi"].Width = 102;
            dgvDSCanh.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDSCanh.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cbbDiemNguon.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbDiemDich.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbDinhDau.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbDinhCuoi.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        void TaiDuLieuDGV()
        {
            dgvDSCanh.DataSource = null;
            dgvDSCanh.DataSource = dsCanh;
        }
        void CapNhapCbb()
        {
            cbbDiemNguon.DataSource = dsDinh.ToArray();
            cbbDiemDich.DataSource = dsDinh.ToArray();
            cbbDinhDau.DataSource = dsDinh.ToArray();
            cbbDinhCuoi.DataSource = dsDinh.ToArray();
            cbbDiemNguon.SelectedIndex = -1;
            cbbDiemDich.SelectedIndex = -1;
            cbbDinhDau.SelectedIndex = -1;
            cbbDinhCuoi.SelectedIndex = -1;
        }
        bool dinhCoTonTai(string tenDinh)
        {
            for (int i = 0; i < dsDinh.Count; i++)
            {
                if (tenDinh == dsDinh[i]) return true;
            }
            return false;
        }
        bool canhCoTonTai(string _dinhDau, string _dinhCuoi)
        {
            Canh xetCanh = dsCanh.FirstOrDefault(c => c.dinhDau == _dinhDau && c.dinhCuoi == _dinhCuoi);
            if (xetCanh == null) return false;
            return true;
        }
        private void tsmiLuuFile_Click(object sender, EventArgs e)
        {
            
        }
        private void btnThemDinh_Click(object sender, EventArgs e)
        {
            if (txtBoxTenDinh.Text == "")
            {
                MessageBox.Show("Chưa nhập tên trạm!", "Thông báo", MessageBoxButtons.OK);
                txtBoxTenDinh.Focus();
                return;
            }
            if (dinhCoTonTai(txtBoxTenDinh.Text))
            {
                MessageBox.Show("Tên trạm đã tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBoxTenDinh.Focus();
                return;
            }
            dsDinh.Add(txtBoxTenDinh.Text);
            soDinh++;
            lbSoDinhHienCo.Text = soDinh.ToString();
            CapNhapCbb();
            MessageBox.Show("Thêm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnXoaDinh_Click(object sender, EventArgs e)
        {
            if (txtBoxTenDinh.Text == "")
            {
                MessageBox.Show("Chưa nhập tên trạm!", "Thông báo", MessageBoxButtons.OK);
                txtBoxTenDinh.Focus();
                return;
            }
            if (!dinhCoTonTai(txtBoxTenDinh.Text))
            {
                MessageBox.Show("Tên trạm không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBoxTenDinh.Focus();
                return;
            }
            dsDinh.Remove(txtBoxTenDinh.Text);
            soDinh--;
            lbSoDinhHienCo.Text = soDinh.ToString();
            CapNhapCbb();
            txtBoxTenDinh.Text = "";
            MessageBox.Show("Đã xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnSuaDinh_Click(object sender, EventArgs e)
        {
            if (txtBoxTenDinh.Text == "")
            {
                MessageBox.Show("Chưa nhập tên trạm!", "Thông báo", MessageBoxButtons.OK);
                txtBoxTenDinh.Focus();
                return;
            }
            else if (!dinhCoTonTai(txtBoxTenDinh.Text))
            {
                MessageBox.Show("Trạm này không tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBoxTenDinh.Focus();
                return;
            }
            frmSuaTram frmST = new frmSuaTram(txtBoxTenDinh.Text);
            frmST.StartPosition = FormStartPosition.CenterParent;
            frmST.ShowDialog(this);
            if (frmSuaTram.tenDinhMoi != "")
            {
                for (int i = 0; i < dsDinh.Count; i++)
                {
                    if (txtBoxTenDinh.Text == dsDinh[i])
                    {
                        dsDinh[i] = frmSuaTram.tenDinhMoi;
                        break;
                    }
                }
                txtBoxTenDinh.Text = frmSuaTram.tenDinhMoi;
                MessageBox.Show("Sửa trạm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CapNhapCbb();
            }
        }
        private void btnThemCanh_Click(object sender, EventArgs e)
        {
            if (cbbDinhDau.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm đầu!", "Thông báo", MessageBoxButtons.OK);
                cbbDinhDau.Focus();
                return;
            }
            else if (cbbDinhCuoi.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm cuối!", "Thông báo", MessageBoxButtons.OK);
                cbbDinhCuoi.Focus();
                return;
            }
            else if (cbbDinhDau.Text == cbbDinhCuoi.Text)
            {
                MessageBox.Show("Đường dây không hợp lệ ở góc độ đồ thị lưới điện.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbDinhDau.Focus();
                return;
            }
            else if (canhCoTonTai(cbbDinhDau.Text, cbbDinhCuoi.Text))
            {
                MessageBox.Show("Chương trình chỉ cho phép tối đa 1 đường dây cụ thể tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbbDinhDau.Focus();
                return;
            }
            else if (nUDChiPhi.Value < 1)
            {
                MessageBox.Show("Chưa nhập chi phí xây dựng đường dây!", "Thông báo", MessageBoxButtons.OK);
                nUDChiPhi.Focus();
                return;
            }
            dsCanh.Add(new Canh { dinhDau = cbbDinhDau.Text, dinhCuoi = cbbDinhCuoi.Text, trongSo = Convert.ToInt32(nUDChiPhi.Value)});
            TaiDuLieuDGV();
            MessageBox.Show("Thêm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnXoaCanh_Click(object sender, EventArgs e)
        {
            if (cbbDinhDau.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm đầu!", "Thông báo", MessageBoxButtons.OK);
                cbbDinhDau.Focus();
                return;
            }
            else if (cbbDinhCuoi.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm cuối!", "Thông báo", MessageBoxButtons.OK);
                cbbDinhCuoi.Focus();
                return;
            }
            Canh canhCanXoa = dsCanh.FirstOrDefault(c => c.dinhDau == cbbDinhDau.Text && c.dinhCuoi == cbbDinhCuoi.Text);
            if (canhCanXoa == null)
            {
                MessageBox.Show("Không tồn tại đường dây này.", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbbDinhDau.Focus();
                return;
            }
            dsCanh.Remove(canhCanXoa);
            TaiDuLieuDGV();
            MessageBox.Show("Xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnSuaCanh_Click(object sender, EventArgs e)
        {
            if (cbbDinhDau.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm đầu!", "Thông báo", MessageBoxButtons.OK);
                cbbDinhDau.Focus();
                return;
            }
            else if (cbbDinhCuoi.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm cuối!", "Thông báo", MessageBoxButtons.OK);
                cbbDinhCuoi.Focus();
                return;
            }
            else if (nUDChiPhi.Value < 1)
            {
                MessageBox.Show("Chưa nhập chi phí xây dựng đường dây!", "Thông báo", MessageBoxButtons.OK);
                nUDChiPhi.Focus();
                return;
            }
            Canh canhCanSua = dsCanh.FirstOrDefault(c => c.dinhDau == cbbDinhDau.Text && c.dinhCuoi == cbbDinhCuoi.Text);
            if (canhCanSua == null)
            {
                MessageBox.Show("Không tồn tại đường dây này.", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbbDinhDau.Focus();
                return;
            }
            if (canhCanSua.trongSo == Convert.ToInt32(nUDChiPhi.Value))
            {
                MessageBox.Show("Không có dữ liệu mới để thay đổi.", "Thông báo", MessageBoxButtons.OK);
                nUDChiPhi.Focus();
                return;
            }
            canhCanSua.trongSo = Convert.ToInt32(nUDChiPhi.Value);
            TaiDuLieuDGV();
            MessageBox.Show("Sửa thông tin thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
