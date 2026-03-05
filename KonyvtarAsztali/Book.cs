using System;
using System.Collections.Generic;
using System.Text;

namespace KonyvtarAsztali
{
    public class Book
    {
        public Book(long id, string title, string author, int publishYear, int pageCount)
        {
            Id = id;
            Title = title;
            Author = author;
            PublishYear = publishYear;
            PageCount = pageCount;
        }

        public long Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublishYear { get; set; }
        public int PageCount { get; set; }

    }
}
