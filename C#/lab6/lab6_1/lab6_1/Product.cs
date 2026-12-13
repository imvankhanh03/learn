using System;
using System.Collections.Generic;
using System.Text;

namespace lab6_1
{
    internal class Product
    {
        // khai báo 
        string name;
        double cost;
        int onhand;
        // constructor
        public Product(string n, double c, int h)
        {
            name = n;
            cost = c;
            onhand = h;
        }
        // ghi đè phương thức 
        public override string ToString()
        {
            return String.Format("{0, -10}Cost: {1,6:C} On hand: {2}", name, cost, onhand);
        }
    }
}
