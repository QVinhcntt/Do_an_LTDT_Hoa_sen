using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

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
        List<BuocFordBellman> lichSu = new List<BuocFordBellman>();
        bool suThayDoi = false;
        string filePath = "";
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
        private void dgvDSCanh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int idRow = e.RowIndex;
            int idColumn = e.ColumnIndex;
            if (idRow == -1) return;
            hienThiDuLieuDong(idRow, idColumn);
        }
        void hienThiDuLieuDong(int idRow, int idColumn)
        {
            if (idColumn != 2) txtBoxTenDinh.Text = dgvDSCanh.Rows[idRow].Cells[idColumn].Value.ToString();
            cbbDinhDau.Text = dgvDSCanh.Rows[idRow].Cells[0].Value.ToString();
            cbbDinhCuoi.Text = dgvDSCanh.Rows[idRow].Cells[1].Value.ToString();
            nUDChiPhi.Value = Convert.ToDecimal(dgvDSCanh.Rows[idRow].Cells[2].Value);
        }
        void capNhatTenForm()
        {
            string tieuDe = Path.GetFileNameWithoutExtension(filePath);
            if (suThayDoi)
            {
                if (filePath == "") this.Text = "*Untitled";
                else this.Text = "*" + tieuDe;
            }
            else
            {
                if (filePath == "") this.Text = "Untitled";
                else this.Text = tieuDe;
            }
        }
        private void cbbDiemNguon_SelectedIndexChanged(object sender, EventArgs e)
        {
            suThayDoi = true;
            capNhatTenForm();
        }
        private void cbbDiemDich_SelectedIndexChanged(object sender, EventArgs e)
        {
            suThayDoi = true;
            capNhatTenForm();
        }
        #endregion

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
            dinhMoi.tenDinh = txtBoxTenDinh.Text.Trim();
            dsDinh.Add(dinhMoi);
            soDinh++;
            lbSoDinhHienCo.Text = soDinh.ToString();
            CapNhapCbb();
            suThayDoi = true;
            capNhatTenForm();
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
            dsCanh.RemoveAll(c => c.dinhDau.tenDinh == dinhCanXoa.tenDinh || c.dinhCuoi.tenDinh == dinhCanXoa.tenDinh);
            soDinh--;
            lbSoDinhHienCo.Text = soDinh.ToString();
            CapNhapCbb();
            TaiDuLieuDGV();
            txtBoxTenDinh.Text = "";
            suThayDoi = true;
            capNhatTenForm();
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
                TaiDuLieuDGV();
                suThayDoi = true;
                capNhatTenForm();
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
            Dinh dinh1 = dsDinh.FirstOrDefault(d => d.tenDinh == cbbDinhDau.Text);
            Dinh dinh2 = dsDinh.FirstOrDefault(d => d.tenDinh == cbbDinhCuoi.Text);
            Canh canhMoi = new Canh(dinh1, dinh2, nUDChiPhi.Value);
            dsCanh.Add(canhMoi);
            TaiDuLieuDGV();
            suThayDoi = true;
            capNhatTenForm();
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
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa dây này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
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
            suThayDoi = true;
            capNhatTenForm();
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
            Canh canhCanSua = dsCanh.FirstOrDefault(c => c.dinhDau.tenDinh == cbbDinhDau.Text && c.dinhCuoi.tenDinh == cbbDinhCuoi.Text);
            if (canhCanSua == null)
            {
                MessageBox.Show("Không tồn tại đường dây này.", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbbDinhDau.Focus();
                return;
            }
            if (canhCanSua.trongSo == nUDChiPhi.Value)
            {
                MessageBox.Show("Không có dữ liệu mới để thay đổi.", "Thông báo", MessageBoxButtons.OK);
                nUDChiPhi.Focus();
                return;
            }
            canhCanSua.trongSo = nUDChiPhi.Value;
            TaiDuLieuDGV();
            suThayDoi = true;
            capNhatTenForm();
            MessageBox.Show("Sửa thông tin thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion

        #region veDoThi
        void tinhToanToaDoCacTram()
        {
            // Tìm tọa độ tâm và bán kính của pnlDoThi
            int tamX = pnlDoThi.Width / 2;
            int tamY = pnlDoThi.Height / 2;
            int banKinh = Math.Max(20, Math.Min(tamX, tamY) - 50);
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
            double dx = xM - a;
            double dy = yM - b;
            double d = Math.Sqrt(dx * dx + dy * dy);
            if (d < 1e-6) return new Point(a, b);
            double x = a + r * (dx / d);
            double y = b + r * (dy / d);
            if (double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(y) || double.IsInfinity(y))
                return new Point(a, b);
            x = Math.Max(-100000, Math.Min(100000, x));
            y = Math.Max(-100000, Math.Min(100000, y));
            return new Point((int)x, (int)y);
        }
        Point toaDoGiuaDuongThang(int x, int y, int x_, int y_)
        {
            int a = (x + x_) / 2;
            int b = (y + y_) / 2;
            return new Point(a, b);
        }

        private void pnlDoThi_Paint(object sender, PaintEventArgs e)
        {
            if (soDinh < 1 || dsDinh == null || dsDinh.Count == 0) return;
            if (cbbDiemNguon.SelectedIndex == -1 || cbbDiemDich.SelectedIndex == -1) return;

            string tenTramPD = cbbDiemNguon.Text;
            string tenTramTT = cbbDiemDich.Text;
            Graphics g = e.Graphics;
            int d = 24;
            int r = d / 2;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Font kieuChu = new Font("Tahoma", 9, FontStyle.Bold))
            {
                using (Pen butVe = new Pen(Color.Green, 3))
                {
                    try
                    {
                        butVe.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(3, 3);
                    }
                    catch
                    {
                        butVe.CustomEndCap = null;
                    }

                    if (dsCanh != null)
                    {
                        foreach (var canh in dsCanh)
                        {
                            if (canh?.dinhDau == null || canh?.dinhCuoi == null) continue;

                            Point diemDau = canh.dinhDau.toaDo;
                            Point diemCuoi = canh.dinhCuoi.toaDo;
                            double khoangCach = Math.Sqrt(
                                Math.Pow(diemCuoi.X - diemDau.X, 2) +
                                Math.Pow(diemCuoi.Y - diemDau.Y, 2)
                            );
                            if (khoangCach <= r + 2) continue;

                            Point diemGiao = toaDoTrenDuongTron(
                                diemCuoi.X, diemCuoi.Y,
                                diemDau.X, diemDau.Y,
                                r
                            );

                            try
                            {
                                g.DrawLine(butVe, diemDau, diemGiao);
                            }
                            catch (OverflowException)
                            {
                                // Bỏ qua nét lỗi tọa độ để không văng app
                            }
                            catch (ArgumentException)
                            {
                                var capCu = butVe.CustomEndCap;
                                butVe.CustomEndCap = null;
                                try { g.DrawLine(butVe, diemDau, diemGiao); }
                                catch { }
                                butVe.CustomEndCap = capCu;
                            }
                        }
                    }
                }

                // Vẽ các hình tròn (các trạm)
                using (SolidBrush coVe = new SolidBrush(Color.DimGray))
                {
                    foreach (var dinh in dsDinh)
                    {
                        if (dinh == null) continue;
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

                // Vẽ nhãn trọng số
                using (SolidBrush coVe = new SolidBrush(Color.Blue))
                {
                    int dai = r + 5;
                    int rong = dai + 3;
                    if (dsCanh != null)
                    {
                        foreach (var canh in dsCanh)
                        {
                            if (canh?.dinhDau == null || canh?.dinhCuoi == null) continue;
                            Point diemGiua = toaDoGiuaDuongThang(
                                canh.dinhDau.toaDo.X, canh.dinhDau.toaDo.Y,
                                canh.dinhCuoi.toaDo.X, canh.dinhCuoi.toaDo.Y
                            );
                            coVe.Color = pnlDoThi.BackColor;
                            g.FillRectangle(coVe, diemGiua.X - rong / 2, diemGiua.Y - dai / 2, rong, dai);
                            coVe.Color = Color.Blue;
                            g.DrawString(canh.trongSo.ToString(), kieuChu, coVe,
                                diemGiua.X - rong / 4,
                                diemGiua.Y - dai / 4
                            );
                        }
                    }
                }
            }
        }
        #endregion

        #region chucNangChinh
        private void btnTinhDuongDI_Click(object sender, EventArgs e)
        {
            if (cbbDiemNguon.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm phát điện.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbDiemNguon.Focus();
                return;
            }

            if (cbbDiemDich.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm tiêu thụ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbDiemDich.Focus();
                return;
            }

            string nguon = cbbDiemNguon.Text;
            string dich = cbbDiemDich.Text;

            var kq = FordBellmanSolver.TinhDuongDiNganNhat(dsDinh, dsCanh, nguon);
            lichSu = kq.LichSu;

            if (kq.CoChuTrinhAm)
            {
                MessageBox.Show(kq.ThongBao, "Cảnh báo chu trình âm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var duongDi = kq.LayDuongDi(nguon, dich);
            if (duongDi.Count == 0)
            {
                MessageBox.Show($"Không tìm thấy đường đi từ {nguon} đến {dich}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal tongChiPhi = kq.ChiPhi[dich];
            string loTrinh = string.Join(" -> ", duongDi);

            MessageBox.Show(
                $"Lộ trình tối ưu: {loTrinh}\nTổng chi phí: {tongChiPhi}",
                "Kết quả Ford-Bellman",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtBoxDuongDi.Text = loTrinh;
            txtBoxTongChiPhi.Text = tongChiPhi.ToString();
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
            lichSu.Clear();
            soDinh = 0;
            CapNhapCbb();
            TaiDuLieuDGV();
            lbSoDinhHienCo.Text = dsDinh.Count.ToString();
            txtBoxTenDinh.Text = "";
            nUDChiPhi.Value = 0;
            pnlDoThi.Invalidate();
            suThayDoi = true;
            capNhatTenForm();
            MessageBox.Show("Đã xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtBoxTenDinh.Focus();
        }
        private void btnVeDoThi_Click(object sender, EventArgs e)
        {
            if (cbbDiemNguon.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm phát điện.", "Thông báo", MessageBoxButtons.OK);
                return;
            }
            if (cbbDiemDich.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn trạm tiêu thụ.", "Thông báo", MessageBoxButtons.OK);
                return;
            }
            tinhToanToaDoCacTram();
            pnlDoThi.Invalidate();
        }
        #endregion

        #region chucNangThanhCongCu
        void ghiDeDuLieuFile(string duongDan)
        {
            /*Quy tắc lưu file:
             * Dòng đầu gồm 4 thông số: n đỉnh, m cạnh, điểm nguồn (tùy chọn), điểm đích (tùy chọn)
             * Dòng thứ hai: dãy tên đỉnh
             * m dòng tiếp theo, mỗi dòng gồm 3 thông tin (đỉnh đầu, đỉnh cuối, trọng số)
             * Các thông số cách nhau bởi dấu |
             */
            var sbDinh = new System.Text.StringBuilder();
            foreach (var dinh in dsDinh)
            {
                sbDinh.Append(dinh.tenDinh).Append("|");
            }
            string chuoiDinh = sbDinh.ToString();

            var sbCanh = new System.Text.StringBuilder();
            foreach (var canh in dsCanh)
            {
                sbCanh.Append(canh.dinhDau.tenDinh).Append("|").Append(canh.dinhCuoi.tenDinh).Append("|").Append(canh.trongSo.ToString(CultureInfo.InvariantCulture)).Append("\n");
            }
            string chuoiCanh = sbCanh.ToString();
            string chuoiCanLuu = dsDinh.Count().ToString() + "|" +
                dsCanh.Count().ToString() + "|" +
                cbbDiemNguon.Text + "|" +
                cbbDiemDich.Text + "\n" +
                chuoiDinh + "\n" +
                chuoiCanh;
            File.WriteAllText(duongDan, chuoiCanLuu);
        }
        private void tsmiLuuFile_Click(object sender, EventArgs e)
        {
            if (filePath == "")
            {
                tsmiLuuNhu_Click(sender, e);
                return;
            }
            ghiDeDuLieuFile(filePath);
            suThayDoi = false;
            capNhatTenForm();
        }
        private void tsmiLuuNhu_Click(object sender, EventArgs e)
        {
            if (dsDinh.Count == 0) return;
            

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Chọn nơi lưu file";
                sfd.Filter = "Tệp văn bản (*.txt)|*.txt";
                sfd.FileName = this.Text;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ghiDeDuLieuFile(sfd.FileName);
                    filePath = sfd.FileName;
                    suThayDoi = false;
                    capNhatTenForm();
                }
            }
        }
        private void tsmiTaoFileMoi_Click(object sender, EventArgs e)
        {
            if (dsDinh.Count == 0) return;
            if (suThayDoi)
            {
                DialogResult dr = MessageBox.Show("Bạn có chắc muốn tạo mới? Những thay đổi chưa lưu sẽ bị mất", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.No) return;
            }
            dsDinh.Clear();
            dsCanh.Clear();
            lichSu.Clear();
            soDinh = 0;
            CapNhapCbb();
            TaiDuLieuDGV();
            lbSoDinhHienCo.Text = dsDinh.Count.ToString();
            txtBoxTenDinh.Text = "";
            txtBoxDuongDi.Text = "";
            txtBoxTongChiPhi.Text = "";
            nUDChiPhi.Value = 0;
            pnlDoThi.Invalidate();
            filePath = "";
            suThayDoi = false;
            capNhatTenForm();
        }
        private struct DuLieuFileDoThi
        {
            public int SoDinh;
            public int SoCanh;
            public string Nguon;
            public string Dich;
            public List<string> TenDinh;
            public List<(string Dau, string Cuoi, decimal TrongSo)> Canh;
        }

        private void tsmiMoFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file muốn mở";
                ofd.Filter = "Tệp văn bản (*.txt)|*.txt";

                if (ofd.ShowDialog() != DialogResult.OK) return;

                if (!DocVaKiemTraFileDoThi(ofd.FileName, out DuLieuFileDoThi duLieu, out string loi))
                {
                    MessageBox.Show(loi, "Lỗi đọc file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                dsDinh.Clear();
                dsCanh.Clear();
                lichSu.Clear();

                soDinh = duLieu.SoDinh;
                foreach (string ten in duLieu.TenDinh)
                {
                    dsDinh.Add(new Dinh { tenDinh = ten });
                }

                foreach (var c in duLieu.Canh)
                {
                    Dinh dinh1 = dsDinh.FirstOrDefault(d => d.tenDinh == c.Dau);
                    Dinh dinh2 = dsDinh.FirstOrDefault(d => d.tenDinh == c.Cuoi);
                    dsCanh.Add(new Canh(dinh1, dinh2, c.TrongSo));
                }

                txtBoxTenDinh.Text = "";
                nUDChiPhi.Value = 0;
                txtBoxDuongDi.Text = "";
                txtBoxTongChiPhi.Text = "";
                lbSoDinhHienCo.Text = soDinh.ToString();
                CapNhapCbb();
                filePath = ofd.FileName;
                capNhatTenForm();

                if (!string.IsNullOrEmpty(duLieu.Nguon)) cbbDiemNguon.Text = duLieu.Nguon;
                if (!string.IsNullOrEmpty(duLieu.Dich))
                {
                    cbbDiemDich.Text = duLieu.Dich;
                    tinhToanToaDoCacTram();
                    pnlDoThi.Invalidate();
                }
                TaiDuLieuDGV();
            }
        }

        private bool DocVaKiemTraFileDoThi(string duongDan, out DuLieuFileDoThi ketQua, out string loi)
        {
            ketQua = new DuLieuFileDoThi
            {
                TenDinh = new List<string>(),
                Canh = new List<(string, string, decimal)>()
            };
            loi = string.Empty;

            string[] cacDong;
            try
            {
                cacDong = File.ReadAllLines(duongDan)
                    .Where(d => !string.IsNullOrWhiteSpace(d))
                    .ToArray();
            }
            catch (Exception ex)
            {
                loi = $"Không đọc được file: {ex.Message}";
                return false;
            }

            if (cacDong.Length < 2)
            {
                loi = "File thiếu dòng cấu hình hoặc dòng danh sách đỉnh.";
                return false;
            }

            string[] dongDau = cacDong[0].Split('|').Select(s => s.Trim()).ToArray();
            if (dongDau.Length < 2 || dongDau.Length > 4)
            {
                loi = "Dòng 1 phải có từ 2 đến 4 thông số (nDinh|mCanh|[nguon]|[dich]).";
                return false;
            }

            if (!int.TryParse(dongDau[0], out int nDinh) || nDinh < 0)
            {
                loi = "Dòng 1: số đỉnh không hợp lệ.";
                return false;
            }

            if (!int.TryParse(dongDau[1], out int mCanh) || mCanh < 0)
            {
                loi = "Dòng 1: số cạnh không hợp lệ.";
                return false;
            }

            string[] dongHai = cacDong[1].Split('|').Select(s => s.Trim()).ToArray();
            if (dongHai.Length != nDinh || dongHai.Any(string.IsNullOrWhiteSpace))
            {
                loi = "Dòng 2: số lượng hoặc tên đỉnh không khớp với n đỉnh ở dòng 1.";
                return false;
            }

            const int maxTenDinh = 5;
            if (dongHai.Any(t => t.Length > maxTenDinh || t.IndexOfAny(new[] { '|', ';' }) >= 0))
            {
                loi = $"Dòng 2: tên đỉnh tối đa {maxTenDinh} ký tự và không chứa '|' hoặc ';'.";
                return false;
            }

            if (cacDong.Length != mCanh + 2)
            {
                loi = $"Số dòng dữ liệu không khớp: kỳ vọng {mCanh + 2} dòng, thực tế {cacDong.Length} dòng.";
                return false;
            }

            var tapDinh = new HashSet<string>(dongHai, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < mCanh; i++)
            {
                int dongHienTai = i + 3;
                string[] parts = cacDong[i + 2].Split('|').Select(s => s.Trim()).ToArray();
                if (parts.Length != 3)
                {
                    loi = $"Dòng {dongHienTai}: cạnh phải có đúng 3 cột (dau|cuoi|chiPhi).";
                    return false;
                }

                if (!tapDinh.Contains(parts[0]) || !tapDinh.Contains(parts[1]))
                {
                    loi = $"Dòng {dongHienTai}: đỉnh đầu hoặc đỉnh cuối chưa tồn tại ở dòng 2.";
                    return false;
                }

                if (!decimal.TryParse(parts[2], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal ts))
                {
                    loi = $"Dòng {dongHienTai}: trọng số '{parts[2]}' không phải số decimal hợp lệ.";
                    return false;
                }

                ketQua.Canh.Add((parts[0], parts[1], ts));
            }

            string nguon = dongDau.Length >= 3 ? dongDau[2] : "";
            string dich = dongDau.Length >= 4 ? dongDau[3] : "";
            if (!string.IsNullOrEmpty(nguon) && !tapDinh.Contains(nguon))
            {
                loi = $"Điểm nguồn '{nguon}' không tồn tại trong danh sách đỉnh.";
                return false;
            }
            if (!string.IsNullOrEmpty(dich) && !tapDinh.Contains(dich))
            {
                loi = $"Điểm đích '{dich}' không tồn tại trong danh sách đỉnh.";
                return false;
            }

            ketQua.SoDinh = nDinh;
            ketQua.SoCanh = mCanh;
            ketQua.Nguon = nguon;
            ketQua.Dich = dich;
            ketQua.TenDinh = dongHai.ToList();
            return true;
        }

        private void nạpDữLiệuMẫuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dsDinh.Clear();
            dsCanh.Clear();
            lichSu.Clear();

            var a = new Dinh { tenDinh = "A" };
            var b = new Dinh { tenDinh = "B" };
            var c = new Dinh { tenDinh = "C" };
            var d = new Dinh { tenDinh = "D" };

            dsDinh.AddRange(new[] { a, b, c, d });
            soDinh = dsDinh.Count;

            dsCanh.Add(new Canh(a, b, 4));
            dsCanh.Add(new Canh(a, c, 2));
            dsCanh.Add(new Canh(c, b, 1));
            dsCanh.Add(new Canh(b, d, 5));
            dsCanh.Add(new Canh(c, d, 8));

            CapNhapCbb();
            TaiDuLieuDGV();
            lbSoDinhHienCo.Text = soDinh.ToString();

            cbbDiemNguon.SelectedIndex = 0;
            cbbDiemDich.SelectedIndex = dsDinh.Count - 1;

            txtBoxDuongDi.Clear();
            txtBoxTongChiPhi.Clear();

            tinhToanToaDoCacTram();
            pnlDoThi.Invalidate();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void hướngDẫnSửDụngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string noiDung =
        "1. Nạp dữ liệu mẫu hoặc thêm trạm & tuyến điện.\n" +
        "2. Chọn Trạm phát điện và Trạm tiêu thụ.\n" +
        "3. Bấm Vẽ đồ thị để xem các trạm, đường dây điện và chi phí xây dựng đường dây. Trạm phát điện có màu tím, trạm tiêu thụ có màu vàng.\n" +
        "4. Bấm \"Tính đường đi\" để xem lộ trình và tổng chi phí.";

            MessageBox.Show(noiDung, "Hướng dẫn sử dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void giớiThiệuThuậtToánFordBellmanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string noiDung =
        "Thuật toán Ford-Bellman tìm đường đi ngắn nhất từ một đỉnh nguồn tới các đỉnh còn lại " +
        "(hỗ trợ trọng số âm và phát hiện chu trình âm).\n\n" +
        "Độ phức tạp thời gian: O(V * E).";

            MessageBox.Show(noiDung, "Giới thiệu thuật toán Ford-Bellman", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion

        private void btnXemKQChiTiet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBoxDuongDi.Text))
            {
                MessageBox.Show("Chưa có kết quả để xem chi tiết.", "Thông báo");
                return;
            }

            if (lichSu == null || lichSu.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu lịch sử các bước lặp.", "Thông báo");
                return;
            }

            var tenCacDinh = dsDinh.Select(d => d.tenDinh).ToList(); // đổi theo thuộc tính thực tế của đỉnh
            var frm = new frmKetQua(cbbDiemNguon.Text, cbbDiemDich.Text, tenCacDinh, lichSu);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (suThayDoi)
            {
                DialogResult dr = MessageBox.Show("Bạn có chắc muốn thoát? Những thay đổi chưa lưu sẽ bị mất", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
