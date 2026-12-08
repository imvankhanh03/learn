// tính số ngày trong tháng y của năm x

using System.Security.Cryptography.X509Certificates;

Console.Write("Nhap nam x: ");
int year = Convert.ToInt32(Console.ReadLine());

Console.Write("Nhap thang y: ");
int month = Convert.ToInt32(Console.ReadLine());

int days;

switch (month)
{
    case 1:
    case 3:
    case 5:
    case 7:
    case 8:
    case 10:
    case 12:
        days = 31;
        break;

    case 4:
    case 6:
    case 9:
    case 11:
        days = 30;
        break;

    case 2:
        bool isLeapYear = (year % 400 == 0) || (year % 4 == 0 && year % 100 != 0);
        days = isLeapYear ? 29 : 28;
        break;

    default:
        days = -1;
        break;
}

if (days == -1)
{
    Console.WriteLine("Thang khong hop le! Vui long thang tu 1 den 12.");
}
else
{
    Console.WriteLine($"Thang {month} nam{year} co {days} ngay");
}