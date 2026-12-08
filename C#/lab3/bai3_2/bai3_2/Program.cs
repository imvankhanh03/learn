using bai3_2;

Book b1 = new Book();
b1.title = "Lap trinh C# co ban";
b1.author = "Nguyen Van A";
b1.isbn = "978-604-1-00001-1";
b1.pages = 3;
b1.DisplayInfo();

b1.flipPageForward(); // -> trang 2
b1.flipPageForward(); // -> trang 3
b1.flipPageForward(); // chạm trang cuối
b1.DisplayInfo();

b1.flipPageBackward(); // -> trang 2
b1.DisplayInfo();

Console.WriteLine();

Book b2 = new Book("Robert C. Martin", 464, "978-0132350884", "Clean Code", 2);
b2.DisplayInfo();
b2.flipPageBackward(); // -> trang 1
b2.flipPageBackward(); // chạm trang đầu
b2.DisplayInfo();