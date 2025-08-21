using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class BookRepository
    {
        private readonly List<BooksModel> _books = new List<BooksModel>();

        public void AddBook(BooksModel book)
        {
            _books.Add(book);
        }

        public IEnumerable<BooksModel> GetBooksByAuthor(string authorName)
        {
            return _books
                .Where(b => b.AuthorName.Equals(authorName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
