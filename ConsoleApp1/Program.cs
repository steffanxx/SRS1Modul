using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1========================");

            int[] array = { 10, 20, 30, 40, 50, 60 };         
            Console.WriteLine($"Размер массива: {array.Length}");
            array[3] = 99;
            Console.Write("Массив после изменения: ");
            Console.WriteLine(string.Join(", ", array));

            Console.WriteLine("Задание 2========================");

            int[] arr = new int[10];
            Random r = new Random();

            for (int i = 0; i < arr.Length; i++)
                arr[i] = r.Next(0, 101);

            Console.WriteLine($"До: {string.Join(" ", arr)}");
            Array.Sort(arr);
            Console.WriteLine($"После: {string.Join(" ", arr)}");

            Console.WriteLine("Задание 3=========================");

            int[] arrr = { 2, 5, 8, 5, 1, 5, 9 };
            Console.WriteLine($"Массив: [{string.Join(" ", arrr)}]");
            Console.WriteLine($"1. Первый индекс 5: {Array.IndexOf(arrr, 5)}");
            Console.WriteLine($"2. Содержит 5: {Array.Exists(arrr, x => x == 5)}");

            Console.Write("3. Все индексы 5: ");
            for (int i = 0; i < arrr.Length; i++)
                if (arrr[i] == 5) Console.WriteLine(i + " ");

            Console.WriteLine("Задание 4=========================");

            int[,] arаr = new int[4, 3];

            Console.WriteLine("Массив 4×3 (значение = i + j):\n");

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    arаr[i, j] = i + j;
                    Console.Write($"{arаr[i, j],3} ");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"\nЭлемент arr[2,1] = {arаr[2, 1]}");

            Console.WriteLine("Задание 5=========================");

            int[] arvr = { 1, 2, 3, 4, 5, 6, 7, 8 };

            Console.WriteLine($"1. Исходник: [{string.Join(" ", arvr)}]");

            // Copy
            int[] copy = new int[4];
            Array.Copy(arvr, 1, copy, 0, 4);
            Console.WriteLine($"2. Copy 2-5: [{string.Join(" ", copy)}]");

            // Clear
            int[] c = (int[])arvr.Clone();
            Array.Clear(c, 1, 3);
            Console.WriteLine($"3. Clear[1,3]: [{string.Join(" ", c)}]");

            // Reverse
            int[] rev = (int[])arvr.Clone();
            Array.Reverse(rev);
            Console.WriteLine($"4. Reverse: [{string.Join(" ", r)}]");

            // Resize
            int[] re = (int[])arvr.Clone();
            Array.Resize(ref re, 12);
            Console.WriteLine($"5. Resize 12: [{string.Join(" ", re)}]");
        }
    }
}
