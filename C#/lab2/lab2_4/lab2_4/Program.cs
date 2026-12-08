// Chương trình in ra các số nguyên tố từ 2 - 100

bool check_i;
Console.Write("Danh sach cac so nguyen to tu 2 - 100: ");
// duyệt từ 2 -100
for (int i = 2; i <= 100; i++)
{
    check_i = true; //giả sử i là số nguyên tố
    for (int j = 2; j <= i / 2; j++) //duyệt từ 2-j/2
    {
        if (i % j == 0) // nếu i chia hết cho j thì 
        {
            check_i = false; // kết luận không là nguyên tố 
            break; // thoát khỏi vòng lặp hiện tại 
        }
    }
    if(check_i) // nếu giả sử vẫn đúng -> i là số nguyên tố 
    Console.Write("{0}", i);
}