Console.Write("Nhap so giay: ");
int totalSecond = int.Parse(Console.ReadLine()!);

if (totalSecond < 0)
{
    Console.WriteLine("Vui long nhap lai!");
    return;
}
int hh = totalSecond / 3600;
int rem = totalSecond % 3600;
int mm = rem / 60;
int ss = rem % 60;

Console.WriteLine($"{hh:D2}:{mm:D2}:{ss:D2}");