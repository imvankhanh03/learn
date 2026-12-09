using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_2
{
    public class NhanVienBanHang : NhanVien
    {
        public int Soluongbanduoc { get; set; }
        public double DonGiaHoaHong { get; set; }

        public NhanVienBanHang(string ten, string diaChi, int soLuongBanDuoc, double donGiaHoaHong = 50_000) : base(ten, diaChi)
        {
            Soluongbanduoc = soLuongBanDuoc;
            DonGiaHoaHong = donGiaHoaHong;
        }

        public override double TinhLuong()
        {
            return Soluongbanduoc * DonGiaHoaHong;
        }

        public override void HienThi()
        {
            Console.WriteLine($"[NhanVienBanHang] Ten: {Ten} | Dia chi: {DiaChi} | SL ban duoc: {Soluongbanduoc} | Luong: {TinhLuong():N0}");
        }
    }
}
