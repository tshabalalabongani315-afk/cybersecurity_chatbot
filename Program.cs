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
using My_Cybersecurity_Awareness_Bot;
using System;

namespace CybersecurityBot
{
    class Program
    {
        static void Main(string[] args)
        {
            ChatBot bot = new ChatBot();
            bot.Start();
        }
    }
}