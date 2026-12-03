int n = 6;

// Hình a) Tam giác vuông tăng dần (dòng i có i dấu *)
Console.WriteLine("Hinh a:");
for (int i = 1; i <= n; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("* ");
    }
    Console.WriteLine();
}

// Hình b) Tam giác vuông giảm dần (dòng i có n - i + 1 dấu $)
Console.WriteLine("\nHinh b:");
for (int i = 1; i <= n; i++)
{
    for (int j = 1; j <= n - i + 1; j++)
    {
        Console.Write("$ ");
    }
    Console.WriteLine();
}

// Hình c) Tam giác cân
Console.WriteLine("\nHinh c:");
for (int i = 1; i <= n; i++)
{
    // In khoảng trắng bên trái để đẩy dấu * vào giữa
    for (int space = 1; space <= n - i; space++)
    {
        Console.Write("  ");
    }
    // Dòng i có (2 * i - 1) dấu *
    for (int star = 1; star <= 2 * i - 1; star++)
    {
        Console.Write("* ");
    }
    Console.WriteLine();
}