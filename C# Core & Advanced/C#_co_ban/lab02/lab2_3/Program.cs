// chương trình giải phương trình bẫc 2 

// khai báo các biến 
double a, b, c, delta, x1, x2;
Console.Write("a = ");
// a phải != 0
do
{
    a = Convert.ToDouble(Console.ReadLine());
}
while (a == 0);
Console.Write("b = ");
b = Convert.ToDouble(Console.ReadLine());
Console.Write("c = ");
c = Convert.ToDouble(Console.ReadLine());

// tính delta 
delta = b * b - 4 * a * c;

// biện luận 
if (delta < 0)
{
    Console.WriteLine("Phuong trinh vo nghiem");
}
else if (delta == 0)
{
    Console.WriteLine("Phuong trinh co nghiem kep");
    Console.WriteLine("x1=x2={0}", -b / (2 * a));
}
else
{
    Console.WriteLine("Phuong trinh co 2 nghiem kep");
    x1 = (-b + Math.Sqrt(delta)) / (2 * a);
    Console.WriteLine("x1={0}", x1);
    x2 = (-b - Math.Sqrt(delta)) / (2 * a);
    Console.WriteLine("x2={0}", x2);
}