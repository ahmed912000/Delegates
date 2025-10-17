using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    public class BookFunctions
    {
        public static string GetTitle(Book b)
        {
            return b.Title;
        }
        public static string GetAuthors(Book b)
        {
            string auth = null;
            foreach (string a in b.Authors)
            {
                auth += a + "\n";
            }
            return auth;
        }
        public static string GetPrice(Book b)
        {
            return  b.Price.ToString();
        }
    }
}
