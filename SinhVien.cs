public class SinhVien
{
    public string MSSV { get; set; }
    public string HoTen { get; set; }
    public string Lop { get; set; }
    public string NganhHoc { get; set; }

    public SinhVien(string mssv, string hoTen, string lop, string nganh)
    {
        MSSV = mssv; HoTen = hoTen; Lop = lop; NganhHoc = nganh;
    }
    public override string ToString() => $"{MSSV}|{HoTen}|{Lop}|{NganhHoc}";
}