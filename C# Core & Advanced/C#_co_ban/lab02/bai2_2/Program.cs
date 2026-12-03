// Viết chương trình nhập vào năm x tháng y sau đó in ra số ngày của tháng y trong năm x.
Console.Write("nhap nam: ");
int x = Convert.ToInt32(Console.ReadLine());
Console.Write("nhap thang: ");
int y = Convert.ToInt32(Console.ReadLine());

switch (y)
{
    case 1:
    case 3:
    case 5:
    case 7:
    case 8:
    case 10:
    case 12:
        Console.WriteLine($"Thang {y} / {x} co 31 ngay.");
        break;

    case 4:
    case 6:
    case 9:
    case 11:
        Console.WriteLine($"Thang {y} / {x} co 30 ngay.");
        break;

    case 2:
        // kiểm tra năm nhuận
        bool isLeapYear = (x % 4 == 0 && x % 100 != 0) || (x % 400 == 0);
        int days = isLeapYear ? 29 : 28;
        Console.WriteLine($"Thang 2/{x} co {days} ngay.");
        break;

    default:
        Console.WriteLine("Thang khong hop le.");
        break;
}