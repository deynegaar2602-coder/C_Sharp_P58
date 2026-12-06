
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract3
    {
        public void Run()
        {
            Task1();
        }
        private void Task1()
        {
            Console.Write("How many numbers is series? ");
            int n = Convert.ToInt32(Console.ReadLine()!);
            Console.Write("Odd numbers: ");
            Console.WriteLine(String.Join(' ', Generators.OddNumbers.Generate(n)));
            Console.Write("Even numbers: ");
            Console.WriteLine(String.Join(' ', Generators.EvenNumbers.Generate(n)));
            Console.Write("Fibonachi numbers: ");
            Console.WriteLine(String.Join(' ', Generators.FibonachiNumbers.Generate(n)));
        }
    }
}
namespace C_Sharp_P58.Generators
{
    public class OddNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i + 1;
            }
            return res;
        }
    }

    public class EvenNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i;
            }
            return res;
        }
    }
    public class FibonachiNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            int a = 1, b = 1;
            for (int i = 0; i < count; i++)
            {
                res[i] = a;
                (a, b) = (b, a + b);
            }
            return res;
        }
    }
}