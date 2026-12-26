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
    public partial class frmKetQua : Form
    {
        public frmKetQua()
        {
            InitializeComponent();
        }
        private void frmKetQua_Load(object sender, EventArgs e)
        {
            dgvBangBuoc.RowHeadersVisible = false;
            dgvBangBuoc.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
            dgvBangBuoc.DefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Regular);
            dgvBangBuoc.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBangBuoc.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        public frmKetQua(string nguon, string dich, List<string> tenCacDinh, List<BuocFordBellman> lichSu)
        {
            InitializeComponent();
            Text = $"Chi tiết Ford-Bellman ({nguon} -> {dich})";

            dgvBangBuoc.Columns.Clear();
            dgvBangBuoc.Rows.Clear();
            dgvBangBuoc.ReadOnly = true;
            dgvBangBuoc.AllowUserToAddRows = false;
            dgvBangBuoc.ScrollBars = ScrollBars.Both;

            dgvBangBuoc.Columns.Add("colK", "k");
            foreach (var tenDinh in tenCacDinh)
            {
                dgvBangBuoc.Columns.Add($"col_{tenDinh}", tenDinh);
            }

            foreach (var buoc in lichSu)
            {
                var row = new List<object> { buoc.BuocK };
                foreach (var tenDinh in tenCacDinh)
                {
                    if (buoc.TrangThai.TryGetValue(tenDinh, out var cell) && cell.ChiPhi.HasValue)
                    {
                        string truoc = string.IsNullOrEmpty(cell.DinhTruoc) ? "-" : cell.DinhTruoc;
                        row.Add($"({cell.ChiPhi.Value}, {truoc})");
                    }
                    else
                    {
                        row.Add("(∞, -)");
                    }
                }
                dgvBangBuoc.Rows.Add(row.ToArray());
            }
        }
    }
}
