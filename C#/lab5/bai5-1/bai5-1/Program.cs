static bool IsPrime(int n)
{
    if (n < 2) return false;
    for (int i = 2; i * i <= n; i++)
    {
        if (n % i == 0) return false;
    }
    return true;
}

static bool IsAlternatingSign(int[] arr)
{
    if (arr.Length <= 1) return true;
    for (int i = 0; i < arr.Length - 1; i++)
    {
        if (arr[i] == 0 || arr[i + 1] == 0) return false;
        long product = (long)arr[i] * arr[i + 1];
        if (product >= 0) return false; // Cùng dấu nếu > 0
    }
    return true;
}

static void Main()
{
    // 1. Khởi tạo mảng 1 chiều 10 phần tử
    int[] arr = { 5, -2, 7, 4, -9, 11, 3, -6, 8, -1 };

    Console.WriteLine("Mang ban dau: " + string.Join(", ", arr));

    // 2. Tìm phần tử nhỏ nhất
    int min = arr[0];
    foreach (int x in arr)
    {
        if (x < min) min = x;
    }
    Console.WriteLine($"Phan tu nho nhat: {min}");

    // 3. Đảo ngược mảng
    int[] reversed = (int[])arr.Clone();
    int left = 0, right = reversed.Length - 1;
    while (left < right)
    {
        (reversed[left], reversed[right]) = (reversed[right], reversed[left]);
        left++;
        right--;
    }
    Console.WriteLine("Mang dao nguoc: " + string.Join(", ", reversed));

    // 4. Sắp xếp tăng dần và giảm dần
    int[] asc = (int[])arr.Clone();
    Array.Sort(asc);
    Console.WriteLine("Sap xep tang dan: " + string.Join(", ", asc));

    int[] desc = (int[])arr.Clone();
    Array.Sort(desc);
    Array.Reverse(desc);
    Console.WriteLine("Sap xep giam dan: " + string.Join(", ", desc));

    // 5. Tìm phần tử là số nguyên tố
    List<int> primes = new List<int>();
    foreach (int x in arr)
    {
        if (IsPrime(x)) primes.Add(x);
    }
    Console.WriteLine("Cac so nguyen to: " + (primes.Count > 0 ? string.Join(", ", primes) : "Khong co"));

    // 6. Số lượng các số dương liên tiếp nhiều nhất
    int maxConsecutivePos = 0, currentPos = 0;
    foreach (int x in arr)
    {
        if (x > 0)
        {
            currentPos++;
            if (currentPos > maxConsecutivePos) maxConsecutivePos = currentPos;
        }
        else
        {
            currentPos = 0;
        }
    }
    Console.WriteLine($"So luong so duong lien tiep nhieu nhat: {maxConsecutivePos}");

    // 7. Trung bình cộng các phần tử dương
    long sumPos = 0;
    int countPos = 0;
    foreach (int x in arr)
    {
        if (x > 0)
        {
            sumPos += x;
            countPos++;
        }
    }
    if (countPos > 0)
        Console.WriteLine($"Trung binh cong cac so duong: {(double)sumPos / countPos:F2}");
    else
        Console.WriteLine("Khong co so duong nao.");

    // 8. Kiểm tra âm dương đan xen nhau
    Console.WriteLine("Mang co am duong dan xen nhau khong? " + (IsAlternatingSign(arr) ? "Co" : "Khong"));
}