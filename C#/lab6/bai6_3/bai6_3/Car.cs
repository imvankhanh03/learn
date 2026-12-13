using System;
using System.Collections.Generic;
using System.Text;

namespace bai6_3
{
    internal class Car
    {
        public string Name { get; set; } = "";
        public string Color { get; set; } = "";

        public override string ToString()
        {
            return $"Name: {Name} | Color: {Color}";
        }
    }
}
