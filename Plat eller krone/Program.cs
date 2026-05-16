using System.ComponentModel.Design;

namespace Plat_eller_krone
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine("Velkommen til plat eller krone!\n");
            Console.ResetColor();


            while (true)
            {               

                Random random = new Random();
                int cointoss = random.Next(1, 3);
                string cointossString = "";
                if (cointoss == 1)
                {
                    cointossString = "plat";
                }
                else
                {
                    cointossString = "krone";
                }


                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Indtast dit gæt - plat eller krone: ");
                Console.ResetColor();
                string input = Console.ReadLine().ToLower();


                if (input == cointossString)
                {
                    Console.WriteLine($"\n\nTillykke - du gættede rigtigt! Mønten landede på {input}");
                }
                else if (input!=cointossString && (input=="plat" || input=="krone"))
                {
                    Console.WriteLine($"\n\nØv - mønten landed på {cointossString}");
                }
                else if (input!="plat" && input != "krone")
                {
                    Console.WriteLine("\n\nHov - Du har indtastet et invalidt gæt. Tast plat eller krone: ");
                }
                if (input == "exit")
                {
                    break;
                }
            }

        }

    }
}

