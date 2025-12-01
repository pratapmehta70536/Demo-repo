using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int score = 90;
            if (score >= 60)
            {
                string grade = score >= 90 ? "A" : "B";
                Console.WriteLine($"Grade: {grade}");
            }
        }
    }
}
