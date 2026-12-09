using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_2
{
    public abstract class NhanVien
    {
        public string Ten { get; set; }
        public string DiaChi { get; set; }

        protected NhanVien(string ten, string diaChi)
        {
            Ten = ten;
            DiaChi = diaChi;
        }
        // phương thức trừu tượng: lớp con bắt buộc phải override 
        public abstract double TinhLuong();
        public abstract void HienThi();
    }
}
