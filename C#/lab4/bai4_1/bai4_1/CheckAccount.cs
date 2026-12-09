using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace bai4_1
{
    internal class CheckAccount : Account
    {
        public double FeeTransfer { get; set; }

        public CheckAccount(double balance, double feeTransfer) : base(balance)
        {
            FeeTransfer = feeTransfer >= 0 ? feeTransfer : 0;
        }

        public override void Deposit(double money)
        {
            if (money <= 0)
            {
                Console.WriteLine("So tien gui phai lon hon 0.");
                return;
            }

            // Kiểm tra sau khi cộng tiền gửi có đủ trả phí giao dịch không
            if (balance + money < FeeTransfer)
            {
                Console.WriteLine($"[CheckAccount] So du khong du de tra phi giao dich {FeeTransfer:N0}.");
                return;
            }

            balance = balance + money - FeeTransfer;
            Console.WriteLine($"[CheckAccount] Gui {money:N0}, tru phi {FeeTransfer:N0}. So du: {balance:N0}");
        }

        public override void WithDraw(double money)
        {
            if (money <= 0)
            {
                Console.WriteLine("So tien rut phai lon hon 0.");
                return;
            }

            double totalNeeded = money + FeeTransfer;
            if (totalNeeded > balance)
            {
                Console.WriteLine($"[CheckAccount] Khong du tien (can {totalNeeded:N0} gom ca phi {FeeTransfer:N0}). So du: {balance:N0}");
                return;
            }

            balance -= totalNeeded;
            Console.WriteLine($"[CheckAccount] Rut {money:N0}, tru phi {FeeTransfer:N0}. So du: {balance:N0}");
        }

        public override double GetBalance()
        {
            if (balance < FeeTransfer)
            {
                Console.WriteLine($"[CheckAccount] Khong du so du de tra phi van tin {FeeTransfer:N0}.");
                return balance;
            }
            balance -= FeeTransfer;
            return balance;
        }
    }
}
