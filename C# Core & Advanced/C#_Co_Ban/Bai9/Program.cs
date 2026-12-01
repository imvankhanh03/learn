//Bài 9: Kiểm tra chuỗi đối xứng (Palindrome)
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Nhập chuỗi cần kiểm tra: ");
string input = Console.ReadLine() ?? "";
string chuanHoa = input.Trim().ToLower();

bool doiXung = true;
for (int i = 0; i < chuanHoa.Length / 2; i++)
{
    if (chuanHoa[i] != chuanHoa[chuanHoa.Length - 1 - i])
    {
        doiXung = false;
        break;
    }
}

Console.WriteLine(doiXung ? $"\"{input}\" LÀ chuỗi đối xứng." : $"\"{input}\" KHÔNG phải chuỗi đối xứng.");