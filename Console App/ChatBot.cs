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
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace My_Cybersecurity_Awareness_Bot
{
    // This is the main coordinater class that runs the chatbot session.
    internal class ChatBot
    {
        private string userName = "";
        private UIHelper ui = new UIHelper();

        // Starts the chatbot — called from Program.cs
        public void Start()
        {
            Console.Title = "CyberBot v2 - Cybersecurity Awareness Bot";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            AudioPlayer audio = new AudioPlayer();
            audio.PlayGreeting();

            // Display the logo
            ui.DisplayLogo();
            Thread.Sleep(500); // brief pause for visual effect

            AskForName();
            WelcomeUser();

            ResponseHandler responder = new ResponseHandler(userName);

            // Main conversation loop - keeps chatting until the user types "exit" or "quit"
            bool running = true;
            while (running)
            {
                string input = ui.GetUserInput();

                if (string.IsNullOrWhiteSpace(input))
                {
                    ui.PrintWarning("I didn't hear anything. Please type a question or 'exit' to quit.");
                    continue;
                }

                //Trim and checkk length - to keep the user away from typing extremely long prompts
                input = input.Trim();
                if (input.Length > 160)
                {
                    ui.PrintWarning("That's a long message! Please keep your question under 200 characters so I can help you better.");
                    continue;
                }

                if (input.ToLower() == "exit" || input.ToLower() == "quit")
                {
                    ui.PrintBotMessage($"Thanks for chatting, {userName}! Stay safe online. Goodbye!");
                    break;
                }

                string response = responder.GetResponse(input);
                ui.PrintBotMessage(response);
            }

        }

        private void AskForName()
        {
            ui.PrintBotMessage("Hello! What is your name?");
            string input = ui.GetUserInput();

            while (string.IsNullOrWhiteSpace(input))
            {
                ui.PrintWarning("I didn't catch that. Please tell me your name.");
                input = ui.GetUserInput();
            }

            userName = input;
        }

        private void WelcomeUser()
        {
            ui.PrintBotMessage($"Welcome, {userName}! How can I help you today?");
        }
    }
}
