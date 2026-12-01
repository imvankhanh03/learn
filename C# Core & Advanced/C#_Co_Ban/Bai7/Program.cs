//Bài 7: Game Đoán số (Random & do-while)
Console.OutputEncoding = System.Text.Encoding.UTF8;

Random rand = new Random();
int soBiMat = rand.Next(1, 101); // Sinh số ngẫu nhiên từ 1 đến 100
int soDoan, soLanDoan = 0;

Console.WriteLine("=== GAME ĐOÁN SỐ (1 - 100) ===");
do
{
    Console.Write("Nhập số bạn đoán: ");
    if (!int.TryParse(Console.ReadLine(), out soDoan))
    {
        Console.WriteLine("Vui lòng nhập số nguyên!");
        continue;
    }

    soLanDoan++;
    if (soDoan > soBiMat)
        Console.WriteLine("Số bạn đoán LỚN hơn rồi!");
    else if (soDoan < soBiMat)
        Console.WriteLine("Số bạn đoán NHỎ hơn rồi!");
    else
        Console.WriteLine($"Chúc mừng! Bạn đoán trúng số {soBiMat} sau {soLanDoan} lần.");

} while (soDoan != soBiMat);