
using static lab3.Form1;
namespace BookstoreTest;

[TestClass]
public class Books
{
    [TestMethod]
    public void TestBookCreation()
    {
        Book book = new Book { Title = "The Great Gatsby", Author = "F. Scott Fritzgeral"};
        Assert.AreEqual("The Great Gatsby", book.Title);
        Assert.AreEqual("F. Scott Fritzgeral", book.Author);
    }

    [TestMethod]
    public void TestMagazineCreation()
    {
        Magazine magazine = new Magazine { Title = "National Geographic", IssueNumber = 2023 };
        Assert.AreEqual("National Geographic", magazine.Title);
        Assert.AreEqual(2023, magazine.IssueNumber);
    }
    [TestMethod]
    public void TestEbooksCreation()
    {
        Ebooks ebook = new Ebooks { Title = "Digital Forest", Author = "Dan Brown", Size = 1.5 };
        Assert.AreEqual("Digital Forest", ebook.Title);
        Assert.AreEqual("Dan Brown", ebook.Author);
        Assert.AreEqual(1.5, ebook.Size);
    }
}
