using System;
using System.Collections.Generic;
using System.Linq;

namespace LTDT_demo
{
    public class KetQuaFordBellman
    {
        public bool CoChuTrinhAm { get; set; }
        public string ThongBao { get; set; }
        public Dictionary<string, decimal> ChiPhi { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, string> TruocDo { get; set; } = new Dictionary<string, string>();
        public List<BuocFordBellman> LichSu { get; set; } = new List<BuocFordBellman>();

        public List<string> LayDuongDi(string dinhNguon, string dinhDich)
        {
            var duongDi = new List<string>();
            if (CoChuTrinhAm) return duongDi;
            if (!ChiPhi.TryGetValue(dinhDich, out decimal chiPhiDich) || chiPhiDich == decimal.MaxValue)
                return duongDi;

            var daTham = new HashSet<string>();
            string hienTai = dinhDich;

            while (!string.IsNullOrEmpty(hienTai))
            {
                if (!daTham.Add(hienTai)) break;
                duongDi.Add(hienTai);
                if (hienTai == dinhNguon) break;

                TruocDo.TryGetValue(hienTai, out hienTai);
            }

            duongDi.Reverse();
            return duongDi.FirstOrDefault() == dinhNguon ? duongDi : new List<string>();
        }
    }

    public static class FordBellmanSolver
    {
        private const decimal VO_CUC = 1_000_000_000_000m;

        public static KetQuaFordBellman TinhDuongDiNganNhat(
            List<Dinh> danhSachDinh,
            List<Canh> danhSachCanh,
            string tenDinhNguon)
        {
            var ketQua = new KetQuaFordBellman();

            if (danhSachDinh == null || danhSachDinh.Count == 0)
            {
                ketQua.ThongBao = "Danh sách trạm đang trống.";
                return ketQua;
            }

            string[] dinh = danhSachDinh
                .Where(tram => tram != null && !string.IsNullOrWhiteSpace(tram.tenDinh))
                .Select(tram => tram.tenDinh.Trim())
                .Distinct()
                .ToArray();

            int n = dinh.Length;
            int s = Array.IndexOf(dinh, tenDinhNguon?.Trim());
            if (s < 0)
            {
                ketQua.ThongBao = $"Không tìm thấy trạm nguồn '{tenDinhNguon}'.";
                return ketQua;
            }

            // 1. Xây ma trận trọng số c[u, v] (đơn đồ thị có hướng)
            decimal[,] c = new decimal[n, n];
            for (int u = 0; u < n; u++)
            {
                for (int v = 0; v < n; v++)
                    c[u, v] = (u == v) ? 0m : VO_CUC;
            }

            if (danhSachCanh != null)
            {
                foreach (var canh in danhSachCanh)
                {
                    if (canh?.dinhDau == null || canh?.dinhCuoi == null) continue;
                    int u = Array.IndexOf(dinh, canh.dinhDau.tenDinh);
                    int v = Array.IndexOf(dinh, canh.dinhCuoi.tenDinh);
                    if (u >= 0 && v >= 0)
                        c[u, v] = canh.trongSo;
                }
            }

            // 2. Khởi tạo mảng khoảng cách d[] và mảng truy vết trace[]
            decimal[] d = new decimal[n];
            int[] trace = new int[n];
            for (int i = 0; i < n; i++)
            {
                d[i] = VO_CUC;
                trace[i] = -1;
            }
            d[s] = 0m;

            ketQua.LichSu.Add(TaoBuoc(0, dinh, d, trace));

            // 3. Lặp tối đa (n - 1) lần cập nhật nhãn d[v]
            for (int buoc = 1; buoc <= n - 1; buoc++)
            {
                bool coDoi = false;

                for (int u = 0; u < n; u++)
                {
                    if (d[u] >= VO_CUC / 2) continue;

                    for (int v = 0; v < n; v++)
                    {
                        if (c[u, v] >= VO_CUC / 2) continue;

                        decimal chiPhiMoi = d[u] + c[u, v];
                        if (chiPhiMoi < d[v])
                        {
                            d[v] = chiPhiMoi;
                            trace[v] = u;
                            coDoi = true;
                        }
                    }
                }

                ketQua.LichSu.Add(TaoBuoc(buoc, dinh, d, trace));
                if (!coDoi) break;
            }

            // 4. Kiểm tra chu trình âm (thêm 1 lượt)
            for (int u = 0; u < n; u++)
            {
                if (d[u] >= VO_CUC / 2) continue;
                for (int v = 0; v < n; v++)
                {
                    if (c[u, v] < VO_CUC / 2 && d[u] + c[u, v] < d[v])
                    {
                        ketQua.CoChuTrinhAm = true;
                        ketQua.ThongBao = "Phát hiện chu trình âm trong mạng điện — không tồn tại đường đi tối ưu cố định.";
                        GanKetQuaDictionary(ketQua, dinh, d, trace);
                        return ketQua;
                    }
                }
            }

            ketQua.CoChuTrinhAm = false;
            ketQua.ThongBao = "Tính toán hoàn tất.";
            GanKetQuaDictionary(ketQua, dinh, d, trace);
            return ketQua;
        }

        private static void GanKetQuaDictionary(KetQuaFordBellman ketQua, string[] dinh, decimal[] d, int[] trace)
        {
            for (int i = 0; i < dinh.Length; i++)
            {
                ketQua.ChiPhi[dinh[i]] = d[i] >= VO_CUC / 2 ? decimal.MaxValue : d[i];
                ketQua.TruocDo[dinh[i]] = trace[i] >= 0 ? dinh[trace[i]] : null;
            }
        }

        private static BuocFordBellman TaoBuoc(int buocK, string[] dinh, decimal[] d, int[] trace)
        {
            var buoc = new BuocFordBellman
            {
                BuocK = buocK,
                TrangThai = new Dictionary<string, (decimal?, string)>()
            };

            for (int i = 0; i < dinh.Length; i++)
            {
                decimal? cp = d[i] >= VO_CUC / 2 ? (decimal?)null : d[i];
                string truoc = trace[i] >= 0 ? dinh[trace[i]] : null;
                buoc.TrangThai[dinh[i]] = (cp, truoc);
            }

            return buoc;
        }
    }
}
