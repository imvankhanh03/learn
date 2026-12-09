using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_1
{
    internal class Account
    {
        protected double balance;
        public Account(double initialize)
        {
            if(initialize < 0)
            {
                Console.WriteLine("So tien ban dau khong hop le, mac dinh gan ve 0.");
                balance = 0;
            }
            else
            {
                balance = initialize;
            }
        }
        public virtual void Deposit(double money)
        {
            if(money <= 0)
            {
                Console.WriteLine("So tien gui phai lon hon 0.");
                return;
            }
            balance += money;
            Console.WriteLine($"[Account] Gui {money:N0} thanh cong. So tien hien tai: {balance:N0}");
        }
        public virtual void WithDraw(double money)
        {
            if(money <= 0)
            {
                Console.WriteLine("So tien rut phai lon hon 0.");
                return;
            }
            if(money > balance)
            {
                Console.WriteLine($"[Account] Khong du tien co de rut {money:N0}. So du hien tai: {balance:N0}");
                return;
            }
            balance -= money;
            Console.WriteLine($"[Account] Rut {money:N0} thanh cong. So du hien tai: {balance:N0}");
        }
        public virtual double GetBalance()
        {
            return balance;
        }
    }
}
