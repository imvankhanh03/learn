using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_3
{
    internal class Person
    {
        public string Name { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string EmailAddress { get; set; } = "";

        public override string ToString()
        {
            return $"{GetType().Name} - Name: {Name}, Email: {EmailAddress}";
        }
    }
}
