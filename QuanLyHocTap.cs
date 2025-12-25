public class QuanLyHocTap
{
    private SinhVien svCaNhan;
    private List<HocPhan> dsHocPhan = new List<HocPhan>();

    private const string FILE_PROFILE = "profile.txt";
    private const string FILE_DIEM = "bangdiem.txt";

    public QuanLyHocTap()
    {
        LoadData();
    }

    // --- NHẬP / XUẤT FILE ---
    public void LoadData()
    {
        try
        {
            // 1. Load thông tin cá nhân
            if (File.Exists(FILE_PROFILE))
            {
                var line = File.ReadAllLines(FILE_PROFILE)[0];
                var p = line.Split('|');
                svCaNhan = new SinhVien(p[0], p[1], p[2], p[3]);
            }

            // 2. Load bảng điểm
            if (File.Exists(FILE_DIEM))
            {
                var lines = File.ReadAllLines(FILE_DIEM);
                foreach (var line in lines)
                {
                    var p = line.Split('|');
                    if (p.Length >= 6)
                    {
                        dsHocPhan.Add(new HocPhan(p[0], p[1], int.Parse(p[2]), p[3], double.Parse(p[4]), double.Parse(p[5])));
                    }
                }
            }
        }
        catch { /* File chưa tồn tại thì bỏ qua */ }
    }

    public void SaveData()
    {
        try
        {
            if (svCaNhan != null)
                File.WriteAllText(FILE_PROFILE, svCaNhan.ToString());

            File.WriteAllLines(FILE_DIEM, dsHocPhan.Select(x => x.ToString()));
            Console.WriteLine(">>> Đã lưu dữ liệu ra file .txt thành công!");
        }
        catch (Exception ex) { Console.WriteLine("Lỗi lưu file: " + ex.Message); }
    }


    // --- MENU CON: QUẢN LÝ HỌC PHẦN (Thêm - Sửa - Xóa) ---
    public void MenuQuanLyHocPhan()
    {
        int subChon = -1;
        do
        {
            Console.Clear();
            Console.WriteLine("=== QUẢN LÝ DỮ LIỆU HỌC PHẦN ===");
            // Hiển thị danh sách hiện tại để tiện nhìn Mã HP mà Sửa/Xóa
            HienThiBangDiem();

            Console.WriteLine("\n--------------------------------");
            Console.WriteLine("1. Thêm môn học mới");
            Console.WriteLine("2. Cập nhật (Sửa) môn học");
            Console.WriteLine("3. Xóa môn học");
            Console.WriteLine("0. Quay lại Menu chính");
            Console.Write("Mời chọn thao tác: ");

            if (int.TryParse(Console.ReadLine(), out subChon))
            {
                switch (subChon)
                {
                    case 1: ThemHocPhan(); break;
                    case 2: SuaHocPhan(); break;
                    case 3: XoaHocPhan(); break;
                    case 0: break;
                    default: Console.WriteLine("Chọn sai!"); break;
                }
            }

            if (subChon != 0)
            {
                Console.WriteLine("\nẤn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
            }

        } while (subChon != 0);
    }

    // --- 1. MENU CON CHO OPTION 3 (Xem & Xử lý Bảng điểm) ---
    public void MenuXemBangDiem()
    {
        int subChon = -1;
        do
        {
            Console.Clear();
            // Gọi hàm hiển thị cũ để in bảng điểm và thống kê ra màn hình
            HienThiBangDiem();

            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine("1. Xuất Báo cáo Bảng điểm này ra file .txt");
            Console.WriteLine("2. Nhập (Import) danh sách học phần từ file");
            Console.WriteLine("0. Quay lại Menu chính");
            Console.Write("Mời chọn thao tác: ");

            if (int.TryParse(Console.ReadLine(), out subChon))
            {
                switch (subChon)
                {
                    case 1: XuatFileBaoCaoBangDiem(); break;
                    case 2: NhapFileHocPhan(); break;
                    case 0: break;
                    default: Console.WriteLine("Chọn sai!"); break;
                }
            }

            if (subChon != 0)
            {
                Console.WriteLine("\nẤn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
            }

        } while (subChon != 0);
    }

    // --- 2. HÀM XUẤT FILE BÁO CÁO (Kèm Thống kê) ---
    public void XuatFileBaoCaoBangDiem()
    {
        Console.Write("\nNhập tên file muốn xuất (vd: BangDiem_HK1): ");
        string name = Console.ReadLine();
        string fileName = name + ".txt";

        try
        {
            using (StreamWriter sw = new StreamWriter(fileName))
            {
                // 1. Ghi thông tin SV
                if (svCaNhan != null)
                {
                    sw.WriteLine($"SINH VIÊN: {svCaNhan.HoTen} - MSSV: {svCaNhan.MSSV}");
                    sw.WriteLine($"LỚP: {svCaNhan.Lop} - CTĐT: {svCaNhan.NganhHoc}");
                }
                sw.WriteLine(new string('-', 95));

                // 2. Ghi Header Bảng
                sw.WriteLine(string.Format("{0,-8} | {1,-20} | {2,-3} | {3,-12} | {4,-8} | {5,-4} | {6,-4} | {7,-10}",
                    "Mã HP", "Tên Học Phần", "TC", "Khối KT", "Điểm 10", "Chữ", "Số", "Trạng Thái"));
                sw.WriteLine(new string('-', 95));

                // 3. Ghi từng dòng dữ liệu
                foreach (var hp in dsHocPhan)
                {
                    sw.WriteLine(string.Format("{0,-8} | {1,-20} | {2,-3} | {3,-12} | {4,-8} | {5,-4} | {6,-4} | {7,-10}",
                        hp.MaHP, hp.TenHP, hp.SoTinChi, hp.KhoiKienThuc, hp.DiemTongKet, hp.DiemChu, hp.DiemSo4, hp.TrangThai));
                }
                sw.WriteLine(new string('-', 95));

                // 4. Ghi phần Thống kê (Footer)
                if (dsHocPhan.Count > 0)
                {
                    int tongMon = dsHocPhan.Count;
                    int monDat = dsHocPhan.Count(x => x.DiemChu != "F");
                    int monRot = dsHocPhan.Count(x => x.DiemChu == "F");

                    sw.WriteLine(">> THỐNG KÊ TỔNG QUAN:");
                    sw.WriteLine($"- Tổng số môn: {tongMon}");
                    sw.WriteLine($"- Số môn ĐẠT:  {monDat}");
                    sw.WriteLine($"- Số môn RỚT:  {monRot}");
                }
            }
            Console.WriteLine($"\n>>> Xuất file báo cáo thành công: {Path.GetFullPath(fileName)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi xuất file: {ex.Message}");
        }
    }

    // --- 3. HÀM NHẬP FILE (IMPORT) ---
    public void NhapFileHocPhan()
    {
        Console.Write("\nNhập tên file dữ liệu (vd: test.txt): ");
        string fileName = Console.ReadLine();

        if (!File.Exists(fileName))
        {
            Console.WriteLine(">>> Lỗi: File không tồn tại!");
            return;
        }

        try
        {
            var lines = File.ReadAllLines(fileName);
            int countAdd = 0;
            int countSkip = 0;

            foreach (var line in lines)
            {
                // 1. Bỏ qua dòng trống hoặc dòng trang trí (dấu gạch ngang)
                if (string.IsNullOrWhiteSpace(line) || line.Trim().StartsWith("-") || line.StartsWith("SINH VIÊN") || line.StartsWith("LỚP") || line.StartsWith(">>"))
                    continue;

                var p = line.Split('|');

                // Cắt khoảng trắng thừa ở các phần tử
                for (int i = 0; i < p.Length; i++) p[i] = p[i].Trim();

                // --- TRƯỜNG HỢP 1: FILE DATA CHUẨN (6 CỘT) ---
                // Format: Ma|Ten|TC|Khoi|DiemQT|DiemThi
                if (p.Length == 6)
                {
                    if (int.TryParse(p[2], out int tc) &&
                        double.TryParse(p[4], out double dqt) &&
                        double.TryParse(p[5], out double dt))
                    {
                        string ma = p[0];
                        if (!dsHocPhan.Any(x => x.MaHP == ma))
                        {
                            dsHocPhan.Add(new HocPhan(ma, p[1], tc, p[3], dqt, dt));
                            countAdd++;
                        }
                        else countSkip++;
                    }
                }
                // --- TRƯỜNG HỢP 2: FILE BÁO CÁO (8 CỘT) ---
                // Format: Ma|Ten|TC|Khoi|Diem10|Chu|So|TrangThai
                else if (p.Length >= 8)
                {
                    // Cột [0]=Mã, [1]=Tên, [2]=TC, [3]=Khối, [4]=Điểm 10
                    if (int.TryParse(p[2], out int tc) &&
                        double.TryParse(p[4], out double diemTongKet))
                    {
                        string ma = p[0];
                        // Kiểm tra xem dòng này có phải header không (vd: chữ "TC" không parse được int)
                        // Nếu parse thành công số tín chỉ và điểm, thì đây là dòng dữ liệu

                        if (!dsHocPhan.Any(x => x.MaHP == ma))
                        {
                            // Mẹo: Vì file báo cáo mất điểm thành phần, ta gán QT = Thi = Điểm Tổng
                            // Để công thức (Diem * 0.4 + Diem * 0.6) = Diem
                            dsHocPhan.Add(new HocPhan(ma, p[1], tc, p[3], diemTongKet, diemTongKet));
                            countAdd++;
                        }
                        else countSkip++;
                    }
                }
            }

            Console.WriteLine($"\n>>> Nhập dữ liệu hoàn tất!");
            Console.WriteLine($"- Đã thêm mới: {countAdd} môn");
            Console.WriteLine($"- Bỏ qua (trùng mã hoặc dòng tiêu đề): {countSkip}");

            SaveData();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi hệ thống: {ex.Message}");
        }
    }

    // --- CÁC HÀM XỬ LÝ (GIỮ NGUYÊN HOẶC TINH CHỈNH) ---
    // (Hàm ThemHocPhan giữ nguyên như cũ)

    public void SuaHocPhan()
    {
        Console.Write("\nNhập Mã HP cần sửa: "); string ma = Console.ReadLine();
        var hp = dsHocPhan.FirstOrDefault(x => x.MaHP == ma);

        if (hp == null)
        {
            Console.WriteLine(">>> Lỗi: Không tìm thấy Mã HP này!");
            return;
        }

        Console.WriteLine($"\n>> Đang sửa môn: {hp.TenHP} (Enter để giữ nguyên giá trị cũ)");

        Console.Write($"Tên HP mới ({hp.TenHP}): ");
        string ten = Console.ReadLine();
        if (!string.IsNullOrEmpty(ten)) hp.TenHP = ten;

        Console.Write($"Số TC ({hp.SoTinChi}): ");
        string tc = Console.ReadLine();
        if (!string.IsNullOrEmpty(tc)) hp.SoTinChi = int.Parse(tc);

        // Logic Khối kiến thức hơi dài nên hỏi kiểu Y/N nếu muốn sửa
        Console.Write($"Khối KT hiện tại là '{hp.KhoiKienThuc}'. Có muốn đổi không? (Y/N): ");
        if (Console.ReadLine().ToUpper() == "Y")
        {
            Console.WriteLine("1.Đại cương  2.Cơ sở ngành  3.Chuyên ngành");
            Console.Write("Chọn: ");
            string kkt = Console.ReadLine();
            if (kkt == "1") hp.KhoiKienThuc = "Đại cương";
            else if (kkt == "2") hp.KhoiKienThuc = "Cơ sở ngành";
            else if (kkt == "3") hp.KhoiKienThuc = "Chuyên ngành";
        }

        Console.Write($"Điểm QT ({hp.DiemQuaTrinh}): ");
        string dqt = Console.ReadLine();
        if (!string.IsNullOrEmpty(dqt)) hp.DiemQuaTrinh = double.Parse(dqt);

        Console.Write($"Điểm Thi ({hp.DiemThi}): ");
        string dt = Console.ReadLine();
        if (!string.IsNullOrEmpty(dt)) hp.DiemThi = double.Parse(dt);

        Console.WriteLine(">>> Cập nhật thành công!");
        SaveData(); // Lưu luôn cho chắc
    }


    // --- CHỨC NĂNG CHÍNH ---

    public void CapNhatThongTinCaNhan()
    {
        Console.WriteLine("\n--- CẬP NHẬT THÔNG TIN CÁ NHÂN ---");
        Console.Write("Nhập MSSV: "); string mssv = Console.ReadLine();
        Console.Write("Nhập Họ Tên: "); string ten = Console.ReadLine();
        Console.Write("Nhập Lớp: "); string lop = Console.ReadLine();
        Console.Write("Nhập Ngành/CTĐT: "); string nganh = Console.ReadLine();

        svCaNhan = new SinhVien(mssv, ten, lop, nganh);
        SaveData(); // Lưu ngay để khỏi mất
        Console.WriteLine("Đã cập nhật hồ sơ!");
    }

    public void ThemHocPhan()
    {
        if (svCaNhan == null) { Console.WriteLine("Vui lòng cập nhật thông tin cá nhân trước!"); return; }

        Console.Write("\nNhập Mã HP: "); string ma = Console.ReadLine();
        if (dsHocPhan.Any(x => x.MaHP == ma)) { Console.WriteLine("Mã HP này đã có rồi!"); return; }

        Console.Write("Nhập Tên HP: "); string ten = Console.ReadLine();
        Console.Write("Số tín chỉ: "); int tin = int.Parse(Console.ReadLine());

        Console.WriteLine("Chọn Khối kiến thức: 1.Đại cương  2.Cơ sở ngành  3.Chuyên ngành");
        Console.Write("Chọn: ");
        string kkt = Console.ReadLine() == "1" ? "Đại cương" : (Console.ReadLine() == "2" ? "Cơ sở ngành" : "Chuyên ngành");

        Console.Write("Điểm Quá trình (hệ 10): "); double dqt = double.Parse(Console.ReadLine());
        Console.Write("Điểm Thi (hệ 10): "); double dt = double.Parse(Console.ReadLine());

        dsHocPhan.Add(new HocPhan(ma, ten, tin, kkt, dqt, dt));
        Console.WriteLine("Đã thêm học phần vào bảng điểm!");
    }

    public void HienThiBangDiem()
    {
        // 1. Phần Header (Thông tin sinh viên)
        if (svCaNhan != null)
        {
            Console.WriteLine($"\nSINH VIÊN: {svCaNhan.HoTen} - MSSV: {svCaNhan.MSSV}");
            Console.WriteLine($"LỚP: {svCaNhan.Lop} - CTĐT: {svCaNhan.NganhHoc}");
        }

        // 2. Phần Bảng danh sách
        Console.WriteLine(new string('-', 95));
        Console.WriteLine($"{"Mã HP",-8} | {"Tên Học Phần",-20} | {"TC",-3} | {"Khối KT",-12} | {"Điểm 10",-8} | {"Chữ",-4} | {"Số",-4} | {"Trạng Thái",-10}");
        Console.WriteLine(new string('-', 95));

        if (dsHocPhan.Count == 0)
        {
            Console.WriteLine("   (Chưa có dữ liệu học phần nào)");
        }
        else
        {
            foreach (var hp in dsHocPhan)
            {
                // Tô màu đỏ nếu Học lại
                Console.ForegroundColor = hp.TrangThai == "HỌC LẠI" ? ConsoleColor.Red : ConsoleColor.White;

                Console.WriteLine($"{hp.MaHP,-8} | {hp.TenHP,-20} | {hp.SoTinChi,-3} | {hp.KhoiKienThuc,-12} | {hp.DiemTongKet,-8} | {hp.DiemChu,-4} | {hp.DiemSo4,-4} | {hp.TrangThai,-10}");

                Console.ResetColor(); // Trả lại màu trắng
            }
        }
        Console.WriteLine(new string('-', 95));

        // 3. Phần Thống kê nhanh 
        if (dsHocPhan.Count > 0)
        {
            int tongMon = dsHocPhan.Count;
            int monDat = dsHocPhan.Count(x => x.DiemChu != "F");
            int monRot = dsHocPhan.Count(x => x.DiemChu == "F");

            Console.Write(">> THỐNG KÊ: ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Tổng {tongMon} môn");
            Console.ResetColor();
            Console.Write(" | ");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"Đạt: {monDat}");
            Console.ResetColor();
            Console.Write(" | ");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Học lại: {monRot}");
            Console.ResetColor();
        }
    }

    public void BaoCaoThongKe()
    {
        if (dsHocPhan.Count == 0) { Console.WriteLine("Chưa có dữ liệu học phần!"); return; }

        int tongTinChi = dsHocPhan.Sum(x => x.SoTinChi);
        // Công thức GPA = Tổng(Điểm số * Tín chỉ) / Tổng tín chỉ
        double tongDiemTichLuy = dsHocPhan.Sum(x => x.DiemSo4 * x.SoTinChi);
        double gpa = tongTinChi > 0 ? Math.Round(tongDiemTichLuy / tongTinChi, 2) : 0;

        int soMonNo = dsHocPhan.Count(x => x.DiemChu == "F");
        int soTinChiNo = dsHocPhan.Where(x => x.DiemChu == "F").Sum(x => x.SoTinChi);

        Console.WriteLine("\n=== BÁO CÁO TỐNG KẾT CTĐT CÁ NHÂN ===");
        Console.WriteLine($"- Tổng số môn đã học: {dsHocPhan.Count}");
        Console.WriteLine($"- Tổng số tín chỉ:    {tongTinChi}");
        Console.WriteLine($"- Điểm TB tích lũy (GPA hệ 4): {gpa} / 4.0");

        // Xếp loại học lực dựa trên GPA
        string xepLoai = gpa >= 3.6 ? "Xuất sắc" : (gpa >= 3.2 ? "Giỏi" : (gpa >= 2.5 ? "Khá" : "Trung bình"));
        Console.WriteLine($"- Xếp loại học lực hiện tại:   {xepLoai}");

        if (soMonNo > 0)
        {
            Console.WriteLine($"\n>>> CẢNH BÁO: Bạn đang nợ {soMonNo} môn ({soTinChiNo} tín chỉ). Cần học lại để đạt chuẩn đầu ra!");
        }
        else
        {
            Console.WriteLine("\n>>> CHÚC MỪNG: Bạn đã hoàn thành tốt các học phần đã đăng ký!");
        }
    }

    public void TimKiemHocPhan()
    {
        Console.Write("Nhập tên môn hoặc mã môn cần tìm: ");
        string kw = Console.ReadLine().ToLower();
        var kq = dsHocPhan.Where(x => x.TenHP.ToLower().Contains(kw) || x.MaHP.ToLower().Contains(kw)).ToList();

        Console.WriteLine($"Tìm thấy {kq.Count} môn:");
        foreach (var hp in kq)
        {
            Console.WriteLine($"- {hp.TenHP} ({hp.MaHP}): {hp.DiemTongKet} điểm ({hp.DiemChu})");
        }
    }

    public void SapXepBangDiem()
    {
        Console.WriteLine("1. Sắp xếp theo Điểm (Cao -> Thấp)");
        Console.WriteLine("2. Sắp xếp theo Tên môn (A-Z)");
        Console.Write("Chọn: ");
        string c = Console.ReadLine();

        if (c == "1") dsHocPhan = dsHocPhan.OrderByDescending(x => x.DiemTongKet).ToList();
        else if (c == "2") dsHocPhan = dsHocPhan.OrderBy(x => x.TenHP).ToList();

        Console.WriteLine("Đã sắp xếp! Hãy chọn chức năng Xem bảng điểm để kiểm tra.");
    }

    public void XoaHocPhan()
    {
        Console.Write("Nhập Mã HP cần xóa: ");
        string ma = Console.ReadLine();
        var hp = dsHocPhan.FirstOrDefault(x => x.MaHP == ma);
        if (hp != null)
        {
            dsHocPhan.Remove(hp);
            Console.WriteLine("Đã xóa thành công!");
            SaveData();
        }
        else Console.WriteLine("Không tìm thấy mã này!");
    }
}