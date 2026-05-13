/*
 * Code Attribution
 * 
 * This code was developed by [ST10446555 - Bongani Nkosana Tshabalala] as part of an academic assignment for Programming 2A (PROG6221).
 * The concepts and techniques used in this implementation were informed by the prescribed textbook:
 * 
 * Troelsen, A. and Japikse, P. 2021. Pro C# 9 with .NET 5: Foundational Principles and Practices in Programming. 
 * 10th ed. Apress. ISBN: 978-1-4842-6938-1.
 * 
 * The background context and motivation for this project were drawn from:
 *
 * Pieterse, H. 2021. The Cyber Threat Landscape in South Africa: A 10‑Year Review. 
 * The African Journal of Information and Communication, 28. doi: https://doi.org/10.23962/10539/32213.
 * 
 */
using System;
using System.Collections.Generic;
using System.Threading;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_Cybersecurity_Awareness_Bot
{
    /// Handles all console UI — colours, borders, typing effects.
    internal class UIHelper
    {
        /// Displays the cybersecurity bot ASCII art logo.
        public void DisplayLogo()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string[] logoLines = new string[]
{
        "+###################################################################+",
        "#                                                                   #",
        "#   /$$$$$$  /$$     /$$ /$$$$$$$  /$$$$$$$$ /$$$$$$$   /$$$$$$   #",
        "#  /$$__  $$|  $$   /$$//$$__  $$| $$_____/ | $$__  $$ /$$__  $$  #",
        "# | $$  \\__/ \\  $$ /$$/ | $$  \\ $$| $$      | $$  \\ $$| $$  \\ $$  #",
        "# | $$        \\  $$$$/  | $$$$$$$ | $$$$$   | $$$$$$$/ | $$  | $$  #",
        "# | $$         \\  $$/   | $$__  $$| $$__/   | $$__  $$ | $$  | $$  #",
        "# | $$    $$    | $$    | $$  \\ $$| $$      | $$  \\ $$ | $$  | $$  #",
        "# |  $$$$$$/    | $$    | $$$$$$$/| $$$$$$$$| $$  | $$|  $$$$$$/   #",
        "#  \\______/     |__/    |_______/ |________/|__/  |__/ \\______/    #",
        "#                                                                   #",
        "#  /$$    /$$  /$$$$$$                                              #",
        "# | $$   | $$ /$$__  $$                                             #",
        "# | $$   | $$|__/  \\ $$                                             #",
        "# |  $$ / $$/  /$$$$$$/                                             #",
        "#  \\  $$ $$/  /$$____/                                              #",
        "#   \\  $$$/  | $$                                                   #",
        "#    \\  $$/  | $$$$$$$$                                             #",
        "#     \\_/    |________/                                             #",
        "#                                                                   #",
        "+###################################################################+"
};

            // Print the logo line by line with a delay (fade‑in effect)
            Console.ForegroundColor = ConsoleColor.Cyan;
            foreach (string line in logoLines)
            {
                Console.WriteLine(line);
                Thread.Sleep(20);   // small delay between lines
            }
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
 ###################################################################
 #                                                                 #
 #        [*]  CYBERSECURITY AWARENESS ASSISTANT  [*]             #
 #        [*]   Protecting South African Citizens  [*]            #
 #                                                                 #
 ###################################################################");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(@"
  [*] Welcome! Type a question below to get started.
  [*] Type 'help' for a list of topics.");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('#', 67));
            Console.ResetColor();
        }

        // ─────────────────────────────────────────
        // DIVIDERS & BORDERS
        // ─────────────────────────────────────────

        public void PrintDivider()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine(new string('═', 60));
            Console.ResetColor();
        }

        public void PrintThinDivider()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('─', 60));
            Console.ResetColor();
        }

        // ─────────────────────────────────────────
        // TYPED TEXT OUTPUT
        // ─────────────────────────────────────────
        /// Prints text with a simulated typing effect.

        public void TypeWrite(string text, ConsoleColor color = ConsoleColor.White, int delay = 30)
        {
            Console.ForegroundColor = color;
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
            Console.ResetColor();
        }

        // ─────────────────────────────────────────
        // LABELLED OUTPUT
        // ─────────────────────────────────────────

        public void PrintBotMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\n [BOT] ");
            Console.ForegroundColor = ConsoleColor.White;
            TypeWrite(message, ConsoleColor.White);
        }

        /// Prints a user prompt label and returns what the user types.
        public string GetUserInput()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\n [YOU] ");
            Console.ForegroundColor = ConsoleColor.White;
            string? input = Console.ReadLine();
            Console.ResetColor();
            return input ?? "";
        }

        /// Prints an error or warning message in red.
        public void PrintWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n ⚠  {message}");
            Console.ResetColor();
        }

        /// Prints a section header with a border.
        public void PrintSectionHeader(string title)
        {
            Console.WriteLine();
            PrintDivider();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {title}");
            PrintDivider();
            Console.ResetColor();
        }
    }
}
