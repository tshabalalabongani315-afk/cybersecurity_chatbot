# Cybersecurity Awareness Chatbot – Full POE

A comprehensive WPF desktop application that educates users about cybersecurity. Features include a conversational chatbot, voice greeting, ASCII art, keyword-based responses with random tips, sentiment detection, memory, conversation flow, task management with MySQL database, a cybersecurity quiz, activity logging, and natural language command parsing.

---

## Table of Contents
1. [Features](#features)
2. [Technologies Used](#technologies-used)
3. [Requirements](#requirements)
4. [How to Run](#how-to-run)
5. [Database Setup](#database-setup)
6. [Project Structure](#project-structure)
7. [Continuous Integration](#continuous-integration)
8. [Video Presentation](#video-presentation)
9. [References](#references)
10. [Acknowledgements](#acknowledgements)

---

## Features

### Part 1 – Console Foundation
- **Voice greeting** – Plays a WAV file on startup
- **ASCII art logo** – Cybersecurity-themed logo
- **Personalised interaction** – Asks for name (rejects numbers) and uses it in responses
- **Keyword responses** – Covers passwords, phishing, safe browsing
- **Input validation** – Handles empty/long inputs
- **Enhanced console UI** – Coloured text, borders, typing effect

### Part 2 – GUI Upgrade
- **Modern WPF interface** – Dark theme with chat bubbles
- **Random responses** – Multiple tips per topic, selected randomly
- **Memory** – Remembers last topic and user name
- **Sentiment detection** – Responds empathetically to "worried", "curious", "frustrated"
- **Conversation flow** – Handles "another tip", "tell me more"
- **Conversation history** – View chat history with "show history"
- **10+ cybersecurity topics** – Passwords, phishing, safe browsing, 2FA, updates, malware, social media, backups, Wi‑Fi security, identity theft

### Part 3 – Advanced Features
- **Task Assistant with MySQL** – Add, view, complete, and delete tasks stored in a database
- **Cybersecurity Mini-Game (Quiz)** – 12+ questions with multiple-choice, instant feedback, and score tracking
- **Activity Log** – Tracks all bot actions (tasks added, quiz started, etc.)
- **NLP Simulation** – Flexible command parsing via chat:
  - `add task <title>`
  - `show tasks`
  - `complete task <title>`
  - `delete task <title>`
  - `start quiz`
  - `show activity log`
  - `show history`

---

## Technologies Used

- **C#** – Core programming language
- **.NET 8** – Framework
- **WPF (Windows Presentation Foundation)** – GUI framework
- **MySQL** – Database for task storage
- **MySql.Data** – MySQL connector for C#
- **GitHub Actions** – Continuous Integration (CI)
- **XAML** – UI design

---
## Requirements

- .NET 8 SDK
- Windows (for voice greeting)
- Visual Studio 2022 (recommended)
r
---

## How to Run

1. Clone: `git clone https://github.com/EMGPPT/prog6221-g3-2026-part2-st10446555.git`
2. Open `CybersecurityBotGUI.sln` in Visual Studio.
3. Restore NuGet packages.
4. Set up MySQL (see below).
5. Update `DatabaseHelper.cs` with your MySQL password.
6. Press `F5` to run.

---

## Database Setup

``sql
CREATE DATABASE IF NOT EXISTS CybersecurityBotDB;
USE CybersecurityBotDB;
CREATE TABLE Tasks (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(100) NOT NULL,
    Description TEXT,
    ReminderDate DATETIME NULL,
    IsCompleted BOOLEAN DEFAULT FALSE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

---

---

## Continuous Integration

GitHub Actions builds on every push (Windows).
https://github.com/EMGPPT/prog6221-g3-2026-poe-st10446555/actions


---

## Video Presentation

https://youtu.be/rqaL9y9MFQA 

---

## Acknowledgements

- ASCII art adapted from asciiart.eu
- Voice greeting recorded by student
- South African Department of Cybersecurity campaign concept

---

## References

Pieterse, H. 2021. The Cyber Threat Landscape in South Africa: A 10‑Year Review. *The African Journal of Information and Communication*, 28. doi: https://doi.org/10.23962/10539/32213.

Troelsen, A. and Japikse, P. 2021. *Pro C# 9 with .NET 5: Foundational Principles and Practices in Programming*. 10th ed. Apress. ISBN: 978-1-4842-6938-1.
