// In tháp số đối xứng (10 dòng)

int n = 10;

for (int i = 1; i <= n; i++)
{
    // 1. Khoảng trắng căn giữa
    Console.Write(new string(' ', (n - i) * 2));

    // 2. Nửa tăng dần (gồm cả đỉnh)
    for (int j = 0; j < i; j++)
    {
        Console.Write($"{(i + j) % 10} ");
    }

    // 3. Nửa giảm dần
    for (int j = i - 2; j >= 0; j--)
    {
        Console.Write($"{(i + j) % 10} ");
    }

    Console.WriteLine();
}