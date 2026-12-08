// Thông tin nhân viên(Id, Name, Address, Birthday, Salary, Bonus)
// TotalSalary = Salary + Bonus
// In ra màn hình 

// khai báo 
int id;
string name, address;
DateTime birthday;
double salary, bonus, totalsalary;

Console.Write("Ma nhan vien: ");
id = Convert.ToInt32(Console.ReadLine());
Console.Write("Ho va ten: ");
name = Console.ReadLine();
Console.Write("Địa chỉ: ");
address = Console.ReadLine();
Console.Write("Ngay sinh: ");
birthday = Convert.ToDateTime(Console.ReadLine());
Console.Write("Luong co ban: ");
salary = Convert.ToDouble(Console.ReadLine());
Console.Write("Luong thuong: ");
bonus = Convert.ToDouble(Console.ReadLine());

// tính toán 
totalsalary = salary + bonus;

// in thông tin 
Console.WriteLine("\n Thong tin nhan vien");
Console.WriteLine("Ma nhan vien: {0}", id);
Console.WriteLine("Ho va ten: ", name);
Console.WriteLine("Dia chi: ", address);
Console.WriteLine("Ngay sinh: {0:dd/MM/yyyy}", birthday);
Console.WriteLine("Luong co ban: ", salary);
Console.WriteLine("Luong thuong: ", bonus);
Console.WriteLine("Tong luong: ", totalsalary);