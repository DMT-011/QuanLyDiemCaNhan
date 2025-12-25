using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace QuanLyDiemCaNhan
{

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;
            Console.InputEncoding = Encoding.Unicode;

            QuanLyHocTap ql = new QuanLyHocTap();
            int chon = -1;

            do
            {
                Console.Clear();
                Console.WriteLine("=== QUẢN LÝ ĐIỂM HỌC PHẦN CÁ NHÂN ===");
                Console.WriteLine("1. Cập nhật thông tin Sinh viên");
                Console.WriteLine("2. Quản lý Học phần (Thêm / Sửa / Xóa)");

                // --- THAY ĐỔI Ở ĐÂY ---
                Console.WriteLine("3. Xem Bảng điểm chi tiết & Báo cáo");
                // ---------------------

                Console.WriteLine("4. Báo cáo thống kê (GPA & Chuẩn đầu ra)");
                Console.WriteLine("5. Tìm kiếm Học phần");
                Console.WriteLine("6. Sắp xếp Bảng điểm");
                Console.WriteLine("7. Lưu dữ liệu");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");

                if (int.TryParse(Console.ReadLine(), out chon))
                {
                    switch (chon)
                    {
                        case 1: ql.CapNhatThongTinCaNhan(); break;
                        case 2: ql.MenuQuanLyHocPhan(); break;

                        // --- GỌI MENU CON ---
                        case 3: ql.MenuXemBangDiem(); break;
                        // --------------------

                        case 4: ql.BaoCaoThongKe(); break;
                        case 5: ql.TimKiemHocPhan(); break;
                        case 6: ql.SapXepBangDiem(); break;
                        case 7: ql.SaveData(); break;
                        case 0: Console.WriteLine("Tạm biệt!"); break;
                        default: Console.WriteLine("Chọn sai!"); break;
                    }
                }

                // Logic hiển thị: Nếu là menu con (2, 3) hoặc thoát (0) thì không dừng màn hình
                if (chon != 0 && chon != 2 && chon != 3)
                {
                    Console.WriteLine("\nẤn phím bất kỳ để quay lại menu...");
                    Console.ReadKey();
                }

            } while (chon != 0);
        }
    }
}