Console.Write("Nhap a: ");
long a = long.Parse(Console.ReadLine()!);

Console.Write("Nhap b: ");
long b = long.Parse(Console.ReadLine()!);

Console.Write("Nhap c: ");
long c = long.Parse(Console.ReadLine()!);

bool isTriangle = a > 0 && b > 0 && c > 0
                  && (a + b > c) && (a + c > b) && (b + c > a);

if (!isTriangle)
{
    Console.WriteLine("a, b, c KHONG tao thanh 3 canh cua mot tam giac.");
}
else
{
    Console.Write("a, b, c tao thanh: ");

    bool isEquilateral = (a == b && b == c);
    bool isIsosceles = (a == b || b == c || a == c);
    bool isRight = (a * a + b * b == c * c)
                   || (a * a + c * c == b * b)
                   || (b * b + c * c == a * a);

    if (isEquilateral)
        Console.WriteLine("Tam giac deu.");
    else if (isRight && isIsosceles)
        Console.WriteLine("Tam giac vuong can.");
    else if (isRight)
        Console.WriteLine("Tam giac vuong.");
    else if (isIsosceles)
        Console.WriteLine("Tam giac can.");
    else
        Console.WriteLine("Tam giac thuong.");
}