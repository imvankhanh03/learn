/*
 *If <Biểu thức điều kiện 1>
   {
   If <Biểu thức điều kiện 2>
   {
   <Câu lệnh thực hiện 1>
   }

   else
   {
   <Câu lệnh thực hiện 2>
   }
   <Câu lệnh thực hiện 3>
   }

   Else
   {
   If <Biểu thức điều kiện 3>
   {
   <Câu lệnh thực hiện 4>
   }
   If <Biểu thức điều kiện 4>
   {
   <Câu lệnh thực hiện 5>
   }
   <Câu lệnh thực hiện 6>
   }
 */

string strA, strB;
int A, B;
double Nghiem;

Console.WriteLine("         ***************************************************");
Console.WriteLine("         *                                        			        *");
Console.WriteLine("         *    Chuong trinh giai phuong trinh Ax + B = 0 *");
Console.WriteLine("         *                                                 		        *");
Console.WriteLine("         ***************************************************");

Console.Write(" Moi nhap so A: ");
strA = Console.ReadLine();
Console.Write(" Moi nhap so B: ");
strB = Console.ReadLine();

if (int.TryParse(strA, out A) == false || int.TryParse(strB, out B) == false) // kiểm tra người dùng có thực sự nhập số nguyên vào hay không. Nếu ép kiểu thành công sẽ trả về true, ngược lại trả về false
{
    Console.WriteLine(" Du lieu nhap sai !");
    return; // Lệnh này tạm hiểu là dừng và thoát chương trình mà không thực hiện những câu lệnh sau nó nữa. Sẽ được tìm hiểu chi tiết trong bài 16 Hàm
}
else
{
    Console.WriteLine("\n Phuong trinh cua ban vua nhap la: {0}x + {1} = 0", A, B);

    if (A == 0)
    {
        Console.WriteLine("\n Phuong trinh co vo so nghiem !");
    }
    else if (B == 0)
    {
        Console.WriteLine("\n Phuong trinh co nghiem x = 0");
    }
    else
    {
        Nghiem = (double)-B / A; // Ép kiểu để cho ra kết quả chính xác
        Console.WriteLine("\n Phuong trinh co nghiem x = {0}", Nghiem);
    }
}
