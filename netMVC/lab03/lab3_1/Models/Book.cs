using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace lab3_1.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public string Image { get; set; } = string.Empty;
        public float Price { get; set; }
        public int TotalPage { get; set; }
        public string Sumary { get; set; } = string.Empty;

        // Danh sách các cuốn sách
        public List<Book> GetBookList()
        {
            List<Book> books = new List<Book>
            {
                new Book()
                {
                    Id = 1,
                    Title = "Chí Phèo",
                    AuthorId = 1,
                    GenreId = 2,
                    Image = "/images/products/b1.jpg",
                    Price = 500000,
                    Sumary = "Tác phẩm tiêu biểu của nhà văn Nam Cao.",
                    TotalPage = 250
                },
                new Book()
                {
                    Id = 2,
                    Title = "Tắt đèn",
                    AuthorId = 2,
                    GenreId = 2,
                    Image = "/images/products/b1.jpg",
                    Price = 420000,
                    Sumary = "Tiểu thuyết hiện thực nổi tiếng của Ngô Tất Tố.",
                    TotalPage = 220
                },
                new Book()
                {
                    Id = 3,
                    Title = "Tôi tài giỏi, bạn cũng thế",
                    AuthorId = 3,
                    GenreId = 3,
                    Image = "/images/products/b1.jpg",
                    Price = 350000,
                    Sumary = "Sách kỹ năng và phương pháp học tập.",
                    TotalPage = 310
                },
                new Book()
                {
                    Id = 4,
                    Title = "Đường xưa mây trắng",
                    AuthorId = 4,
                    GenreId = 3,
                    Image = "/images/products/b1.jpg",
                    Price = 480000,
                    Sumary = "Tác phẩm viết về cuộc đời Đức Phật.",
                    TotalPage = 400
                }
            };
            return books;
        }

        // Chi tiết một cuốn sách theo id
        public Book? GetBookById(int id)
        {
            Book? book = this.GetBookList().FirstOrDefault(b => b.Id == id);
            return book;
        }

        // SelectListItem Authors
        public List<SelectListItem> Authors { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "1", Text = "Nam cao" },
            new SelectListItem { Value = "2", Text = "Ngô Tất Tố" },
            new SelectListItem { Value = "3", Text = "Adamkhoom" },
            new SelectListItem { Value = "4", Text = "Thiền sư Thích Nhất Hạnh" }
        };

        // SelectListItem Genres
        public List<SelectListItem> Genres { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "1", Text = "Truyện tranh" },
            new SelectListItem { Value = "2", Text = "Văn học đương đại" },
            new SelectListItem { Value = "3", Text = "Phật học phổ thông" },
            new SelectListItem { Value = "4", Text = "Truyền cười" }
        };
    }
}