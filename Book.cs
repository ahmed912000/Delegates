using System.Text;

namespace Delegates;
public delegate string BookDelegate(Book book);
public class Book
{

    public string ISBN { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public DateTime PublicationDate { get; set; }
    public decimal Price { get; set; } 
    public Book(string iSBN, string title, string[] authors, DateTime publicationDate, decimal price)
    {
       ISBN = iSBN;
        Title = title;
        Authors = authors;
        PublicationDate = publicationDate;
        Price = price;
    }
    public override string ToString()
    {
        string auth = null;
        foreach (string a in Authors) {
            auth += a+" ";
        }
        return $"The title: {Title}, The ISBN: {ISBN}, Publication Date: {PublicationDate}, the Price: {Price}, The Author/s: {auth}  ";
    }
}
