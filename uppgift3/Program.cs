using System;
namespace uppgift3
{
    class Program
    {
        static void Main(string[] args)
        {
            int summa = 0;

            for (int i = 0; i < 5; i++)
            {
                Console.Write("Skriv in ett heltal: ");
                int tal = int.Parse(Console.ReadLine());
                summa += tal;
            }

            Console.WriteLine("Summan av talen är: " + summa);

        }
    }
}