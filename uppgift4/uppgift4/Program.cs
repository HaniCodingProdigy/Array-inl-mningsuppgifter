using System;
namespace uppgift4
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] minnesanvändning = new int[6];
            int totalminnesanvändning = 0;
            int procent = 0;
            int antaldatorer = 0;
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine("Skriv in minnesänvändingen för dator " + (i+1));
                procent = int.Parse(Console.ReadLine());
                if (procent >= 0 && procent <= 100)
                {
                    minnesanvändning[i] = procent;
                    totalminnesanvändning = totalminnesanvändning + procent;
                }
                else
                {
                    Console.WriteLine("felaktigt svar försök igen");
                    i = i - 1;
                }
                

            }
            for (int i = 0;i < 6;i++)
            {
                Console.WriteLine("Minnesanvändning för dator " + (1+i) + ": " + minnesanvändning[i] + "%");
                if (minnesanvändning[i] > 80)
                {
                    Console.WriteLine("Hög minnesanvändning");
                    antaldatorer = antaldatorer + 1;
                }
                
                
            }
            Console.WriteLine("Genomsnittliga minnesanvändingen: " + totalminnesanvändning/6 + "%");
            Console.WriteLine("Antal datorer med hög minnesanvändning: " + antaldatorer);
        }
    }
}