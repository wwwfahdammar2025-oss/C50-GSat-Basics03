using System;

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

        static void Main(string[] args)
        {
            Question1();
        }
    }
}