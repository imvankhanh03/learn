//Bài 3: Tính tiền điện bậc thang
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nhập số kWh tiêu thụ: ");
if (!int.TryParse(Console.ReadLine(), out int kwh) || kwh < 0)
{
    Console.WriteLine("Số điện không hợp lệ!");
    return;
}

double tienDien = 0;
if (kwh <= 50)
{
    tienDien = kwh * 1800;
}
else if (kwh <= 100)
{
    tienDien = 50 * 1800 + (kwh - 50) * 2000;
}
else
{
    tienDien = 50 * 1800 + 50 * 2000 + (kwh - 100) * 2500;
}

Console.WriteLine($"Tổng tiền điện: {tienDien:N0} VNĐ");