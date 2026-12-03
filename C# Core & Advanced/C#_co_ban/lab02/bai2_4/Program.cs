// in các số có tổng 3 chữ số là chẵn từ 100-999
for (int i = 100; i <= 999; i++)
{
    int Tram = i / 100;
    int Chuc = (i / 10) % 10;
    int DonVi = i % 10;

    if ((Tram + Chuc + DonVi) % 2 == 0)
    {
        Console.Write(i + " ");
    }
}