using System;
using System.Text;

namespace C50_GSat_Basics03
{
    internal class Program
    {
        static void Question1()
        {
            Console.WriteLine("--- Question 1 ---");

            string title = "clean code";
            string upperTitle = title.ToUpper();

            Console.WriteLine(title);       
            Console.WriteLine(upperTitle);  
        }
        static void Question2()
        {
            Console.WriteLine("--- Question 2 ---");
            // Declare two separate string variables, both set to the literal "Clean Code".
            // Use ReferenceEquals() to check if they point to the same object in memory.
            string book1 = "Clean Code";
            string book2 = "Clean Code";

            Console.WriteLine(object.ReferenceEquals(book1, book2)); 

        }

        static void Questions3And4()
        {
            Console.WriteLine("--- Questions 3 and 4 ---");

            // Create a StringBuilder, Append() the text "Book List", then Append() " - Updated"
            // onto the same object. Print the final result.

            StringBuilder builder = new StringBuilder();
            builder.Append("Book List");
            builder.Append(" - Updated");

            Console.WriteLine(builder.ToString()); 

            // Using the StringBuilder from the question above, use Replace() to change
            // "Book List" into "Library". Print the result.
            builder.Replace("Book List", "Library");

            Console.WriteLine(builder.ToString()); 
        }

        static void Question5()
        {
            Console.WriteLine("--- Question 5 ---");

            // Given string title = "Clean Code"; and int pages = 464;, build the sentence
            // "Book: Clean Code, Pages: 464" using the + operator.
            string title = "Clean Code";
            int pages = 464;

            string sentence = "Book: " + title + ", Pages: " + pages;

            Console.WriteLine(sentence);
        }

        static void Question6()
        {
            Console.WriteLine("--- Question 6 ---");

            // Build the same sentence as above, but using string interpolation ($"...").
            string title = "Clean Code";
            int pages = 464;

            string sentence = $"Book: {title}, Pages: {pages}";

            Console.WriteLine(sentence); 
        }

        static void Question7()
        {
            Console.WriteLine("--- Question 7 ---");

            // Build the same sentence again, but using string.Format().
            string title = "Clean Code";
            int pages = 464;

            string sentence = string.Format("Book: {0}, Pages: {1}", title, pages);

            Console.WriteLine(sentence); 
        }






        static void Main(string[] args)
        {
            Question1();
            Question2();
            Questions3And4();
            Question5();
            Question6();
            Question7();

            }
    }
}