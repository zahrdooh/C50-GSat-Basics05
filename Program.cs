using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_Basics05
{
    internal class Program
    {
        class Book
        {
            private string password = "secret";
        }
        static void Main(string[] args)
        {
            #region question1
            Book book = new Book();

            Console.WriteLine(book.password);
            //Error occurs!The code will not compile.
            //Why? Because password is declared as private, it can only be accessed inside the Book class.
            //Main() is outside the class,
            #endregion
        }
    }
}
