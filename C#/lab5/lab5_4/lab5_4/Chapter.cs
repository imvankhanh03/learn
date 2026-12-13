using System;
using System.Collections.Generic;
using System.Text;

namespace lab5_4
{
    internal class Chapter
    {
        private string name;
        public string content;
        // constructor không tham số
        public Chapter()
        {
            name = "";
            content = "";
        }
        // constructor có tham số 
        public Chapter(string name, string content)
        {
            this.name = name;
            this.content = content;
        }
        // định nghĩa các thuộc tính
        public string Name
        {
            get { return content; }
            set { content = value; }
        }
        // ghi đè phương thức tostring 
        public override string ToString()
        {
            return name + "\n" + content;
        }
    }
}
