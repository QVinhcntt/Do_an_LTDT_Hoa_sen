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
            if (!ChiPhi.ContainsKey(dinhDich) || ChiPhi[dinhDich] == decimal.MaxValue) return duongDi;

            var daTham = new HashSet<string>();
            string hienTai = dinhDich;

            while (hienTai != null)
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

            var tenHopLe = danhSachDinh
                .Where(d => d != null && !string.IsNullOrWhiteSpace(d.tenDinh))
                .Select(d => d.tenDinh)
                .Distinct()
                .ToList();

            if (!tenHopLe.Contains(tenDinhNguon))
            {
                ketQua.ThongBao = $"Không tìm thấy trạm nguồn '{tenDinhNguon}'.";
                return ketQua;
            }

            const decimal VO_CUC = decimal.MaxValue;
            var dist = new Dictionary<string, decimal>();
            var parent = new Dictionary<string, string>();

            foreach (var ten in tenHopLe)
            {
                dist[ten] = VO_CUC;
                parent[ten] = null;
            }
            dist[tenDinhNguon] = 0;
            ketQua.LichSu.Add(TaoBuoc(0, tenHopLe, dist, parent, VO_CUC));

            int soDinh = tenHopLe.Count;

            for (int i = 0; i < soDinh - 1; i++)
            {
                bool coThayDoi = false;

                foreach (var canh in danhSachCanh)
                {
                    if (canh?.dinhDau == null || canh?.dinhCuoi == null) continue;

                    string u = canh.dinhDau.tenDinh;
                    string v = canh.dinhCuoi.tenDinh;
                    if (!dist.ContainsKey(u) || !dist.ContainsKey(v)) continue;
                    if (dist[u] == VO_CUC) continue;

                    decimal chiPhiMoi;
                    try
                    {
                        chiPhiMoi = checked(dist[u] + canh.trongSo);
                    }
                    catch (OverflowException)
                    {
                        continue;
                    }
                    if (chiPhiMoi < dist[v])
                    {
                        dist[v] = (decimal)chiPhiMoi;
                        parent[v] = u;
                        coThayDoi = true;
                    }
                }

                ketQua.LichSu.Add(TaoBuoc(i + 1, tenHopLe, dist, parent, VO_CUC));
                if (!coThayDoi) break;
            }

            foreach (var canh in danhSachCanh)
            {
                if (canh?.dinhDau == null || canh?.dinhCuoi == null) continue;

                string u = canh.dinhDau.tenDinh;
                string v = canh.dinhCuoi.tenDinh;
                if (!dist.ContainsKey(u) || !dist.ContainsKey(v)) continue;
                if (dist[u] == VO_CUC) continue;

                if ((long)dist[u] + canh.trongSo < dist[v])
                {
                    ketQua.CoChuTrinhAm = true;
                    ketQua.ThongBao = "Phát hiện chu trình âm trong mạng điện — không tồn tại đường đi tối ưu cố định.";
                    ketQua.ChiPhi = dist;
                    ketQua.TruocDo = parent;
                    return ketQua;
                }
            }

            ketQua.CoChuTrinhAm = false;
            ketQua.ThongBao = "Tính toán hoàn tất.";
            ketQua.ChiPhi = dist;
            ketQua.TruocDo = parent;
            return ketQua;
        }

        private static BuocFordBellman TaoBuoc(
            int buocK,
            List<string> dsTen,
            Dictionary<string, decimal> dist,
            Dictionary<string, string> parent,
            decimal voCuc)
        {
            var buoc = new BuocFordBellman
            {
                BuocK = buocK,
                TrangThai = new Dictionary<string, (decimal?, string)>()
            };

            foreach (var ten in dsTen)
            {
                decimal? cp = dist[ten] == voCuc ? (decimal?)null : dist[ten];
                buoc.TrangThai[ten] = (cp, parent[ten]);
            }

            return buoc;
        }
    }
}
