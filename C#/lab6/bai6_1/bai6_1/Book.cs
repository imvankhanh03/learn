using System;
using System.Collections.Generic;
using System.Text;

namespace bai6_1
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Publisher { get; set; } = "";
        public int Year { get; set; }
        public double Price { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Title} | Tac gia: {Author} | NXB: {Publisher} | Nam: {Year} | Gia: {Price:N0}";
        }
    }
}
