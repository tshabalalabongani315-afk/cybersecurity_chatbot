# Cybersecurity Awareness Chatbot – Part 2 (GUI)

A WPF desktop application that educates users about cybersecurity. Features a modern dark‑themed chat interface, voice greeting, ASCII art, keyword recognition, random responses, memory, sentiment detection, and conversation flow.

---

## Features

- **Voice greeting** – Plays a WAV file on startup.
- **ASCII art logo** – Cybersecurity theme, displayed at the top.
- **Personalised interaction** – Asks for your name (rejects numbers) and remembers it.
- **Keyword recognition** – Responds to passwords, phishing, safe browsing, 2FA, updates, malware, social media, backups, Wi‑Fi security, identity theft.
- **Random responses** – Multiple tips per topic, selected randomly.
- **Memory** – Remembers last discussed topic and your name.
- **Sentiment detection** – Detects “worried”, “curious”, “frustrated” and replies empathetically.
- **Conversation flow** – Handles “another tip”, “tell me more”.
- **Modern GUI** – Dark theme, coloured chat bubbles (user right/blue, bot left/grey), auto‑scroll, clear chat button.
- **Continuous Integration** – GitHub Actions builds the WPF project on Windows.


---

## Requirements

- .NET 8 SDK
- Windows (for voice greeting)
- Visual Studio 2022 (recommended)

---

## How to Run

1. **Clone the repository**  
   git clone https://github.com/EMGPPT/prog6221-g3-2026-part2-st10446555
2. **Open the solution**
   - Double‑click CybersecurityBotGUI.sln in the cloned folder.
3. **Build and run**
   - In Visual Studio, press F5 or click Debug → Start Debugging

---

## Project Structure

.
├── .github/workflows/dotnet.yml      # CI workflow
├── CybersecurityBotGUI/              # WPF application
│   ├── MainWindow.xaml               # GUI layout
│   ├── MainWindow.xaml.cs            # Code‑behind
│   ├── ResponseHandler.cs            # Chat logic (keywords, random, memory, sentiment)
│   ├── AudioPlayer.cs                # Voice greeting
│   ├── ChatMessage.cs                # Model for chat bubbles
│   ├── UserBotColorConverter.cs      # Bubble colours
│   ├── AlignmentConverter.cs         # Bubble alignment
│   ├── greeting(1).wav               # Voice file
│   └── CybersecurityBotGUI.csproj
├── ConsoleApp/                       (optional – old console project)
├── .gitignore
└── README.md

---

## Continuous Integration

GitHub Actions builds the WPF project on every push (Windows runner).
https://github.com/EMGPPT/prog6221-g3-2026-part2-st10446555/actions/workflows/dotnet.yml


---

## Video Presentation

[Unlisted YouTube Link](https://www.youtube.com/watch?v=qMl_D_tXlrk)

---

## Acknowledgements

- ASCII art adapted from asciiart.eu
- Voice greeting recorded by student
- South African Department of Cybersecurity campaign concept

---

## References

Pieterse, H. 2021. The Cyber Threat Landscape in South Africa: A 10‑Year Review. *The African Journal of Information and Communication*, 28. doi: https://doi.org/10.23962/10539/32213.

Troelsen, A. and Japikse, P. 2021. *Pro C# 9 with .NET 5: Foundational Principles and Practices in Programming*. 10th ed. Apress. ISBN: 978-1-4842-6938-1.