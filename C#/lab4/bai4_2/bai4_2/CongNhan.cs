using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_2
{
    public class CongNhan : NhanVien
    {
        public int Soluongsanpham { get; set; }
        public double DonGiaSanPham { get; set; }

        public CongNhan(string ten, string diaChi, int soLuongSanPham, double donGiaSanPham = 25_000) : base(ten, diaChi)
        {
            Soluongsanpham = soLuongSanPham;
            DonGiaSanPham = donGiaSanPham;
        }

        public override double TinhLuong()
        {
            return Soluongsanpham * DonGiaSanPham;
        }

        public override void HienThi()
        {
            Console.WriteLine($"[CongNhan] Ten: {Ten} | Dia chi: {DiaChi} | SL san pham: {Soluongsanpham} | Luong: {TinhLuong():N0}");
        }
    }
}
