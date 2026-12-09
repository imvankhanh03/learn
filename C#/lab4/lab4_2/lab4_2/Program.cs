// khởi tạo sinh viên cao đẳng và in ra thông tin
using lab4_2;

Console.WriteLine("Student of College: ");
StudentCollege sv1 = new StudentCollege("Hanh", 1992, 9.5, 8, 7);
sv1.Display();
Console.WriteLine("Student of score: {0}", sv1.Average());
// khởi tạo sinh viên đại học và in ra thông tin 
StudentUniversity sv2 = new StudentUniversity("Thanh", 1990, 6, 7, 8, 9);
sv2.Display();
Console.WriteLine("Average of score: {0}", sv2.Average());