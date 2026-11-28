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


        static void Question8()
        {
            Console.WriteLine("--- Question 8 ---");

            // Question 8:
            // Given int pages = 464;, write an if / else statement that prints "Long Book"
            // if pages is greater than 300, otherwise prints "Short Book".
            int pages = 464;

            if (pages > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }
        }

        static void Question9()
        {
            Console.WriteLine("--- Question 9 ---");

            // Question 9:
            // Given int pages = 464; and bool isAvailable = true;, print "You can borrow this book"
            // only if pages is greater than 300 and isAvailable is true. Use the && operator.
            int pages = 464;
            bool isAvailable = true;

            if (pages > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }
        }
        static void Question10()
        {
            Console.WriteLine("--- Question 10 ---");

            // Question 10:
            // Given string title = "Refactoring";, write a switch statement that prints "Great choice!"
            // if the title is "Clean Code", "Nice pick!" if it's "Refactoring",
            // and "Never heard of it" for anything else.
            string title = "Refactoring";

            switch (title)
            {
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;
                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;
                default:
                    Console.WriteLine("Never heard of it");
                    break;
            }
        }

        static void Question11()
        {
            Console.WriteLine("--- Question 11 ---");

            // Question 11:
            // Given int pages = 464;, use the ternary operator to store "Long Book" or "Short Book"
            // into a variable sizeLabel (same rule as question 8: long if pages > 300).
            int pages = 464;

            string sizeLabel = pages > 300 ? "Long Book" : "Short Book";

            Console.WriteLine(sizeLabel);
        }

        static void Question12()
        {
            Console.WriteLine("--- Question 12 ---");

            // Question 12:
            // Given string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };,
            // use a for loop to print each book with its position number, like 1. Clean Code.
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }
        }

        static void Question13()
        {
            Console.WriteLine("--- Question 13 ---");

            // Question 13:
            // Using the same books array, use a while loop to print every book title.
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            int index = 0;
            while (index < books.Length)
            {
                Console.WriteLine(books[index]);
                index++;
            }
        }

        static void Question14()
        {
            Console.WriteLine("--- Question 14 ---");

            // Question 14:
            // Write a do-while loop that prints "Checking book..." exactly 3 times.
            int count = 0;


            do
            {
                Console.WriteLine("Checking book...");
                count++;
            }
            while (count < 3);
        }

        static void Question15()
        {
            Console.WriteLine("--- Question 15 ---");

            // Question 15:
            // Using the same books array, use a foreach loop to print every book title.
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            foreach (string book in books)
            {
                Console.WriteLine(book);
            }
        }


        static void Question16()
        {
            Console.WriteLine("--- Question 16 ---");

            // Question 16:
            // Using the same books array, loop through it and print each title,
            // but stop completely (break) once you reach "Refactoring".
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            foreach (string book in books)
            {
                if (book == "Refactoring")
                {
                    break;
                }

                Console.WriteLine(book);
            }
        }

        static void Question17()
        {
            Console.WriteLine("--- Question 17 ---");

            // Question 17:
            // Using the same books array, print every title except "The Pragmatic Programmer"
            // (skip it with continue, don't stop the loop).
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            foreach (string book in books)
            {
                if (book == "The Pragmatic Programmer")
                {
                    continue;
                }

                Console.WriteLine(book);
            }
        }

        static void Question18()
        {
            Console.WriteLine("--- Question 18 ---");

            // Question 18:
            // Write a method PrintFirstBook() that prints the first book in the books array.
            // If the array is empty, use return to exit the method early instead of printing anything.
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            string[] emptyBooks = { };

            PrintFirstBook(books);
            PrintFirstBook(emptyBooks);
        }

        static void PrintFirstBook(string[] books)
        {
            if (books.Length == 0)
            {
                return;
            }

            Console.WriteLine(books[0]);
        }









        static void Main(string[] args)
        {
            Question1();
            Question2();
            Questions3And4();
            Question5();
            Question6();
            Question7();
            Question8();
            Question9();
            Question10();
            Question11();
            Question12();
            Question13();
            Question14();
            Question15();
            Question16();
            Question17();
            Question18();
        }
    }
}