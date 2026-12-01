//Bài 1 (Tính toán & Ép kiểu): Nhập vào chiều dài và chiều rộng của một hình chữ nhật từ bàn phím (dùng double.TryParse để kiểm tra nếu người dùng nhập sai định dạng chữ thì báo lỗi, không bị sập chương trình). Tính và in ra chu vi, diện tích và độ dài đường chéo (làm tròn 2 chữ số thập phân).

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nhập chiều dài: ");
bool Dai = double.TryParse(Console.ReadLine(), out double chieuDai);
Console.Write("Nhập chiều rộng: ");
bool Rong = double.TryParse(Console.ReadLine(), out double chieuRong);

if (!Dai || !Rong || chieuDai <= 0 || chieuRong <= 0)
{
    Console.WriteLine("Dữ liệu nhập vào không hợp lệ!");
}
double ChuVi = (chieuDai + chieuRong) * 2;
double DienTich = chieuDai * chieuRong;
double DuongCheo = Math.Sqrt(Math.Pow(chieuDai, 2) + Math.Pow(chieuRong, 2));

Console.WriteLine($"Chu vi: {ChuVi:F2}");
Console.WriteLine($"Diện tích: {DienTich:F2}");
Console.WriteLine($"Độ dài đường chéo: {DuongCheo:F2}");