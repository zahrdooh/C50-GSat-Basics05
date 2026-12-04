using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_Basics05
{
    internal class Program
    {
        enum Genre
        {
            Fiction,
            NonFiction,
            Science
        }
        //class Book
        //{
            // private string password = "secret";
            //internal int copiesInStock = 5;
            //public string? Title;
            //public Genre Genre;
        //}
        static void Main(string[] args)
        {
            #region question1
            //Book book = new Book();

            //Console.WriteLine(book.password);
            //Error occurs!The code will not compile.
            //Why? Because password is declared as private, it can only be accessed inside the Book class.
            //Main() is outside the class,
            #endregion

            #region question2
            //Book book = new Book();

            //Console.WriteLine(book.copiesInStock);
            // Yes, it compiles successfully.
            //Because internal allows access from anywhere within the same assembly(project).

            #endregion

            #region question3
            //Book book = new Book();

            //book.Title = "Clean Code";

            //Console.WriteLine(book.Title);

            #endregion

            #region question4
            //Book book = new Book();

            //book.Genre = Genre.Science;

            //Console.WriteLine(book.Genre);
            #endregion

            #region question5
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region question6

            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);
            #endregion

            #region question7
            //Genre genre = Genre.Fiction;
            //string genreText = genre.ToString();
            //Console.WriteLine(genreText);
            #endregion

            #region question8
            //string genreText = "Science";

            //Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);

            //Console.WriteLine(genre);
            #endregion

            #region question9
            string genreText = "Mystery";

            if (Enum.TryParse(genreText, out Genre genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion
        }
    }
}
