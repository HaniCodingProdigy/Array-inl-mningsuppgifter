using System;
namespace uppgift2
{
    class Program
    {
        static void Main(string[] args)
        {
            double[] försäljning = new double[7];
            double totalförsäljning = 0;
            double antaldagar = 0;
            int högstförsäljning = 0;
            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine("Skriv in försäljningen för dag " + (i + 1)) ;
                försäljning[i] = double.Parse(Console.ReadLine());
                totalförsäljning = totalförsäljning + försäljning[i];
                if (försäljning[i] > försäljning[högstförsäljning])
                {
                    högstförsäljning = i;

                }
            }
            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine("Försäljning för dag " + (i+1) + " :" + försäljning[i] + "Kr");
                if (försäljning[i] > (totalförsäljning / 7))
                {
                    antaldagar = antaldagar + 1;
                }
                

            }
            Console.WriteLine("Butikens totala försäljning är " + totalförsäljning + " kr");
            Console.WriteLine("Butikens genomsnitlliga försäljning är " + totalförsäljning/7 + " kr");
            Console.WriteLine("Dag " + (högstförsäljning+1) + " hade högst försäljning på " + försäljning[högstförsäljning] + "kr");
            Console.WriteLine("Antal dagar med högre försäljning än genomsnittet: " + antaldagar);
            
        }
    }
}