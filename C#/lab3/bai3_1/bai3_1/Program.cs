using bai3_1;

Employee.basicSalary = 2_000_000;

Employee emp1 = new Employee(1, "Nguyen Van A", 1998, 2.5);
Employee emp2 = new Employee(2, "Tran Van B", 2000, 3.0);

emp1.Display();
emp2.Display();

// khi đổi basicSalary chung, thu nhập các nhân viên đều cập nhật theo
Employee.basicSalary = 2_500_000;
Console.WriteLine("\n Sau khi tang luong co ban");
emp1.Display();
emp2.Display();