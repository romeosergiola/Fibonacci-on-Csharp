using System;

namespace fibonacci
{
    class Program
    {
        static void Fibonacci(int zahl1, int zahl2)
        {
            int zahl_n = zahl1 + zahl2;
            Console.WriteLine(zahl_n);
            if (zahl_n > 5000)
            {
                return;
            }

            Fibonacci(zahl2, zahl_n);
        }
        static void Main(string[] args)
        {
            int zahl1 = 1;
            Console.WriteLine(zahl1);
            int zahl2 = 1;
            Console.WriteLine(zahl2);
            Fibonacci(zahl1, zahl2);
            //int zahl1 = 1;
            //Console.WriteLine(zahl1);
            //int zahl2 = 1;
            //Console.WriteLine(zahl2);

            //for (int i = 0; i < 10; i++)
            //{
            //    int zahl_n = zahl1 + zahl2;
            //    Console.WriteLine(zahl_n);
            //    zahl1 = zahl2;
            //    zahl2 = zahl_n;
            //}
        }
    }
}
