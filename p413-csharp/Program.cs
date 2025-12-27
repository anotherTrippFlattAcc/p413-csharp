using System;
using System.Collections.Generic;
using System.Linq;

namespace p413_csharp
{
    class Website
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }

        public void Input()
        {
            Console.Write("Название сайта: ");
            Name = Console.ReadLine();

            Console.Write("Путь к сайту: ");
            Path = Console.ReadLine();

            Console.Write("Описание: ");
            Description = Console.ReadLine();

            Console.Write("IP адрес: ");
            IpAddress = Console.ReadLine();
        }

        public void Output()
        {
            Console.WriteLine($"Название: {Name}");
            Console.WriteLine($"Путь: {Path}");
            Console.WriteLine($"Описание: {Description}");
            Console.WriteLine($"IP: {IpAddress}");
        }
    }
    
    class Magazine
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public string Description { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public void Input()
        {
            Console.Write("Название журнала: ");
            Title = Console.ReadLine();

            Console.Write("Год выпуска: ");
            Year = Convert.ToInt32(Console.ReadLine());

            Console.Write("Описание: ");
            Description = Console.ReadLine();

            Console.Write("Телефон: ");
            Phone = Console.ReadLine();
            
            Console.Write("Email: ");
            Email = Console.ReadLine();
        }

        public void Output()
        {
            Console.WriteLine($"Название: {Title}");
            Console.WriteLine($"Год выпуска: {Year}");
            Console.WriteLine($"Описание: {Description}");
            Console.WriteLine($"Телефон: {Phone}");
            Console.WriteLine($"Email: {Email}");
        }
    }
    
    class Shop
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public void Input()
        {
            Console.Write("Название магазина: ");
            Name = Console.ReadLine();

            Console.Write("Адрес: ");
            Address = Console.ReadLine();

            Console.Write("Описание: ");
            Description = Console.ReadLine();

            Console.Write("Телефон: ");
            Phone = Console.ReadLine();

            Console.Write("Email: ");
            Email = Console.ReadLine();
        }

        public void Output()
        {
            Console.WriteLine($"Название: {Name}");
            Console.WriteLine($"Адрес: {Address}");
            Console.WriteLine($"Описание: {Description}");
            Console.WriteLine($"Телефон: {Phone}");
            Console.WriteLine($"Email: {Email}");
        }
    }
    
    internal class Program
    {
        static bool IsPalindrome(int number)
        {
            int original = number;
            int reversed = 0;

            while (number > 0)
            {
                reversed = reversed * 10 + number % 10;
                number /= 10;
            }

            return original == reversed;
        }
        
        static void DrawSquare(int size, char symbol)
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write(symbol + " ");
                }
                Console.WriteLine();
            }
        }
        
        static int[] FilterArray(int[] original, int[] filter)
        {
            List<int> result = new List<int>();

            foreach (int item in original)
            {
                if (!filter.Contains(item))
                {
                    result.Add(item);
                }
            }

            return result.ToArray();
        }

        
        public static void Main(string[] args)
        {
            DrawSquare(5, '*');
            
            Console.WriteLine("------------");
            
            Console.WriteLine(IsPalindrome(1221));
            
            Console.WriteLine("------------");
            
            int[] original = { 1, 2, 6, -1, 88, 7, 6 };
            int[] filter = { 6, 88, 7 };
            
            int[] result = FilterArray(original, filter);
            Console.WriteLine(string.Join(" ", result));
            
            Console.WriteLine("------------");
            
            Website website = new Website();
            website.Input();
            
            Console.WriteLine("------------");

            website.Output();
            
            Console.WriteLine("------------");
            
            Magazine magazine = new Magazine();
            magazine.Input();
            
            Console.WriteLine("------------");

            magazine.Output();

            Console.WriteLine("------------");
            
            Shop shop = new Shop();
            shop.Input();
            
            Console.WriteLine("------------");

            shop.Output();
        }
    }
}