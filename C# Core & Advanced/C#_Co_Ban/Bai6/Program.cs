//Bài 6: Vẽ tam giác sao vuông cân và tam giác sao cân
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nhập chiều cao h: ");
if (!int.TryParse(Console.ReadLine(), out int h) || h <= 0) return;

Console.WriteLine("--- Tam giác vuông cân ---");
for (int i = 1; i <= h; i++)
{
    for (int j = 1; j <= i; j++)
        Console.Write("* ");
    Console.WriteLine();
}

Console.WriteLine("\n--- Tam giác cân ---");
for (int i = 1; i <= h; i++)
{
    for (int space = 1; space <= h - i; space++)
        Console.Write(" ");
    for (int star = 1; star <= 2 * i - 1; star++)
        Console.Write("*");
    Console.WriteLine();
}