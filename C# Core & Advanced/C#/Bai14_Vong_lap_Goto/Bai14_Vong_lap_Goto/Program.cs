static void Main(string[] args)
{
    int a = 2;
    switch (a)
    {
        case 1:             // label case 1
            Console.WriteLine("Case 1");
            break;
        case 2:             // label case 2
            Console.WriteLine("Case 2");
            goto case 1;    // dịch chuyển tới label case 1
            break;          // Đoạn code này thừa vì sẽ không bao giờ thực thi
        case 3:             // label case 3
            Console.WriteLine("Case 3");
            break;
    }
    Console.ReadKey();
}
