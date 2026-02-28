using System.Data.Entity;

namespace lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Author
        {
            public int AuthorID { get; set; }

            public string Name { get; set; }

            public virtual ICollection<Book> Books { get; set; }
        }

        public class Book
        {
            public int BookID { get; set; }

            public string Title { get; set; }

            public int AuthorID { get; set; }

            public virtual Author Author { get; set; }
        }

        public void AddAuthorWithBook(string authorName, string bookTitle)
        {
            using (var context = new BookstoreContext())
            {
                var author = new Author { Name = authorName };
                var book = new Book { Title = bookTitle, Author = author };

                context.Authors.Add(author);
                context.Books.Add(book);
                context.SaveChanges();
            }
        }

        public List<string> GetBooksWithAuthors()
        {
            using (var context = new BookstoreContext())
            {
                var booksWithAuthors = context.Books
                    .Include(b => b.Author)
                    .Select(b => $"{b.Title} by {b.Author.Name}")
                    .ToList();
                return booksWithAuthors;
            }

        }

        public void UpdateBookAndAuthor(int bookId, string newTitle, string newAuthorName)
        {
            using (var context = new BookstoreContext())
            {
                var book = context.Books
                    .Include(b => b.Author)
                    .FirstOrDefault(b => b.BookID == bookId);
                if (book != null)
                {
                    book.Title = newTitle;

                    // 2. Defensive check: If the relationship is null, fix it
                    if (book.Author != null)
                    {
                        book.Author.Name = newAuthorName;
                    }
                    else
                    {
                        // This creates a new Author if the link was broken/missing
                        book.Author = new Author { Name = newAuthorName };
                    }

                    context.SaveChanges();
                }
                else
                {
                    MessageBox.Show("Book ID not found in database.");
                }
            }
        }

        public void DeleteBook(int bookId)
        {
            using (var context = new BookstoreContext())
            {

                var book = context.Books.FirstOrDefault(b => b.BookID == bookId);

                if (book != null)
                {
                    context.Books.Remove(book);
                    context.SaveChanges();
                    MessageBox.Show("Book deleted successfully!");
                }
                else
                {
                    MessageBox.Show("Book ID not found.");
                }
            }
        }

        public List<string> SearchBooksByAuthor(string authorName)
        {
            using (var context = new BookstoreContext())
            {
                return context.Books
                    .Include(b => b.Author)

                    .Where(b => b.Author.Name.Contains(authorName))
                    .Select(b => $"{b.Title} (ID: {b.BookID}) by {b.Author.Name}")
                    .ToList();
            }
        }


        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            var books = GetBooksWithAuthors();
            listBoxBooks.DataSource = books;
        }



        private void btnAddBook_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthorName.Text) || string.IsNullOrWhiteSpace(txtBookTitle.Text))
            {
                MessageBox.Show("Please enter both an Author and a Book title.");
                return;
            }

            AddAuthorWithBook(txtAuthorName.Text, txtBookTitle.Text);
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            int bookId = int.Parse(txtBookID.Text);
            UpdateBookAndAuthor(bookId, txtBookTitle.Text, txtAuthorName.Text);
            MessageBox.Show("Book and Author updated successfully!");
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBookID.Text, out int id))
            {
                DeleteBook(id);
                btnShowBooks_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric Book ID.");
            }
        }

        private void btnSearchAuthor_Click(object sender, EventArgs e)
        {
            string searchName = txtAuthorName.Text;

            if (!string.IsNullOrWhiteSpace(searchName))
            {
                var results = SearchBooksByAuthor(searchName);
                listBoxBooks.DataSource = results;

                if (results.Count == 0)
                {
                    MessageBox.Show("No books found for this author.");
                }
            }
            else
            {
                MessageBox.Show("Please enter an author name to search.");
            }
        }
    }
}
