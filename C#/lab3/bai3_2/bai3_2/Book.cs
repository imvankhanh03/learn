using System;
using System.Collections.Generic;
using System.Text;

namespace bai3_2
{
    internal class Book
    {
        public string author;
        public int pages;
        public string isbn;
        public string title;
        public int currenPage;

        // Constructor mặc định: thiết lập currentPage = 1
        public Book()
        {
            author = "";
            pages = 1;
            isbn = "";
            title = "";
            currenPage = 1;
        }

        // Constructor đầy đủ tham số 
        public Book(string author, int pages, string isbn, string title, int currenPage)
        {
            this.author = author;
            this.pages = pages;
            this.isbn = isbn;
            this.title = title;
            this.currenPage = (currenPage >= 1 && currenPage <= this.pages) ? currenPage : 1;
        }

        // lật tới (tăng trang)
        public void flipPageForward()
        {
            if (currenPage < pages)
            {
                currenPage++;
            }
            else
            {
                Console.WriteLine("Dang o trang cuoi cung, khong the lat toi nua!");
            }
        }
        // lật lùi (giảm trang)
        public void flipPageBackward()
        {
            if (currenPage > 1)
            {
                currenPage--;
            }
            else
            {
                Console.WriteLine("Dang o trang dau tien, khong the lat lui nua!");
            }
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"[{title}] - Tac gia: {author} | ISBN: {isbn} | Trang: {currenPage}/{pages}");
        }
    }
}
