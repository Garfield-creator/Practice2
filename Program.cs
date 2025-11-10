using Microsoft.Win32;
using System;
using System.Collections.Generic;

namespace Practice2;

class Practice
{
    static void Main()
    {
        Console.WriteLine("UPPGIFT 2");
        while (true)
        {
            Console.WriteLine("Meny:");
            Console.WriteLine("[1] Priser på Biobiljetter");
            Console.WriteLine("[2] Köp Biobiljetter");
            Console.WriteLine("[3] Upprepa");
            Console.WriteLine("[4] Tredje Ordet");
            Console.WriteLine("[0] Avsluta\n");
            string choice_input = Console.ReadLine()!;
            Console.WriteLine("");
            if (choice_input != null && int.TryParse(choice_input, out int choice))
            {
                switch (choice)
                {
                    case 1:
                        CinemaPrices();
                        break;
                    case 2:
                        CinemaTickets();
                        break;
                    case 3:
                        Repeat();
                        break;
                    case 4:
                        ThirdWord();
                        break;
                    case 0:
                        Console.WriteLine("Tack för att du använde programmet!\n");
                        Environment.Exit(0);
                        break;
                }
            }
            else
            {
                Console.WriteLine("Ej giltit val. Försök igen.\n");
            };
        }
    }



    private static String GetStringInput(String prompt)
    {
    Start:
        Console.WriteLine(prompt);
        string input = Console.ReadLine() ?? String.Empty;
        if (String.IsNullOrWhiteSpace(input))
        {
            goto Start;
        }
        else
        {
            return input;
        }
    }

    private static int GetIntInput(String prompt)
    {
        string input = GetStringInput(prompt);
        if (!int.TryParse(input, out int output))
        {
            return -1;
        }
        else
        {
            return output;
        }
    }

    private static void CinemaTickets()
    {
        Console.WriteLine("Prislista:");
        Console.WriteLine("Barn och tonåringar: 80 kronor.");
        Console.WriteLine("Vuxna: 120 kronor.");
        Console.WriteLine("Pensionärer: 90 kronor.");
        Console.WriteLine("Gratis för barn under 5 år och pensionärer över 100 år.");
        int members = GetIntInput("Hur många ingår i sällskapet?");
        int total_cost = 0;
        for (int i = 0; i < members; i++)
        {
            total_cost += TicketPrice(GetIntInput("Hur gammal är person nummer " + (i+1) + "?"));
        }
        Console.WriteLine("Den totala costnaden för sällskapet är " + total_cost + " kronor.\n");
    }

    private static void CinemaPrices()
    {
        Start:
        int age = GetIntInput("Hur gammal är köparen?");
        if (age < 0)
        {
            Console.WriteLine("Endast de som är födda kan gå på bio!\n");
            goto Start;
        }
        else
        {
            Console.WriteLine("Biljetten kostar " + TicketPrice(age) + " kronor.\n");
        }
    }

    private static int TicketPrice(int age)
    {
        if (age < 5 || age > 99) return 0;
        else if (age < 20) return 80;
        else if (age > 64) return 90;
        else return 120;
    }

    private static void Repeat()
    {
        string input = GetStringInput("Skriv det du vill upprepa.");
        for (int i = 0; i < 10; i++) Console.Write(input + ", ");
        Console.WriteLine("");
    }

    private static void ThirdWord()
    {
        Start:
        string input = GetStringInput("Skriv en lista av ord, separerade med mellanslag.");
        string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length < 3)
        {
            Console.WriteLine("Du måste skriva minst tre ord!\n");
            goto Start;
        }
        else Console.WriteLine("Det tredje ordet är " + words[2] + ".");
    }
}