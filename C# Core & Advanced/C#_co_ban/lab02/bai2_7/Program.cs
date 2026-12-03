// in hình tháp số đối xứng (10 dòng)

int n = 10;

for (int i = 1; i <= n; i++)
{
    // 1. In khoảng trắng canh lề bên trái
    for (int space = 1; space <= n - i; space++)
    {
        Console.Write("  ");
    }

    // 2. In nửa bên trái (tăng dần, lấy % 10)
    for (int j = 0; j < i; j++)
    {
        int num = (i + j) % 10;
        Console.Write(num + " ");
    }

    // 3. In nửa bên phải (giảm dần, lấy % 10)
    for (int j = i - 2; j >= 0; j--)
    {
        int num = (i + j) % 10;
        Console.Write(num + " ");
    }

    Console.WriteLine();
}