//Bài 10: Từ khóa ref và out
Console.OutputEncoding = System.Text.Encoding.UTF8;

static void HoanVi(ref int a, ref int b)
{
    int temp = a;
    a = b;
    b = temp;
}

static bool GiaiPhuongTrinhBacNhat(double a, double b, out double nghiem)
{
    if (a == 0)
    {
        nghiem = 0; // Bắt buộc phải gán giá trị cho biến out trước khi thoát hàm
        return false;
    }
    nghiem = -b / a;
    return true;
}

// Test HoanVi (ref yêu cầu biến phải có giá trị trước khi truyền vào)
int x = 10, y = 25;
HoanVi(ref x, ref y);
Console.WriteLine($"Sau hoán vị: x = {x}, y = {y}");

// Test GiaiPhuongTrinhBacNhat (out không cần khởi tạo giá trị trước)
if (GiaiPhuongTrinhBacNhat(2, -6, out double kq))
    Console.WriteLine($"Phương trình có nghiệm duy nhất: x = {kq}");
else
    Console.WriteLine("Phương trình vô nghiệm hoặc vô số nghiệm.");