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

            Console.WriteLine(title);       // clean code
            Console.WriteLine(upperTitle);  // CLEAN CODE
        }
        static void Question2()
        {
            Console.WriteLine("--- Question 2 ---");

            // Question 2:
            // Declare two separate string variables, both set to the literal "Clean Code".
            // Use ReferenceEquals() to check if they point to the same object in memory.
            string book1 = "Clean Code";
            string book2 = "Clean Code";

            Console.WriteLine(object.ReferenceEquals(book1, book2)); // True

            // The result is True because identical string literals share one object in memory (string interning).
        }

        static void Questions3And4()
        {
            Console.WriteLine("--- Questions 3 and 4 ---");

            // Question 3:
            // Create a StringBuilder, Append() the text "Book List", then Append() " - Updated"
            // onto the same object. Print the final result.
            StringBuilder builder = new StringBuilder();
            builder.Append("Book List");
            builder.Append(" - Updated");

            Console.WriteLine(builder.ToString()); // Book List - Updated

            // Question 4:
            // Using the StringBuilder from the question above, use Replace() to change
            // "Book List" into "Library". Print the result.
            builder.Replace("Book List", "Library");

            Console.WriteLine(builder.ToString()); // Library - Updated
        }




        static void Main(string[] args)
        {
            Question1();
            Question2();
            Questions3And4();

        }
    }
}