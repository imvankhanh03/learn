// khai báo 
string id, name, address;
DateTime birthday;
double salary, Bonus, TotalSalary;

Console.Write("Nhap ID: ");
id = Console.ReadLine();
Console.Write("Nhap ho va ten: ");
name = Console.ReadLine();
Console.Write("Nhap dia chi: ");
address = Console.ReadLine();
Console.Write("Nhap ngay sinh (dd/mm/yyyy): ");
birthday = Convert.ToDateTime(Console.ReadLine());
Console.Write("Nhap luong: ");
salary = Convert.ToDouble(Console.ReadLine());
Console.Write("Nhap tien bonus: ");
Bonus = Convert.ToDouble(Console.ReadLine());

// Tính toán 
TotalSalary = salary + Bonus;

Console.WriteLine("Thong tin nhan vien:");
Console.WriteLine("ID: " + id);
Console.WriteLine("Ho va ten: " + name);
Console.WriteLine("Dia chi: " + address);
Console.WriteLine("Ngay sinh: " + birthday.ToString("dd/MM/yyyy"));
Console.WriteLine("Luong: " + salary);
Console.WriteLine("Tien bonus: " + Bonus);
Console.WriteLine("Tong luong: " + TotalSalary);