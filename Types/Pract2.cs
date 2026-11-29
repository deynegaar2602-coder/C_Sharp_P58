
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract2
    {
        public void Start()
        {
            Console.WriteLine("Практика ч.2");
            StartTask1();
        }
        private void StartTask1()
        {
            try
            {
                task1();
            }
            catch(NullReferenceException ex)
            {
                Console.WriteLine($"Execution error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Proccession error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Evaluation error: {ex.Message}");
            }
        }
        private void task1()
        {
            Console.WriteLine("Enter number and press Enter: ");
            String? numString = Console.ReadLine();
            if (numString == null )
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (numString.Length == 0)
            {
                throw new FormatException("Empty string convertion impossible");
            }
            long res = 0;
            foreach(char c in numString)
            {
                int digit = (int)(c - '0');
                if (digit < 0 || digit > 9)
                {
                    throw new FormatException($"Non-digit symbol '{c}' (code {(int)c}) detected");
                }
                res = res * 10 + digit;
                if(res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow: number too big");
                }
            }
            Console.WriteLine($"Integer value: {res}");
        }
    }
}