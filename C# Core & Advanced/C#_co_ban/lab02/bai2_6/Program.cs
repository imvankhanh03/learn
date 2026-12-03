Console.Write("Nhap so nguyen a: ");
int a = int.Parse(Console.ReadLine());

Console.Write("Nhap so nguyen b: ");
int b = int.Parse(Console.ReadLine());

Console.Write("Nhap so nguyen c: ");
int c = int.Parse(Console.ReadLine());

// Bước 1: Kiểm tra điều kiện tạo thành tam giác
bool laTamGiac = (a > 0 && b > 0 && c > 0) &&
                 (a + b > c) &&
                 (a + c > b) &&
                 (b + c > a);

if (!laTamGiac)
{
    Console.WriteLine("a, b, c KHONG tao thanh do dai 3 canh cua mot tam giac.");
    return;
}

Console.WriteLine("a, b, c TAO THANH do dai 3 canh cua mot tam giac.");

// Bước 2: Phân loại tam giác
bool isDeu = (a == b && b == c);
bool isCan = (a == b || b == c || a == c);
bool isVuong = (a * a + b * b == c * c) ||
               (a * a + c * c == b * b) ||
               (b * b + c * c == a * a);

if (isDeu)
{
    Console.WriteLine("Day la: Tam giac deu.");
}
else if (isVuong && isCan)
{
    Console.WriteLine("Day la: Tam giac vuong can.");
}
else if (isVuong)
{
    Console.WriteLine("Day la: Tam giac vuong.");
}
else if (isCan)
{
    Console.WriteLine("Day la: Tam giac can.");
}
else
{
    Console.WriteLine("Day la: Tam giac thuong.");
}