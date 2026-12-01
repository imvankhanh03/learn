//Bài 4: Kiểm tra số ngày trong tháng (switch-case & Năm nhuận)
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nhập tháng (1-12): ");
int.TryParse(Console.ReadLine(), out int thang);

Console.Write("Nhập năm: ");
int.TryParse(Console.ReadLine(), out int nam);

if (thang < 1 || thang > 12 || nam <= 0)
{
    Console.WriteLine("Tháng hoặc năm không hợp lệ!");
    return;
}

int soNgay;
switch (thang)
{
    case 1:
    case 3:
    case 5:
    case 7:
    case 8:
    case 10:
    case 12:
        soNgay = 31;
        break;
    case 4:
    case 6:
    case 9:
    case 11:
        soNgay = 30;
        break;
    case 2:
        bool laNamNhuan = (nam % 400 == 0) || (nam % 4 == 0 && nam % 100 != 0);
        soNgay = laNamNhuan ? 29 : 28;
        break;
    default:
        soNgay = 0;
        break;
}

Console.WriteLine($"Tháng {thang}/{nam} có {soNgay} ngày.");