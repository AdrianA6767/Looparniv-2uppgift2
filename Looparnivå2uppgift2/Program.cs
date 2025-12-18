using System;


namespace Looparnivå2uppgift2
{
     class Program
    {
        static void Main(string[] args)
        {
                Console.Write("Skriv in ett heltal: ");
                int störstaTal = int.Parse(Console.ReadLine());

                while (true)
                {
                    Console.Write("Vill du skriva in ett heltal till? (j/n): ");
                    string svar = Console.ReadLine().ToLower();

                    if (svar != "j")
                    {
                        break;
                    }

                    Console.Write("Skriv in ett heltal: ");
                    int tal = int.Parse(Console.ReadLine());

                    if (tal > störstaTal)
                    {
                        störstaTal = tal;
                    }
                }

                Console.WriteLine("Det största talet var: " + störstaTal);

        }
     }
}
