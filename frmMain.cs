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
        List<Dinh> dsDinh = new List<Dinh>();
        List<Canh> dsCanh = new List<Canh>();
        #region taiDuLieu
        private void frmMain_Load(object sender, EventArgs e)
        {
            dgvDSCanh.AutoGenerateColumns = false;
            dgvDSCanh.RowHeadersVisible = false;
            dgvDSCanh.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
            dgvDSCanh.DefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Regular);
            dgvDSCanh.Columns["TramDau"].Width = 97;
            dgvDSCanh.Columns["TramCuoi"].Width = 97;
            dgvDSCanh.Columns["ChiPhi"].Width = 102;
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
            dgvDSCanh.DataSource = dsCanh.Select(c => new { _tramDau = c.dinhDau.tenDinh, _tramCuoi = c.dinhCuoi.tenDinh, _chiPhi = c.trongSo }).ToList();
        }
        void CapNhapCbb()
        {
            cbbDiemNguon.DataSource = dsDinh.Select(d => d.tenDinh).ToArray();
            cbbDiemDich.DataSource = dsDinh.Select(d => d.tenDinh).ToArray();
            cbbDinhDau.DataSource = dsDinh.Select(d => d.tenDinh).ToArray();
            cbbDinhCuoi.DataSource = dsDinh.Select(d => d.tenDinh).ToArray();
            cbbDiemNguon.SelectedIndex = -1;
            cbbDiemDich.SelectedIndex = -1;
            cbbDinhDau.SelectedIndex = -1;
            cbbDinhCuoi.SelectedIndex = -1;
        }
        #endregion
        private void tsmiLuuFile_Click(object sender, EventArgs e)
        {
            
        }
        #region chucNangCauHinh
        private void btnThemDinh_Click(object sender, EventArgs e)
        {
            if (txtBoxTenDinh.Text == "")
            {
                MessageBox.Show("Chưa nhập tên trạm!", "Thông báo", MessageBoxButtons.OK);
                txtBoxTenDinh.Focus();
                return;
            }
            if (dsDinh.Any(d => d.tenDinh == txtBoxTenDinh.Text))
            {
                MessageBox.Show("Tên trạm đã tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBoxTenDinh.Focus();
                return;
            }
            Dinh dinhMoi = new Dinh();
            dinhMoi.tenDinh = txtBoxTenDinh.Text;
            dsDinh.Add(dinhMoi);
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
            Dinh dinhCanXoa = dsDinh.FirstOrDefault(d => d.tenDinh == txtBoxTenDinh.Text);
            if (dinhCanXoa == null)
            {
                MessageBox.Show("Không tồn tại trạm này!", "Lỗi không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBoxTenDinh.Focus();
                return;
            }
            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn xóa trạm {txtBoxTenDinh.Text}?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.No) return;
            dsDinh.Remove(dinhCanXoa);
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
            bool coTonTai = dsDinh.Any(d => d.tenDinh == txtBoxTenDinh.Text);
            if (!coTonTai)
            {
                MessageBox.Show("Không tồn tại trạm này", "Lỗi không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBoxTenDinh.Focus();
                return;
            }
            frmSuaTram frmST = new frmSuaTram(txtBoxTenDinh.Text);
            frmST.StartPosition = FormStartPosition.CenterParent;
            frmST.ShowDialog(this);
            if (frmSuaTram.tenDinhMoi != "")
            {
                Dinh dinhCanSua = dsDinh.SingleOrDefault(d => d.tenDinh == txtBoxTenDinh.Text);
                dinhCanSua.tenDinh = frmSuaTram.tenDinhMoi;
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
            bool canhCoTonTai = dsCanh.Any(c => c.dinhDau.tenDinh == cbbDinhDau.Text && c.dinhCuoi.tenDinh == cbbDinhCuoi.Text);
            if (canhCoTonTai)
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
            Dinh dinh1 = dsDinh.FirstOrDefault(d => d.tenDinh == cbbDinhDau.Text);
            Dinh dinh2 = dsDinh.FirstOrDefault(d => d.tenDinh == cbbDinhCuoi.Text);
            Canh canhMoi = new Canh(dinh1, dinh2, Convert.ToInt32(nUDChiPhi.Value) );
            dsCanh.Add(canhMoi);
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
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa cạnh này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.No) return;
            Canh canhCanXoa = dsCanh.FirstOrDefault(c => c.dinhDau.tenDinh == cbbDinhDau.Text && c.dinhCuoi.tenDinh == cbbDinhCuoi.Text);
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
            Canh canhCanSua = dsCanh.FirstOrDefault(c => c.dinhDau.tenDinh == cbbDinhDau.Text && c.dinhCuoi.tenDinh == cbbDinhCuoi.Text);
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
        #endregion

        #region veDoThi
        void tinhToanToaDoCacTram()
        {
            //Tìm tọa độ tâm và bán kính của pnlDoThi
            int tamX = pnlDoThi.Width / 2;
            int tamY = pnlDoThi.Height / 2;
            int banKinh = Math.Min(tamX, tamY) - 50;
            for (int i = 0; i < soDinh; i++)
            {
                double goc = 2 * Math.PI * i / soDinh;
                int x = tamX + (int)(banKinh * Math.Cos(goc));
                int y = tamY + (int)(banKinh * Math.Sin(goc));
                dsDinh[i].toaDo = new Point(x, y);
            }
        }
        Point toaDoTrenDuongTron(int a, int b, int xM, int yM, int r)
        {
            double d = Math.Sqrt(Math.Pow((xM - a), 2) + Math.Pow((yM - b), 2));
            double x = a + r * ((xM - a) / d);
            double y = b + r * ((yM - b) / d);
            Point ketQua = new Point((int)x, (int)y);
            return ketQua;
        }
        Point toaDoGiuaDuongThang(int x, int y, int x_, int y_)
        {
            int a = (x + x_) / 2;
            int b = (y + y_) / 2;
            Point ketQua = new Point(a, b);
            return ketQua;
        }

        private void pnlDoThi_Paint(object sender, PaintEventArgs e)
        {
            if (soDinh < 1) return;
            else if (cbbDiemNguon.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm phát điện.", "Thông báo", MessageBoxButtons.OK);
                return;
            }
            else if (cbbDiemDich.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm tiêu thụ.", "Thông báo", MessageBoxButtons.OK);
                return;
            }
            string tenTramPD = cbbDiemNguon.Text;
            string tenTramTT = cbbDiemDich.Text;
            Graphics g = e.Graphics;
            Font kieuChu = new Font("Tahoma", 9, FontStyle.Bold);
            int d = 24;
            int r = d / 2;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; //Khử răng cưa
            using (Pen butVe = new Pen(Color.Green, 4))
            {
                butVe.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(3, 3);
                foreach (var canh in dsCanh)
                {
                    Point diemDau = new Point(canh.dinhDau.toaDo.X, canh.dinhDau.toaDo.Y);
                    Point diemGiao = toaDoTrenDuongTron(canh.dinhCuoi.toaDo.X,
                        canh.dinhCuoi.toaDo.Y,
                        canh.dinhDau.toaDo.X,
                        canh.dinhDau.toaDo.Y,
                        r
                        );
                    g.DrawLine(butVe, diemDau, diemGiao);
                }
            }
            //Vẽ các hình tròn (các trạm)
            using (SolidBrush coVe = new SolidBrush(Color.DimGray))
            {
                foreach (var dinh in dsDinh)
                {
                    coVe.Color = Color.DimGray;
                    if (dinh.tenDinh == tenTramPD) coVe.Color = Color.DarkViolet;
                    else if (dinh.tenDinh == tenTramTT) coVe.Color = Color.Goldenrod;
                    g.FillEllipse(coVe, dinh.toaDo.X - r, dinh.toaDo.Y - r, d, d);
                    coVe.Color = Color.White;
                    g.DrawString(dinh.tenDinh, kieuChu, coVe,
                        dinh.toaDo.X - r / 2,
                        dinh.toaDo.Y - r / 2
                        );
                }
            }
            using (SolidBrush coVe = new SolidBrush(Color.Blue))
            {
                int dai = r + 5;
                int rong = dai + 3;
                foreach (var canh in dsCanh)
                {
                    coVe.Color = pnlDoThi.BackColor;
                    Point diemGiua = toaDoGiuaDuongThang(canh.dinhDau.toaDo.X,
                        canh.dinhDau.toaDo.Y,
                        canh.dinhCuoi.toaDo.X,
                        canh.dinhCuoi.toaDo.Y
                        );
                    g.FillRectangle(coVe, diemGiua.X - rong / 2, diemGiua.Y - dai / 2, rong, dai);
                    coVe.Color = Color.Blue;
                    g.DrawString(canh.trongSo.ToString(), kieuChu, coVe,
                        diemGiua.X - rong / 4,
                        diemGiua.Y - dai / 4
                        );
                }
            }
        }
        #endregion

        private void btnTinhDuongDI_Click(object sender, EventArgs e)
        {

        }

        private void btnXoaDuLieu_Click(object sender, EventArgs e)
        {
            if (dsDinh.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu để xóa.", "Thông báo", MessageBoxButtons.OK);
                return;
            }
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa tất cả dữ liệu?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.No) return;
            dsDinh.Clear();
            dsCanh.Clear();
            soDinh = 0;
            CapNhapCbb();
            TaiDuLieuDGV();
            lbSoDinhHienCo.Text = dsDinh.Count.ToString();
            txtBoxTenDinh.Text = "";
            nUDChiPhi.Value = 0;
            pnlDoThi.Invalidate();
            MessageBox.Show("Đã xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtBoxTenDinh.Focus();
        }

        private void btnVeDoThi_Click(object sender, EventArgs e)
        {
            tinhToanToaDoCacTram();
            pnlDoThi.Invalidate();
        }
    }
}
