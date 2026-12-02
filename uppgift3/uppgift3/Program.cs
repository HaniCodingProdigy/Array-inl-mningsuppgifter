using System;
namespace uppgift3
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] artikelnummer = { 1045, 2080, 3012, 4055, 5021, 6088, 7090, 8015 };
            Console.WriteLine("Skriv in artikelnummer");
            int sökt = int.Parse(Console.ReadLine());
            bool hittad = false;
            for (int i = 0; i < artikelnummer.Length; i++)
            {
                if (artikelnummer[i] == sökt)
                {
                    hittad = true;
                }
            }
            if (hittad)
            {
                Console.WriteLine("Produkten finns");
            }
            else
            {
                Console.WriteLine("Produkten finns inte");
            }
        }
    }
}