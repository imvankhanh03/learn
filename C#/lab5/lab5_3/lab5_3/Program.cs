using lab5_3;

// khởi tạo đối tượng sinh viên với 3 sinh viên với mỗi sinh viên gồm 2 điểm 
Student st = new Student(3, 2);
// sử dụng chỉ mục để truy cập vào thành phần mảng của lớp 
st[0] = "Th";
st[0, 0] = 9;
st[0, 1] = 6.5;

st[1] = "Kh";
st[1, 0] = 5;
st[1, 1] = 7.5;

st[2] = "Ng";
st[2, 0] = 10;
st[2, 1] = 9.5;
// in ra thông tin 
Console.WriteLine("Thong tin sinh vien: ");
for(int i = 0; i < 3; i++)
{
    Console.WriteLine("Ho va ten: " + st[i]);
    Console.Write("Diem: ");
    for(int j = 0; j < 2; j++)
    {
        Console.Write(st[i, j] + ",");
    }
    Console.WriteLine();
}