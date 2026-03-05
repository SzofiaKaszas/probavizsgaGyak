using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace KonyvtarAsztali
{
    public class Statistics
    {
        public List<Book> books = new List<Book>();

        public Statistics()
        {
            getBooks();
        }

        public void getBooks()
        {
            string connStr = "Server=localhost;Port=3306;Database=books;User Id=root;Password=;";

            var conn = new MySqlConnection(connStr);
            conn.Open();

            string sql = "SELECT id, title, author, publish_year, page_count FROM books";
            var cmd = new MySqlCommand(sql, conn);

            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64("id");
                string title = reader.GetString("title");
                string author = reader.GetString("author");
                int publishYear = reader.GetInt32("publish_year");
                int pageCount = reader.GetInt32("page_count");
                books.Add(new Book(id, title, author, publishYear, pageCount));
            }
        }
    }
}
