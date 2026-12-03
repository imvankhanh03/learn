/// Nhập vào tên thuê bao, số điện trên công tơ sau đó tính cước theo quy ước sau
/// Nếu số phút <= 30 số thì cước tính 30$
/// Nếu 30-50 số thì số trong khoảng (30-50) sẽ tính theo 1.2$ cho mỗi số.
/// Nếu trên 50 số thì số trên 50 được tính theo 1.5$ cho mỗi số.
/// In ra màn hình toàn bộ thông tin

// khai báo biến 
string name;
int number;
double money = 0;

// nhập thông tin 
Console.Write("Nhap ten thue bao: ");
name = Console.ReadLine();
Console.Write("Nhap so dien su dung: ");
number = Convert.ToInt32(Console.ReadLine());

// tính toán số tiền 
if (number <= 30)
{
    money = 30;
}
else if (number > 30 && number <= 50)
{
    money = 30 + (number - 30) * 1.2;
}
else if (number > 50)
{
    money = 30 + (50 - 30) * 1.2 + (number - 50) * 1.5;
}
{
    
}
// in ra thông tin
Console.WriteLine("\n Thong tin tien dien");
Console.WriteLine("Ho va ten: {0}", name );
Console.WriteLine("So dien su dung: {0}", number );
Console.WriteLine("So tien phai tra: {0:F2} $", money );