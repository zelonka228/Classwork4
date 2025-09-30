using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        public static void Main()
        {
            TimeInterval t1 = new TimeInterval(9, 30, 11, 15);
            TimeInterval t2 = new TimeInterval("9:30-11:15");
            TimeInterval t3 = new TimeInterval("11:20-11:30");

            Console.WriteLine($"t1: {t1}");
            Console.WriteLine($"t2: {t2}");
            Console.WriteLine($"t3: {t3}");

            Console.WriteLine("----------------------------------");

            Console.WriteLine($"t1 = t2:(Equals) {t1.Equals(t2)}");
            Console.WriteLine($"t1 = t2:(==) {t1 == t2}");

            Console.WriteLine($"t1 = t3:(Equals) {t1.Equals(t3)}");
            Console.WriteLine($"t1 = t3:(==) {t1 == t3}");

            Console.WriteLine($"t1 = t3:(Equals) {!t1.Equals(t3)}");
            Console.WriteLine($"t1 = t3:(==) {t1 == t3}");

            Console.WriteLine("----------------------------------");


            //Тест хеша(так и не понятно ничего)
            //vart set = new HashSet<TimeInterval>(){t1, t2,t3};
            //Console.WriteLine($"Hashset count = {set1.count}");

            //TimeInterval t4 = new TimeInterval("5:40-18:50");
            //set2.add(t4);
            //var set = new HashSet<TimeInterval>() { t1, t2, t3,  t4};
            //Console.WriteLine($"Heaset count = {set2.Count}");


            // Тестування індексаторів
            Console.WriteLine($"t1[0] (start): {t1[0]} хвилин");
            Console.WriteLine($"t1[1] (end): {t1[1]} хвилин");
            Console.WriteLine($"t1[\"start\"]: {t1["start"]} хвилин");
            Console.WriteLine($"t1[\"end\"]: {t1["end"]} хвилин");


            Console.WriteLine("----------------------------------");





            Console.WriteLine("Press any Key.....");
            Console.ReadKey();

        }
    }
}