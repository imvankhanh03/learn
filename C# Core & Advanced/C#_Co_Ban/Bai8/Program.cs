//Bài 8: Thao tác mảng số nguyên
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nhập số phần tử N: ");
int n = int.Parse(Console.ReadLine()!);
int[] arr = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"arr[{i}] = ");
    arr[i] = int.Parse(Console.ReadLine()!);
}

// 1. Tổng các số lẻ ở vị trí chẵn (index 0, 2, 4...)
int tongLeViTriChan = 0;
for (int i = 0; i < n; i += 2)
{
    if (arr[i] % 2 != 0) tongLeViTriChan += arr[i];
}
Console.WriteLine($"Tổng số lẻ ở vị trí chẵn: {tongLeViTriChan}");

// 2. Đếm số lần xuất hiện của X
Console.Write("Nhập số X cần tìm: ");
int x = int.Parse(Console.ReadLine()!);
int dem = 0;
foreach (int item in arr)
{
    if (item == x) dem++;
}
Console.WriteLine(dem > 0 ? $"Số {x} xuất hiện {dem} lần." : $"Không tìm thấy {x}.");

// 3. Đảo ngược mảng không dùng Array.Reverse()
for (int i = 0; i < n / 2; i++)
{
    int temp = arr[i];
    arr[i] = arr[n - 1 - i];
    arr[n - 1 - i] = temp;
}
Console.WriteLine("Mảng sau khi đảo ngược: " + string.Join(", ", arr));