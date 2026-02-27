using static lab3.Form1;
namespace BookstoreTest;

[TestClass]
public class PolymorphismTests
{
    [TestMethod]
    public void TestPolymorphism_GetInfo_Method()
    {
        Book[] bookCollection = new Book[]
        {
            new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" },
            new Magazine { Title = "National Geographic", IssueNumber = 2023 },
            new Ebooks { Title = "Digital Forest", Author = "Dan Brown", Size = 1.5 }
        };

        Assert.AreEqual("The Great Gatsby by F. Scott Fitzgerald", bookCollection[0].GetInfo());
        Assert.AreEqual("National Geographic - Issue 2023", bookCollection[1].GetInfo());
        Assert.AreEqual("Digital Forest Size = 1.5 mb", bookCollection[2].GetInfo());
    }

    //Task2

    [TestMethod]
    [ExpectedException(typeof(InvalidCastException))]
    public void TestInvalidMagazineCreation()
    {
        Magazine magazine = new Magazine { Title = "Tech Weekly", Author = "John Doe", IssueNumber = 45 };

    }

    //Tasl 3

    [TestMethod]
    [ExpectedException(typeof(InvalidCastException))]
    public void Book_EmptyTitle_ShouldThrowException()
    {
        Book book = new Book { Title = "", Author = "F. Scott Fritzgeral" };
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidCastException))]
    public void Book_WhitespaceTitle_ShouldThrowException()
    {
        Book book = new Book { Title = "   ", Author = "F. Scott Fritzgeral" };
    }
     [TestMethod]
     [ExpectedException(typeof(InvalidCastException))]
     public void Magazine_NegativeIssueNumber_ShouldFail()
     {
         Magazine magazine = new Magazine { Title = "Tech Weekly", IssueNumber = -1 };
     }

    [TestMethod]
    [ExpectedException(typeof(InvalidCastException))]
    public void TextBook_EmptySubject_ShouldThrowException()
    {
        TextBook textbook = new TextBook { Title = "Computer Science 101", Subject = "" };
    }

}
