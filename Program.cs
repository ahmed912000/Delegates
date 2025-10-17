namespace Delegates;
internal class Program
{   // User Defined Delegate 
    public delegate string BookInfoDelegate(Book b);

    static void Main(string[] args)
    {

        string ISBN = "123";
        string BookTitle = "C#_Delegates";
        string[] Authors = { "Ahmed", "Omar" };
        DateTime PublicationDate= DateTime.Now;
        decimal Price = 5000m;
        Book b = new Book(ISBN, BookTitle, Authors, PublicationDate, Price);
        BookInfoDelegate del = BookFunctions.GetAuthors;
        del += BookFunctions.GetTitle;
        del += BookFunctions.GetPrice;

        //Built in Delegates
        Func<Book, string> TitleOfThisBook = BookFunctions.GetTitle;
        Console.WriteLine(TitleOfThisBook(b));
        Func<Book, string> PriceOfThisBook = BookFunctions.GetPrice;
        Console.WriteLine(PriceOfThisBook(b));
        Func<Book,string> AuthorsOfThisBook = BookFunctions.GetAuthors;
        Console.WriteLine(AuthorsOfThisBook(b));

        //Delegate with anonymous method
        var GetISBNOFBook = delegate (Book b)
        {
            return b.ISBN;
        };
        Console.WriteLine(GetISBNOFBook(b));

        //Delegate with Lamda expression
        Func<Book, string> GetPublicationDate = b => b.PublicationDate.ToString();
        Console.WriteLine(GetPublicationDate(b));
        Console.WriteLine("------------------------------------------------------");

        List<Book> Books = [b, new Book("456", "OOP", ["Ali", "Mohamed"], DateTime.Now, 2000m),
            new Book("789", "DS", ["Sara", "Ramy"], DateTime.Today, 3000m)];

        Console.WriteLine("#######################################################");
        
        Func<Book, string> DelToFunc = new Func<Book, string>(del);
        LibraryEngine.ProcessBooks(Books, DelToFunc);
        del -= BookFunctions.GetPrice;
        DelToFunc = new Func<Book, string>(del);
        del = BookFunctions.GetTitle;
        DelToFunc = new Func<Book, string>(del);
        LibraryEngine.ProcessBooks(Books, DelToFunc);

        Console.WriteLine("\n###### TITLES ######");
        LibraryEngine.ProcessBooks(Books, TitleOfThisBook);
        Console.WriteLine("\n###### Prices ######");
        LibraryEngine.ProcessBooks(Books, PriceOfThisBook);
        Console.WriteLine("\n###### Authors List ######");
        LibraryEngine.ProcessBooks(Books, AuthorsOfThisBook);
    }



    

}
