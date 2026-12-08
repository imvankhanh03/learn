// Tính lãi suất và số dư cuối kỳ theo từng tháng
Console.Write("Nhap so tien gui (VND): ");
double tienGoc = double.Parse(Console.ReadLine()!);

Console.Write("Nhap lai suat nam (%): ");
double laiSuatNam = double.Parse(Console.ReadLine()!);

Console.Write("Nhap so thang gui: ");
int soThang = int.Parse(Console.ReadLine()!);

double laiSuatThang = (laiSuatNam / 12.0) / 100.0;
double tongTienLai = 0;

for (int thang = 1; thang <= soThang; thang++)
{
    double tienLaiThang = tienGoc * laiSuatThang;
    tongTienLai += tienLaiThang;
    tienGoc += tienLaiThang;
}

Console.WriteLine($"Lai suat thang: {laiSuatThang}");
Console.WriteLine($"Tien lai cuoi ky: {tongTienLai:N2}");
Console.WriteLine($"So du cuoi ky: {tienGoc:N2}");