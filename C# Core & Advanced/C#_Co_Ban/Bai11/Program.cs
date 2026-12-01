//Bài 11: Tổng hợp struct + enum +Mảng
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nhập số lượng sinh viên: ");
int n = int.Parse(Console.ReadLine()!);
SinhVien[] dsSV = new SinhVien[n];

for (int i = 0; i < n; i++)
{
    Console.WriteLine($"\n--- Nhập sinh viên thứ {i + 1} ---");
    Console.Write("Mã SV: ");
    dsSV[i].MaSV = Console.ReadLine()!;

    Console.Write("Họ tên: ");
    dsSV[i].HoTen = Console.ReadLine()!;

    Console.Write("Điểm TB: ");
    dsSV[i].DiemTB = double.Parse(Console.ReadLine()!);

    // Tự động gán enum XepLoai
    if (dsSV[i].DiemTB >= 8.0) dsSV[i].HocLuc = XepLoai.Gioi;
    else if (dsSV[i].DiemTB >= 6.5) dsSV[i].HocLuc = XepLoai.Kha;
    else if (dsSV[i].DiemTB >= 5.0) dsSV[i].HocLuc = XepLoai.TrungBinh;
    else dsSV[i].HocLuc = XepLoai.Yeu;
}

// Tìm sinh viên có điểm TB cao nhất
SinhVien topSV = dsSV[0];
for (int i = 1; i < n; i++)
{
    if (dsSV[i].DiemTB > topSV.DiemTB)
        topSV = dsSV[i];
}

Console.WriteLine("\n=== SINH VIÊN ĐIỂM CAO NHẤT ===");
Console.WriteLine($"Mã: {topSV.MaSV} | Tên: {topSV.HoTen} | Điểm TB: {topSV.DiemTB} | Xếp loại: {topSV.HocLuc}");

enum XepLoai { Yeu, TrungBinh, Kha, Gioi }

struct SinhVien
{
    public string MaSV;
    public string HoTen;
    public double DiemTB;
    public XepLoai HocLuc;
}