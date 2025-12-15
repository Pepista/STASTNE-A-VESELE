using System;

class VanocniHra
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Vítej ve vánoční hře!");
        Console.ResetColor();
        Console.WriteLine("Odpověz na otázky ano/ne a zjisti, jestli si byl letos hodný/á!\n");

        string[] otazky = {
            "Uklidil/a sis pokoj alespoň každý týden?",
            "Pomáhal/a jsi doma alespoň jednou za týden?",
            "Byl/a jsi hodný/á ke svým sourozencům a kamarádům?",
            "Dodržoval/a jsi pravidla doma a ve škole?",
            "Mluvil/a jsi slušně beze sprostých slov?",
            "Děláš něco se svým zdravím?",
            "Splnil/a jsi všechny domácí úkoly včas?",
            "Nepodváděl/a jsi ve hrách, ve škole, či ve vztahu?",
            "Pomohl/a jsi někomu, kdo potřeboval pomoc? (KARMAMAXXING)",
            "Pravil/a jsi čistou pravdu v tomto textu? :O"
        };

        int body = 0;

        for (int i = 0; i < otazky.Length; i++)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{i + 1}. {otazky[i]} (ano/ne): ");
            Console.ResetColor();

            string odpoved = Console.ReadLine().Trim().ToLower();

            while (odpoved != "ano" && odpoved != "ne")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Prosím odpověz jen 'ano' nebo 'ne': ");
                Console.ResetColor();
                odpoved = Console.ReadLine().Trim().ToLower();
            }

            if (odpoved == "ano")
            {
                body++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Paráda :P!\n");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Neriskuj...\n");
                Console.ResetColor();
            }
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\nZískal(a) jsi {body} bodů.");
        Console.ResetColor();

        if (body >= 7)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Žůžo, zasloužíš si všechny dárečky na světě!!!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("JSI NA SEZNAMU ZLOBIVÝCH DĚTÍ… TOTO JE NEPŘIJATELNÉ!");
        }

        Console.ResetColor();
    }
}
