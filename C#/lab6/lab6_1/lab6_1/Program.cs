// tạo ArrayList 
using lab6_1;
using System.Collections;

ArrayList inv = new ArrayList();
// thêm phần tử vào danh sách 
inv.Add(new Product("A", 5.9, 3));
inv.Add(new Product("B", 8.2, 2));
inv.Add(new Product("C", 3.5, 4));
inv.Add(new Product("D", 1.8, 8));

// in danh sách phần tử 
foreach(Product i in inv)
{
    Console.WriteLine(" " + i);
}
