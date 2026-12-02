using System;
namespace uppgift5
{
    class Program
    {
        static void Main(string[] args)
        {
            double[] temp = new double[14];
            double totaltemp = 0;
            int dagarunder0 = 0;
            int högstdag = 0;
            for (int i = 0; i < 14; i++)
            {
                Console.WriteLine("Skriv in temperaturet för dag " + (i+1));
                temp[i] = double.Parse(Console.ReadLine());
                totaltemp = totaltemp + temp[i];
                if (temp[i] == temp[0])
                {
                    högstdag = i;
                }
                else if (temp[i] > temp[högstdag])
                {
                    högstdag = i+1;
                }
                if (temp[i] < 0)
                {
                    dagarunder0 = dagarunder0 + 1;
                }
            }
            for (int i = 0;i < 14;i++)
            {
                Console.WriteLine("Temperatur för dag " + (i+1) + "är " + temp[i] + " grader");
                if (temp[i] >= (totaltemp/14)+5)
                {
                    Console.WriteLine("Denna dagen var minst 5 grader högre än medeltemperaturen");
                }

            }
            Console.WriteLine("Medeltemperaturen: " + totaltemp/14 + " grader");
            Console.WriteLine("Dagar under 0 grader; " + dagarunder0);
            Console.WriteLine("Dag med högst temperatur: dag" + högstdag);
        }
    }
}