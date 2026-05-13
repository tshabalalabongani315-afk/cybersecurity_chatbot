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
using System.Threading.Tasks;

namespace My_Cybersecurity_Awareness_Bot
{
    /// Handles generating responses based on user input.
    internal class ResponseHandler
    {
        private string userName;

        public ResponseHandler(string userName)
        {
            this.userName = userName;
        }

        public string GetResponse(string input)
        {
            string lower = input.ToLower();

            // Greeting / small talk
            if (lower.Contains("how are you"))
            {
                return "I'm just a program, but I'm here to help you stay safe online!";
            }

            // Purpose / help
            if (lower.Contains("purpose") || lower.Contains("what can you do"))
            {
                return $"I'm your Cybersecurity Awareness Assistant, {userName}. I can give tips on password safety, phishing, and safe browsing. Just ask!";
            }

            if (lower.Contains("help") || lower.Contains("what can i ask"))
            {
                return "You can ask me about:\n  • Password safety\n  • Phishing scams\n  • Safe browsing habits\nOr just say 'how are you' to chat!";
            }

            // Cybersecurity topics
            if (lower.Contains("password") || lower.Contains("passwords"))
            {
                return "🔐 Password tip: Use a unique, strong password for each account. Combine uppercase, lowercase, numbers, and symbols. Never share your password with anyone!";
            }

            if (lower.Contains("phish") || lower.Contains("scam"))
            {
                return "🎣 Phishing alert! Never click suspicious links or give personal info in emails. Always check the sender's email address and look for spelling mistakes.";
            }

            if (lower.Contains("safe browsing") || lower.Contains("browsing") || lower.Contains("safe web"))
            {
                return "🌐 Safe browsing tips: Keep your browser updated, avoid clicking pop-ups, and use HTTPS websites. Be cautious on public Wi-Fi – use a VPN if possible.";
            }

            // Default fallback
            return "I didn't quite understand that. Could you rephrase? Try asking about password safety, phishing, or safe browsing.";
        }
    }
}
