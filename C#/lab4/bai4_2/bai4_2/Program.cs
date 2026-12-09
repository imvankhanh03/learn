using bai4_2;

// Minh hoạ tính đa hình: lưu chung các đối tượng con vào danh sách kiểu NhanVien
List<NhanVien> danhSachNhanVien = new List<NhanVien>
{
    new NhanVienBanHang("Nguyen Van A", "Ha Noi", 35, 50_000),
    new CongNhan("Nguyen Van B", "Hai Phong", 140, 25_000)
};

foreach (NhanVien nv in danhSachNhanVien)
{
    nv.HienThi();
}