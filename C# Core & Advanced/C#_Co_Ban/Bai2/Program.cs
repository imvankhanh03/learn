//Tách chữ số của số có 3 chữ số (/ và %)
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nhập số nguyên dương 3 chữ số (100 - 999): ");
if (!int.TryParse(Console.ReadLine(), out int n) || n < 100 || n > 999)
{
    Console.WriteLine("Số không hợp lệ!");
    return;
}

int tram = n / 100;         // Chia nguyên lấy phần trăm
int chuc = (n / 10) % 10;   // Bỏ hàng đơn vị rồi chia dư 10 lấy hàng chục
int donVi = n % 10;         // Chia dư 10 lấy hàng đơn vị
int tong = tram + chuc + donVi;

Console.WriteLine($"Hàng trăm: {tram}, Hàng chục: {chuc}, Hàng đơn vị: {donVi}");
Console.WriteLine($"Tổng 3 chữ số: {tong}");