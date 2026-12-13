using lab5_4;

// tạo đối tượng Book
Book b = new Book("Programing width Csharp", 4);
// nhập thông tin
b[0] = new Chapter("Chap 1", "Intoduction to Csharp");
b[1] = new Chapter("Chap 2", "DataTpye and Variables in Csharp");
b[2] = new Chapter("Chap 3", "Input and Output in Console Application");
b[3] = new Chapter("Chap 4", "Statements Conditions and Loops");
// in thông tin
Console.WriteLine("List of Book: ");
Console.WriteLine(b.Name);
// danh sách chương 
for(int i = 0; i < 4; i++)
{
    Console.WriteLine(b[i]);
}
// thông tin chương 3
Console.WriteLine("Detail of Chapter 3");
Console.WriteLine(b["Chapter 3"]);
Console.Read();