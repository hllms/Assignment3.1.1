using System;
using System.Text;

namespace Assignment3._1._1
{
    internal class Program
    {
        // This method must be static to be called from static Main
        static string ReturnEvens(int start1, int stop1)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = start1; i < stop1; i++)
            {
                if (i % 2 == 0)
                {
                    
                    sb.Append(i + " ");
                }
            }
            return sb.ToString().TrimEnd();
        }

        static void Main(string[] args)
        {
            string evens = ReturnEvens(2, 100);
            Console.WriteLine("Even numbers between 2 and 100:" + evens);
        }
    }
}


