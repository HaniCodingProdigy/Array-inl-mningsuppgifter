using System;
namespace uppgift1
{
    class Program
    {
        static void Main(string[] args)
        {
            int poäng = 0;
            int medelvärde = 0;
            int högstavärde = 0;
            int lägstavärde = 100;
            int elever50p = 0;
            int[] provresultat = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Skriv resultatet för elev " + (1+i));
                poäng = int.Parse(Console.ReadLine());
                if (poäng <= 100 && poäng >= 0)
                {
                    provresultat[i] = poäng;
                    medelvärde = poäng + medelvärde;
                    if (poäng >= högstavärde)
                    {
                        högstavärde = poäng;
                    }
                    else if (poäng <= lägstavärde)
                    {
                        lägstavärde = poäng;
                    }
                    if (poäng >= 50)
                    {
                        elever50p = elever50p + 1;
                    }
                }
                else
                {
                    Console.WriteLine("Värdet är felaktigt försök igen");
                    i = i - 1;
                }

                
            }
            for (int i = 0;i < 10; i++)
            {
                Console.WriteLine("Elev " + (i+1) + " fick: " + provresultat[i] + " poäng");
            }
            Console.WriteLine("Medelvärdet är " + (medelvärde/10) + "poäng");
            Console.WriteLine(elever50p + " elever fick minst 50 poäng");
            Console.WriteLine("Lägsta resultatet var " + lägstavärde);
            Console.WriteLine("Högsta resultatet var " + högstavärde);
        }
    }
}