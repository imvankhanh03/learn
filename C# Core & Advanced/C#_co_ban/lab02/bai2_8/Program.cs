using System.Globalization;

Console.Write("Nhap so tien gui (VND): ");
double initialDeposit = double.Parse(Console.ReadLine());

Console.Write("Nhap lai suat nam (%): ");
double annualRate = double.Parse(Console.ReadLine());

Console.Write("Nhap so thang gui: ");
int months = int.Parse(Console.ReadLine());

double monthlyRate = (annualRate / 12.0) / 100.0;
double currentBalance = initialDeposit;
double totalInterest = 0;

for (int m = 1; m <= months; m++)
{
    double monthlyInterest = currentBalance * monthlyRate;
    currentBalance += monthlyInterest;
    totalInterest += monthlyInterest;
}

// Định dạng số có dấu phẩy ngăn cách hàng nghìn
CultureInfo culture = CultureInfo.InvariantCulture;
Console.WriteLine($"Tien lai cuoi ky: {totalInterest.ToString("#,##0.##", culture)}");
Console.WriteLine($"So du cuoi ky:   {currentBalance.ToString("#,##0.##", culture)}");