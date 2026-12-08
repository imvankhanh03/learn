using System;
using System.Collections.Generic;
using System.Text;

namespace lab3_1
{
    internal class Car
    {
        // khai báo các trường với phạm vi public
        public string make;
        public string model;
        public string color;
        public int year;
        // định nghĩa phương thức Start và Stop
        public void Start()
        {
            System.Console.WriteLine(model + "khoi dong");
        }

        public void Stop()
        {
            System.Console.WriteLine(model + "dung");
        }

    }
}
