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

        private void pnlDoThi_Paint(object sender, PaintEventArgs e)
        {
            int duongKinhDinh = 24;
            if (soDinh < 1) return;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; //Khử răng cưa
            //Vẽ các hình tròn (các trạm)
            using (Pen pen = new Pen(Color.CadetBlue, 2))
            {
                for (int i = 0; i < soDinh; i++)
                {
                    e.Graphics.DrawEllipse(pen, dsDinh[i].toaDo.X, dsDinh[i].toaDo.Y, duongKinhDinh, duongKinhDinh);
                    e.Graphics.FillEllipse(Brushes.CadetBlue, dsDinh[i].toaDo.X, dsDinh[i].toaDo.Y, duongKinhDinh, duongKinhDinh);
                }
            }

            //Vẽ các đường thẳng
            //Vì toaDo.X, toaDo.Y là vị trí góc trên bên trái của hình chữ nhật, duongKinhDinh là chiều dài và chiều rộng của HCN
            //Cho nên tâm thực sự của các đỉnh là toaDo.X + banKinhDinh và toaDo.Y + banKinhDinh
            //DrawLine không vẽ dựa vào tọa độ góc trên bên trái như DrawEllipse mà nối thẳng vào đúng tọa độ (x, y)
            //Trong đồ họa máy tính, trục X bình thường, trục Y hướng thẳng xuống dưới
            using (Pen pen = new Pen(Color.LimeGreen, 3))
            {
                pen.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(5, 5); //Thêm mũi tên vào cuối mỗi khi vẽ một đường thẳng
                float banKinhDinh = duongKinhDinh / 2f;
                Brush toNenPnl = new SolidBrush(Color.FromArgb(255, 192, 128));
                foreach (var canh in dsCanh)
                {
                    float tamXdd = canh.dinhDau.toaDo.X + banKinhDinh;
                    float tamYdd = canh.dinhDau.toaDo.Y + banKinhDinh;
                    float tamXdc = canh.dinhCuoi.toaDo.X + banKinhDinh;
                    float tamYdc = canh.dinhCuoi.toaDo.Y + banKinhDinh;

                    float qDNgang = tamXdc - tamXdd;
                    float qDDoc = tamYdc - tamYdd;
                    double kCHaiTam = Math.Sqrt(qDNgang * qDNgang + qDDoc * qDDoc);
                    Point p1 = new Point((int)Math.Round(tamXdd + (qDNgang / kCHaiTam) * banKinhDinh), (int)Math.Round(tamYdd + (qDDoc / kCHaiTam) * banKinhDinh));
                    Point p2 = new Point((int)Math.Round(tamXdc - (qDNgang / kCHaiTam) * banKinhDinh), (int)Math.Round(tamYdc - (qDDoc / kCHaiTam) * banKinhDinh));
                    e.Graphics.DrawLine(pen, p1, p2);

                    //Viết số lên các cạnh
                    float tamXDT = (p1.X + p2.X) / 2f;
                    float tamYDT = (p1.Y + p2.Y) / 2f;
                    SizeF coChu = e.Graphics.MeasureString(canh.trongSo.ToString(), new Font("Tahoma", 9, FontStyle.Bold));
                    RectangleF khungChu = new RectangleF(tamXDT - coChu.Width / 2f, tamYDT - coChu.Height / 2f, coChu.Width, coChu.Height);

                    e.Graphics.FillRectangle(toNenPnl, khungChu);
                    e.Graphics.DrawString(canh.trongSo.ToString(), new Font("Tahoma", 9, FontStyle.Bold), Brushes.LimeGreen, khungChu.Location);

                    //Viết tên trạm vào giữa hình tròn
                    e.Graphics.DrawString(canh.dinhDau.tenDinh, pnlDoThi.Font, Brushes.White, tamXdd - banKinhDinh, tamYdd - banKinhDinh);
                    e.Graphics.DrawString(canh.dinhCuoi.tenDinh, pnlDoThi.Font, Brushes.White, tamXdc - banKinhDinh, tamYdc - banKinhDinh);
                }
            }
        }

        private void btnTinhDuongDI_Click(object sender, EventArgs e)
        {

        }

        private void btnXoaDuLieu_Click(object sender, EventArgs e)
        {

        }

        private void btnVeDoThi_Click(object sender, EventArgs e)
        {
            tinhToanToaDoCacTram();
            pnlDoThi.Invalidate();
        }
    }
}
