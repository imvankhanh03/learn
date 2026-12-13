using bai6_1;

List<Book> books = new List<Book>
{
    new Book { Id = 1, Title = "Lap trinh C#", Author = "Nguyen Van A", Publisher = "Giao Duc", Year = 2014, Price = 120000 },
    new Book { Id = 2, Title = "Cau truc du lieu", Author = "Tran Thi B", Publisher = "Nhi Dong", Year = 2018, Price = 85000 },
    new Book { Id = 3, Title = "Co so du lieu", Author = "Le Van C", Publisher = "KHKT", Year = 2014, Price = 150000 },
    new Book { Id = 4, Title = "Co tich Viet Nam", Author = "Pham Thi D", Publisher = "Nhi Dong", Year = 2012, Price = 55000 },
    new Book { Id = 5, Title = "Thiet ke Web", Author = "Hoang Van E", Publisher = "Giao Duc", Year = 2020, Price = 95000 },
    new Book { Id = 6, Title = "Mang may tinh", Author = "Do Thi F", Publisher = "KHKT", Year = 2014, Price = 130000 },
    new Book { Id = 7, Title = "Ky nang song", Author = "Bui Van G", Publisher = "Tre", Year = 2021, Price = 70000 },
    new Book { Id = 8, Title = "Truyen thieu nhi", Author = "Vu Thi H", Publisher = "Nhi Dong", Year = 2016, Price = 60000 },
    new Book { Id = 9, Title = "He dieu hanh", Author = "Dang Van I", Publisher = "Giao Duc", Year = 2019, Price = 110000 },
    new Book { Id = 10, Title = "AI co ban", Author = "Ngo Thi K", Publisher = "Tre", Year = 2023, Price = 180000 }
};

// 1. In danh sách tăng dần theo giá
Console.WriteLine("=== Danh sach tang dan theo gia ===");
foreach (var b in books.OrderBy(x => x.Price))
{
    Console.WriteLine(b);
}

// 2. Tìm quyển sách có Title trùng với giá trị nhập từ bàn phím
Console.Write("\nNhap ten sach (Title) can tim: ");
string searchTitle = Console.ReadLine() ?? "";
var foundBooks = books.Where(x => x.Title.Equals(searchTitle, StringComparison.OrdinalIgnoreCase)).ToList();

if (foundBooks.Count > 0)
{
    Console.WriteLine("Ket qua tim kiem:");
    foundBooks.ForEach(Console.WriteLine);
}
else
{
    Console.WriteLine("Khong tim thay sach nao khop ten.");
}

// 3. Đưa ra những quyển sách xuất bản năm 2014
Console.WriteLine("\n=== Sach xuat ban nam 2014 ===");
foreach (var b in books.Where(x => x.Year == 2014))
{
    Console.WriteLine(b);
}

// 4. Xóa những quyển sách của nhà xuất bản "Nhi Dong"
int removedCount = books.RemoveAll(x => string.Equals(x.Publisher, "Nhi Dong", StringComparison.OrdinalIgnoreCase));
Console.WriteLine($"\nDa xoa {removedCount} sach cua NXB 'Nhi Dong'. Danh sach con lai:");
foreach (var b in books)
{
    Console.WriteLine(b);
}