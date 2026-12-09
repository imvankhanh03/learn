using bai4_1;

Console.WriteLine("Test Account");
Account acc = new Account(1_000_000);
acc.Deposit(500_000);
acc.WithDraw(300_000);
acc.WithDraw(5_000_000); // lỗi vượt số dư
Console.WriteLine($"So du cuoi Account: {acc.GetBalance():N0}\n");

Console.WriteLine("Test Saving Account");
SavingAccount saving = new SavingAccount(10_000_000, 0.06);
Console.WriteLine($"Tien lai (rate = {saving.Rate}): {saving.GetInterest():N0}\n");

Console.WriteLine("Test Check Account");
CheckAccount check = new CheckAccount(2_000_000, 5_000);
check.Deposit(1_000_000);
check.WithDraw(500_000);
double current = check.GetBalance();
Console.WriteLine($"So du CheckAccount sau khi goi GetBalace(): {current:N0}");