//Bài 5: Kiểm tra và liệt kê số nguyên tố
Console.OutputEncoding = System.Text.Encoding.UTF8;

static bool LaSoNguyenTo(int x)
{
    if (x < 2) return false;
    for (int i = 2; i <= Math.Sqrt(x); i++)
    {
        if (x % i == 0) return false;
    }
    return true;
}

Console.Write("Nhập số nguyên dương N: ");
if (!int.TryParse(Console.ReadLine(), out int n) || n < 2)
{
    Console.WriteLine("Vui lòng nhập N >= 2.");
    return;
}

Console.WriteLine(LaSoNguyenTo(n) ? $"{n} là số nguyên tố." : $"{n} KHÔNG phải số nguyên tố.");

Console.Write($"Các số nguyên tố từ 2 đến {n}: ");
for (int i = 2; i <= n; i++)
{
    if (LaSoNguyenTo(i)) Console.Write(i + " ");
}