using System;

namespace Uppgift_6._1
{
    class Program
    {
        static void addera(int tal1, int tal2, int tal3)
        {
            int sum = tal1 + tal2 + tal3;
            Console.WriteLine("summan av talen är " + sum);
        }
            static void Main(string[] args)
        {

            Console.WriteLine("skriv in tre heltal");
            int tal1 = int.Parse(Console.ReadLine());
            int tal2 = int.Parse(Console.ReadLine());
            int tal3 = int.Parse(Console.ReadLine());
            addera(tal1, tal2, tal3);
        }
        }
    }
