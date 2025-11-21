using CleanNotes.Api.Models;

namespace CleanNotes.Api.Data
{
    public class BookStoreContext
    {
        public List<Book> Books { get; set; }
        public BookStoreContext() {
            Books = new List<Book>()
            {
                new Book() 
                {
                    ID = 101,
                    Title = "Maths",
                    Author = "Ashutosh",
                    Price = 100M
                },
                new Book()
                {
                    ID = 101,
                    Title = "Science",
                    Author = "Ashutosh",
                    Price = 100M
                }

            };


        }
    }
}
