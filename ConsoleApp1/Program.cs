//There is a bookshop with a collection of books.
//Book has book name, author name and ISBN number as attributes.
//Write a simple program to get the books by the author's name.
//Use C# data structures to store the data. No need to connect to the database. 

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            BookRepository repo = new BookRepository();

            // Seed some data
            repo.AddBook(new BooksModel { BookNmae = "Book1", AuthorName = "Author1", ISBNNumbee = 1 });
            repo.AddBook(new BooksModel { BookNmae = "Book2", AuthorName = "Author2", ISBNNumbee = 2 });
            repo.AddBook(new BooksModel { BookNmae = "Book3", AuthorName = "Author3", ISBNNumbee = 3 });
            repo.AddBook(new BooksModel { BookNmae = "Book4", AuthorName = "Author4", ISBNNumbee = 4 });
            repo.AddBook(new BooksModel { BookNmae = "Book5", AuthorName = "Author5", ISBNNumbee = 5 });

            Console.WriteLine("Enter Author Name to search books:");
            string authorName = Console.ReadLine();

            var booksByAuthor = repo.GetBooksByAuthor(authorName);

            if (booksByAuthor.Any())
            {
                Console.WriteLine($"\nBooks by {authorName}:");
                foreach (var book in booksByAuthor)
                {
                    Console.WriteLine($"- {book.BookNmae} (ISBN: {book.ISBNNumbee})");
                }
            }
            else
            {
                Console.WriteLine($"No books found for author '{authorName}'.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
