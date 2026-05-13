# Cybersecurity Awareness Chatbot – Part 1

A console chatbot that educates users about cybersecurity using voice greeting, ASCII art, personalised interaction, and keyword-based tips.

---

## Features

- **Voice greeting** – Plays a WAV file on startup.
- **ASCII art logo** – Displays a cybersecurity‑themed logo.
- **Personalised interaction** – Asks for the user’s name and uses it in responses.
- **Keyword‑based responses** – Recognises `password`, `phishing`, `safe browsing`.
- **Input validation** – Handles empty/long inputs and unknown queries.
- **Enhanced console UI** – Coloured text, borders, typing effect, red warnings.
- **Continuous Integration** – GitHub Actions automatically builds the project.

---

## Requirements

- .NET 8 SDK
- Windows (for voice greeting)

---

## How to Run

1. Clone:  
   `git clone https://github.com/EMGPPT/prog6221-g3-2026-part1-st10446555`
2. Navigate to the project folder:  
   `cd prog6221-g3-2026-part1-st10446555/"My Cybersecurity Awareness Bot"`
3. Run:  
   `dotnet run`  
   or open in Visual Studio and press F5.

---

## Project Structure

- `Program.cs` – entry point  
- `ChatBot.cs` – main logic, conversation loop  
- `ResponseHandler.cs` – keyword detection and responses  
- `UIHelper.cs` – console colours, typing effect, dividers  
- `AudioPlayer.cs` – plays voice greeting  
- `greeting(1).wav` – audio file

---

## Continuous Integration

GitHub Actions builds the solution on every push.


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