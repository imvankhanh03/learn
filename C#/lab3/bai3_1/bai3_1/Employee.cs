using System;
using System.Collections.Generic;
using System.Text;

namespace bai3_1
{
    internal class Employee
    {
        public int id;
        public string name;
        public int yearOfBirth;
        public double salaryLevel;
        public static double basicSalary; // Dùng chung cho mọi đối tượng Employee

        public Employee(int id, string name, int yearOfBirth, double salaryLevel)
        {
            this.id = id;
            this.name = name;
            this.yearOfBirth = yearOfBirth;
            this.salaryLevel = salaryLevel;
        }

        public double GetIncome()
        {
            return salaryLevel * basicSalary;
        }

        public void Display()
        {
            Console.WriteLine($"ID: {id} | Ten: {name} | Nam sinh: {yearOfBirth} | Luong co ban: {basicSalary:N0} | Thu nhap: {GetIncome():N0}");
        }
    }
}
