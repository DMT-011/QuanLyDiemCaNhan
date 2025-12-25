public class HocPhan
{
    public string MaHP { get; set; }
    public string TenHP { get; set; }
    public int SoTinChi { get; set; }
    public string KhoiKienThuc { get; set; } // vd: Đại cương, Cơ sở ngành, Chuyên ngành
    public double DiemQuaTrinh { get; set; } // Hệ số 0.4 (ví dụ)
    public double DiemThi { get; set; }      // Hệ số 0.6

    // Constructor
    public HocPhan(string ma, string ten, int tinChi, string khoi, double dqt, double dthi)
    {
        MaHP = ma; TenHP = ten; SoTinChi = tinChi; KhoiKienThuc = khoi;
        DiemQuaTrinh = dqt; DiemThi = dthi;
    }

    // --- CÁC THUỘC TÍNH TỰ TÍNH TOÁN (Logic Nghiệp vụ) ---

    // 1. Điểm tổng kết hệ 10 (40% - 60%)
    public double DiemTongKet => Math.Round(DiemQuaTrinh * 0.4 + DiemThi * 0.6, 1);

    // 2. Điểm Chữ (Quy chế tín chỉ phổ biến)
    public string DiemChu
    {
        get
        {
            double d = DiemTongKet;
            if (d >= 8.5) return "A";
            if (d >= 7.0) return "B";
            if (d >= 5.5) return "C";
            if (d >= 4.0) return "D";
            return "F";
        }
    }

    // 3. Điểm Số (Hệ 4 - Dùng để tính GPA)
    public double DiemSo4
    {
        get
        {
            string c = DiemChu;
            if (c == "A") return 4.0;
            if (c == "B") return 3.0;
            if (c == "C") return 2.0;
            if (c == "D") return 1.0;
            return 0.0;
        }
    }

    // 4. Trạng thái Đạt
    public string TrangThai => DiemChu == "F" ? "HỌC LẠI" : "ĐẠT";

    public override string ToString()
    {
        return $"{MaHP}|{TenHP}|{SoTinChi}|{KhoiKienThuc}|{DiemQuaTrinh}|{DiemThi}";
    }
}