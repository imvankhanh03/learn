// in số từ 100-999 có tổng 3 số là chẵn 
for (int i = 100; i <= 999; i++)
{
    int a = i / 100;
    int b = (i / 10) % 10;
    int c = i % 10;

    if ((a + b + c) % 2 == 0)
    {
        Console.Write($"{i} ");
    }
}

Console.WriteLine();