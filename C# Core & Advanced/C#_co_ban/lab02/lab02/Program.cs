//Chương trình minh hoạ việc nhập xuất trong ứng dụng console 
//Nhập vào mã sinh viên, tên sinh viên, ngày sinh và điểm 3 môn 
//In ra thông tin sinh viên và điểm trung bình 

// khai báo các biến 
string id, name;
double mark1, mark2, mark3, average;
DateTime Birthday;

// nhập dữ liệu từ bàn phím 
Console.Write("Nhap ma so: ");
id = Console.ReadLine();
Console.Write("Nhap ten: ");
name = Console.ReadLine();
Console.Write("Nhap ngay sinh (dd/mm/yyyy): ");
Birthday = Convert.ToDateTime(Console.ReadLine());
Console.Write("Nhap diem mon 1: ");
mark1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Nhap diem mon 2: ");
mark2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Nhap diem mon 3: ");
mark3 = Convert.ToDouble(Console.ReadLine());

// tính điểm trung bình 
average = (mark1 + mark2 + mark3) / 3;
// in ra thông tin sinh viên và điểm trung bình
Console.WriteLine("\n Thong tin sinh vien");
Console.WriteLine("Ma so: {0}", id);
Console.WriteLine("Ho va ten: {0}", name);
Console.WriteLine("Ngay sinh: {0:dd/MM/yyyy}", Birthday);
Console.WriteLine("Diem 1: {0:N}, Diem 2: {1:N}, Diem 3: {2:N}", mark1, mark2, mark3);
Console.WriteLine("Diem trung binh: {0:N}", average);