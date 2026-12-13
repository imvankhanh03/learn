// một số thao tác về mảng 1 chiều 

// khai báo và khởi tạo mảng 1 chiều
int[] m = { 5, 8, 3, 0, 2, 1, 7, 8 };
// duyệt mảng và in dữ liệu
Console.Write("Cac phan tu cua mang: ");
for(int i = 0; i < m.Length; i++)
{
    Console.Write(" {0}", m[i]);
}
// phần tử lớn nhất
int max = m[0];
for(int i = 0; i < m.Length; i++)
{
    if (max < m[i])
        max = m[i];
}
Console.WriteLine("\n Phan tu lon nhat: " + max);
// kiểm tra mảng có đối xứng không 
bool kt = true;
for(int i = 0; i < m.Length / 2; i++)
{
    if (m[i] != m[m.Length] - 1 - i)
    {
        kt = false;
        break;
    }
}
if(kt)
{
    Console.WriteLine("Mang doi xung");
}
else
{
    Console.WriteLine("Mang khong doi xung");
}