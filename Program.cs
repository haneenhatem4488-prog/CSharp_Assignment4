namespace Assignment4__
{
    internal class Program
    {
        //rest of assignment3
        #region Q09
        //static bool TryGetPrice(string title, out double price)
        //{
        //    if(title== "Clean Code")
        //    {
        //        price = 25.5;
        //        return true;
        //    }
        //    else
        //    {
        //        price= 0;
        //        return false;
        //    }
        //}
        #endregion
        #region Q10
        //public static void PrintBookInfo(string title, int pages = 300)
        //{
        //    Console.WriteLine(title +" " +pages);
        //}
        #endregion
        #region Q11
        //public static void PrintBookInfo(string title, int pages = 300)
        //{
        //    Console.WriteLine(title + " " + pages);
        //}
        #endregion
        #region Q12
        //public static void PrintAllTitles(params string[] titles)
        //{
        //    foreach (string title in titles)
        //    {
        //        Console.WriteLine(title);
        //    }
        //}
        #endregion
        //Assignment 4
        #region Q04
        //public Enum Genre
        //{
        //    fiction,
        //    nonFiction,
        //    science
        //}
        //class book
        //{
        //    public Genre BookGenre { get; set; }
        //}
        #endregion
        static void Main(string[] args)
        {
            //rest of assignment3
            #region Q09
            //if (TryGetPrice("Clean Code", out double BookPrice))
            //  Console.WriteLine(BookPrice);
            #endregion
            #region Q10
            //PrintBookInfo("c#");
            //PrintBookInfo("c#", 300);
            #endregion
            #region Q11
            //PrintBookInfo(pages:300,title:"c#");
            #endregion
            #region Q12
            //PrintAllTitles("c#" , "oop", "SQL");                
            #endregion
            //Assignment4
            #region Q01
            //Book book = new Book();
            //Console.WriteLine(book.passward);//compile error
            //due to (private) can be access only inside its own class
            #endregion
            #region Q02
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);
            #endregion
            #region Q03
            //Book book = new Book();
            //book.Title = "clean code";
            //Console.WriteLine(book.Title);
            #endregion
            #region Q04
            //book book= new book();
            //book.BookGenre = Genre.science;
            //Console.WriteLine(book.BookGenre);
            #endregion
            #region Q05
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.nonFiction);
            //Console.WriteLine((int)Genre.science);
            #endregion
            #region Q06
            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);
            #endregion
            #region Q07
            //Genre genre = Genre.Fiction;
            //string genreName = genre.ToString();
            //Console.WriteLine(genreName);
            #endregion
            #region Q08
            //string genreText = "science";
            //Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(genre);
            #endregion
            #region Q09
            //string genreText = "Mystery";
            //if (Enum.TryParse(genreText, out Genre genre))
            //{
            //    Console.WriteLine(genre);
            //}
            //else
            //{
            //    Console.WriteLine("Unknown genre");
            //}
            #endregion
        }
    }
}
