using System;
namespace uppgift6
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] poäng = new int[8];
            for (int i = 0; i < 8; i++)
            {
                Console.WriteLine("Skriv poängen för spelare " + (i+1));
                poäng[i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0;i < 8;i++)
            {
                Console.WriteLine("Poäng av spelare " + (i+1) + ": " + poäng[i] + " poäng");

            }
            Array.Sort(poäng);
            Array.Reverse(poäng);
            for (int i = 0; i <8;i++)
            {
                Console.WriteLine("Placering " + (i+1) + " fick " + poäng[i] + " poäng");
            }
            Console.WriteLine("Nummer ett fick " + poäng[0] + " poäng");
            Console.WriteLine("Nummer två fick " + poäng[1] + " poäng");
            Console.WriteLine("Nummer tre fick " + poäng[2] + " poäng");
        }

    }
}