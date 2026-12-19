
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Oop
{
    internal class Pract7
    {
        public void Run()
        {
            Array arr = new() { Data = [6, 1, 2, 0, 3, 4, 5] };
            String addon;
            if (arr is IMath math)
            {
                addon = $" min: {math.Min()}, max: {math.Max()}, avg: {math.Avg():F2}, includes 3: {math.Search(3)}, includes 7: {math.Search(7)}";
            }
            else addon = " -- END OF MESSAGE --";

            if (arr is IOutput otp)
            {
                otp.Show();
                Console.WriteLine();
                otp.Show(addon);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Object does not implement IOutput");
            }

            if (arr is ISort srt)
            {
                srt.SortDesc();
                arr.Show(" -- DESC --");
                Console.WriteLine();
            }
        }
    }

    interface IOutput
    {
        void Show();
        void Show(String addon);
    }
    interface IMath
    {
        int Max(); // — повертає максимум;
        int Min(); // — повертає мінімум;
        float Avg(); // — повертає середньоарифметичне;
        bool Search(int valueToSearch); // — шукає valueSearch всередині контейнера даних.Повертає true, якщо значення знайдено.Повертає false, якщо значення не знайдено.
    }
    interface ISort
    {
        void SortAsc();  // — сортування за зростанням;
        void SortDesc();  // — сортування за спаданням;
        void SortByParam(bool isAsc);  // — сортування залежно від переданого параметра.
    }
    class Array : IOutput, IMath, ISort
    {
        public int[] Data { get; set; } = [];

        public float Avg() => (float)Data.Average();

        public int Max() => Data.Max();

        public int Min() => Data.Min();

        public bool Search(int valueToSearch) => Data.Any(x => x == valueToSearch);

        public void Show()
        {
            Console.Write(String.Join(", ", Data));
        }

        public void Show(string addon)
        {
            Show();
            Console.Write(addon);
        }

        public void SortAsc()
        {
            Data.Sort();
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc) SortAsc(); else SortDesc();
        }

        public void SortDesc()
        {
            Data.Sort((a, b) => b.CompareTo(a));
        }
    }
}