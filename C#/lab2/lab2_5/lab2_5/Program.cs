// Tính tổng các số chẵn và không chia hết cho 3 từ 1 - 100
// khai báo biến tổng 
int sum = 0;
// duyệt từ 1 - 100
for (int i = 1; i <= 100; i++)
{
    if (i % 2 == 0 && i % 3 != 0)
    {
        sum += i;
    }
}

// in kết quả 
Console.WriteLine("Tong cac so chan khong chia het cho 3 tu 1 - 100 la {0}", sum);