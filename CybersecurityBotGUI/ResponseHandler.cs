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

namespace CybersecurityBotGUI
{
    /// Handles generating responses based on user input.
    public class ResponseHandler
    {
        private string userName;
        private string lastTopic = "";
        private Random random = new Random();

        // ------------------- RESPONSE POOLS -------------------

        private string[] passwordTips = {
            "🔐 Use a unique, strong password for each account. Combine uppercase, lowercase, numbers, and symbols.",
            "🔑 A passphrase like 'PurpleElephant$42' is stronger than a short password with symbols.",
            "🛡️ Never reuse passwords. Enable two-factor authentication for extra security.",
            "📝 Consider using a password manager to generate and store complex passwords.",
            "❓ Avoid using personal info (birthdays, names) in your passwords. Hackers can guess those easily.",
            "🔄 Change critical passwords every 3-6 months, especially for email and banking."
        };

        private string[] phishingTips = {
            "🎣 Never click suspicious links. Always check the sender's email address.",
            "⚠️ Be cautious of urgent requests for money or personal data. Legitimate companies won't ask for your password via email.",
            "📧 Report phishing emails to your provider. Hover over links to see the real URL before clicking.",
            "🔍 Look for spelling mistakes or odd domain names – common signs of phishing.",
            "📞 If an email claims to be from your bank, call them directly using a known number, not the one in the email.",
            "🧠 Remember: if it seems too good to be true or tries to scare you, it's probably a scam."
        };

        private string[] safeBrowsingTips = {
            "🌐 Use HTTPS websites. Look for the padlock icon in the address bar.",
            "🔒 Avoid entering personal info on public Wi-Fi. Use a VPN if possible.",
            "🕵️‍♂️ Install ad-blockers and script blockers. Keep your browser updated.",
            "🚫 Don't save passwords in your browser unless it's a trusted, encrypted password manager.",
            "🧹 Regularly clear your browsing history, cache, and cookies to reduce tracking.",
            "🛡️ Use a reputable antivirus with web protection."
        };

        private string[] twoFaTips = {
            "🔐 Two-factor authentication adds a second layer of security. Use an authenticator app, not SMS.",
            "📱 Enable 2FA on all important accounts. It prevents hackers from logging in even if they have your password.",
            "🗝️ Backup codes: store them safely in case you lose access to your 2FA device.",
            "🔄 Use app-based 2FA (Google Authenticator, Microsoft Authenticator) – more secure than SMS.",
            "✅ Many services offer 2FA – enable it for email, social media, banking, and cloud storage."
        };

        private string[] updateTips = {
            "🔄 Always install updates promptly – they contain critical security patches.",
            "📅 Set automatic updates for your OS and apps to close security holes.",
            "🔧 Don't ignore firmware updates for your router and smart devices.",
            "⚠️ Outdated software is a top way hackers gain access. Update regularly.",
            "📲 Mobile devices need updates too – keep your phone's OS and apps current."
        };

        private string[] malwareTips = {
            "🦠 Install a reputable antivirus and keep it updated. Run regular scans.",
            "🚫 Avoid downloading software from untrusted websites. Use official stores or developer sites.",
            "📎 Don't open email attachments from unknown senders – they may contain ransomware.",
            "🔒 Keep your firewall enabled. It blocks unauthorised access to your device.",
            "🧹 Use Windows Defender (built-in) if you don't have third-party antivirus – it's decent and free."
        };

        private string[] socialMediaTips = {
            "👥 Adjust privacy settings to 'friends only' or tighter. Don't share your location publicly.",
            "❌ Don't accept friend requests from strangers – they may be fake accounts for stalking or scams.",
            "🔐 Use a unique password for each social platform. Enable 2FA.",
            "📸 Be careful what you post – personal info can be used for identity theft.",
            "🚫 Avoid clicking suspicious links in DMs, even from friends (their account might be hacked)."
        };

        private string[] dataBackupTips = {
            "💾 Regularly back up important files to an external drive or cloud service.",
            "🔁 Use the 3-2-1 rule: 3 copies, 2 different media, 1 offsite backup.",
            "🕒 Test your backups occasionally to ensure they work.",
            "☁️ Encrypt sensitive backups, especially if stored online.",
            "📀 Automate backups so you don't forget."
        };

        private string[] wifiSecurityTips = {
            "📶 Change your router's default admin password. Use WPA3 or WPA2 encryption.",
            "🏠 Disable WPS (Wi-Fi Protected Setup) – it has vulnerabilities.",
            "👥 Create a guest network for visitors so they can't access your main devices.",
            "🕵️‍♂️ Turn off your Wi-Fi when you leave home for long periods.",
            "🔄 Regularly update your router's firmware."
        };

        private string[] identityTheftTips = {
            "🆔 Shred documents with personal info before throwing them away.",
            "📊 Monitor your bank and credit card statements monthly for unauthorised transactions.",
            "🔒 Freeze your credit if you suspect identity theft – it prevents new accounts being opened in your name.",
            "📧 Be wary of unsolicited calls or emails asking for your ID number or financial details.",
            "📱 Use a password manager and 2FA to protect accounts containing sensitive info."
        };

        private string[] howAreYou = {
            "I'm just a program, but I'm here to help you stay safe online!",
            "Doing great! How can I assist you with cybersecurity today?",
            "I'm functioning perfectly. Let's talk about keeping you safe online.",
            "All systems secure! Thanks for asking. What can I help you with?"
        };

        private string[] botIdentity = {
            "I'm a Cybersecurity Awareness Bot created as part of a university project to educate South Africans.",
            "My purpose is to give you simple, practical tips to stay safe from online threats.",
            "I was built with C# and .NET. I know about passwords, phishing, safe browsing, 2FA, and more.",
            "Think of me as your friendly cybersecurity assistant. I don't store your personal data."
        };

        private string[] compliments = {
            "Thank you! I try my best to help keep you safe.",
            "You're too kind! I'm happy to assist with cybersecurity awareness.",
            "Thanks! Is there a cybersecurity topic you'd like to learn about?",
            "I appreciate that. Let me know if you need any tips."
        };

        public ResponseHandler(string userName)
        {
            this.userName = userName;
        }

        public string GetResponse(string input)
        {
            string lower = input.ToLower();

            // Sentiment detection
            if (lower.Contains("worried") || lower.Contains("scared") || lower.Contains("nervous"))
            {
                string topic = ExtractTopic(lower);
                if (!string.IsNullOrEmpty(topic))
                    lastTopic = topic;
                return $"I understand that cybersecurity can feel overwhelming, {userName}. Don't worry – I'll give you simple, practical tips to stay safe. " + GetRandomTipForTopic(lastTopic);
            }
            if (lower.Contains("curious") || lower.Contains("interested"))
            {
                string topic = ExtractTopic(lower);
                if (!string.IsNullOrEmpty(topic))
                    lastTopic = topic;
                return $"That's great, {userName}! Curiosity is the first step to becoming cyber‑aware. Let me share a useful tip with you. " + GetRandomTipForTopic(lastTopic);
            }
            if (lower.Contains("frustrated") || lower.Contains("confused"))
            {
                string topic = ExtractTopic(lower);
                if (!string.IsNullOrEmpty(topic))
                    lastTopic = topic;
                return $"I hear you, {userName}. Cybersecurity can be confusing. Let's take it step by step. " + GetRandomTipForTopic(lastTopic);
            }

            // Conversation flow: "another tip", "tell me more", "explain more"
            if (lower.Contains("another tip") || lower.Contains("tell me more") || lower.Contains("explain more"))
            {
                if (!string.IsNullOrEmpty(lastTopic))
                {
                    return $"Sure, here's another tip about {lastTopic}: " + GetRandomTipForTopic(lastTopic);
                }
                else
                {
                    return "Please ask me about a specific topic first, like passwords, phishing, or safe browsing.";
                }
            }

            // Keyword recognition (expanded topics)
            if (lower.Contains("password") || lower.Contains("passwords"))
            {
                lastTopic = "passwords";
                return passwordTips[random.Next(passwordTips.Length)];
            }
            if (lower.Contains("phish") || lower.Contains("scam"))
            {
                lastTopic = "phishing";
                return phishingTips[random.Next(phishingTips.Length)];
            }
            if (lower.Contains("safe browsing") || lower.Contains("browsing") || lower.Contains("safe web"))
            {
                lastTopic = "safe browsing";
                return safeBrowsingTips[random.Next(safeBrowsingTips.Length)];
            }
            if (lower.Contains("2fa") || lower.Contains("two factor") || lower.Contains("two-factor"))
            {
                lastTopic = "two-factor authentication";
                return twoFaTips[random.Next(twoFaTips.Length)];
            }
            if (lower.Contains("update") || lower.Contains("updates") || lower.Contains("patch"))
            {
                lastTopic = "software updates";
                return updateTips[random.Next(updateTips.Length)];
            }
            if (lower.Contains("malware") || lower.Contains("virus") || lower.Contains("ransomware") || lower.Contains("trojan"))
            {
                lastTopic = "malware protection";
                return malwareTips[random.Next(malwareTips.Length)];
            }
            if (lower.Contains("social media") || lower.Contains("facebook") || lower.Contains("instagram") || lower.Contains("twitter"))
            {
                lastTopic = "social media safety";
                return socialMediaTips[random.Next(socialMediaTips.Length)];
            }
            if (lower.Contains("backup") || lower.Contains("data loss"))
            {
                lastTopic = "data backup";
                return dataBackupTips[random.Next(dataBackupTips.Length)];
            }
            if (lower.Contains("wifi") || lower.Contains("wi-fi") || lower.Contains("wireless"))
            {
                lastTopic = "Wi-Fi security";
                return wifiSecurityTips[random.Next(wifiSecurityTips.Length)];
            }
            if (lower.Contains("identity theft") || lower.Contains("id theft"))
            {
                lastTopic = "identity theft prevention";
                return identityTheftTips[random.Next(identityTheftTips.Length)];
            }

            // Small talk, compliments, bot identity
            if (lower.Contains("how are you"))
            {
                return howAreYou[random.Next(howAreYou.Length)];
            }
            if (lower.Contains("who are you") || lower.Contains("what are you"))
            {
                return botIdentity[random.Next(botIdentity.Length)];
            }
            if (lower.Contains("good bot") || lower.Contains("you're great") || lower.Contains("thanks bot"))
            {
                return compliments[random.Next(compliments.Length)];
            }
            if (lower.Contains("purpose") || lower.Contains("what can you do"))
            {
                return $"I'm your Cybersecurity Assistant, {userName}. I can give tips on passwords, phishing, safe browsing, 2FA, updates, malware, social media safety, backups, Wi‑Fi security, and identity theft. Just ask!";
            }
            if (lower.Contains("help") || lower.Contains("what can i ask"))
            {
                return "You can ask me about:\n" +
                       "- Password safety\n" +
                       "- Phishing scams\n" +
                       "- Safe browsing\n" +
                       "- Two-factor authentication (2FA)\n" +
                       "- Software updates\n" +
                       "- Malware & viruses\n" +
                       "- Social media privacy\n" +
                       "- Data backup\n" +
                       "- Wi‑Fi security\n" +
                       "- Identity theft prevention\n\n" +
                       "💬 You can also manage tasks and quiz by typing:\n" +
                       "   • 'add task <title>' – add a new task\n" +
                       "   • 'show tasks' – list all your tasks\n" +
                       "   • 'complete task <title>' – mark a task as done\n" +
                       "   • 'delete task <title>' – remove a task\n" +
                       "   • 'start quiz' – begin the cybersecurity quiz\n" +
                       "   • 'show activity log' – see recent bot actions\n" +
                       "   • 'show history' – see our conversation history\n\n" +
                       "Or just say 'how are you' or 'who are you' to chat!";
            }
            if (lower.Contains("thank"))
            {
                return $"You're welcome, {userName}! Stay safe online.";
            }
            if (lower.Contains("bye") || lower.Contains("goodbye") || lower.Contains("exit"))
            {
                return $"Goodbye, {userName}! Remember to stay cyber safe.";
            }

            // Default fallback
            return "I didn't quite understand that. Could you rephrase? Try asking about password safety, phishing, safe browsing, or type 'help' for a full list of topics.";
        }

        // Helper: random tip for last known topic
        private string GetRandomTipForTopic(string topic)
        {
            switch (topic.ToLower())
            {
                case "passwords":
                    return passwordTips[random.Next(passwordTips.Length)];
                case "phishing":
                    return phishingTips[random.Next(phishingTips.Length)];
                case "safe browsing":
                    return safeBrowsingTips[random.Next(safeBrowsingTips.Length)];
                case "two-factor authentication":
                    return twoFaTips[random.Next(twoFaTips.Length)];
                case "software updates":
                    return updateTips[random.Next(updateTips.Length)];
                case "malware protection":
                    return malwareTips[random.Next(malwareTips.Length)];
                case "social media safety":
                    return socialMediaTips[random.Next(socialMediaTips.Length)];
                case "data backup":
                    return dataBackupTips[random.Next(dataBackupTips.Length)];
                case "wi-fi security":
                    return wifiSecurityTips[random.Next(wifiSecurityTips.Length)];
                case "identity theft prevention":
                    return identityTheftTips[random.Next(identityTheftTips.Length)];
                default:
                    return "Let me give you a general tip: always keep your software updated, use strong passwords, and enable 2FA where possible.";
            }
        }
        private string ExtractTopic(string lowerInput)
        {
            if (lowerInput.Contains("password") || lowerInput.Contains("passwords"))
                return "passwords";
            if (lowerInput.Contains("phish") || lowerInput.Contains("scam"))
                return "phishing";
            if (lowerInput.Contains("safe browsing") || lowerInput.Contains("browsing") || lowerInput.Contains("safe web"))
                return "safe browsing";
            if (lowerInput.Contains("2fa") || lowerInput.Contains("two factor") || lowerInput.Contains("two-factor"))
                return "two-factor authentication";
            if (lowerInput.Contains("update") || lowerInput.Contains("updates") || lowerInput.Contains("patch"))
                return "software updates";
            if (lowerInput.Contains("malware") || lowerInput.Contains("virus") || lowerInput.Contains("ransomware"))
                return "malware protection";
            if (lowerInput.Contains("social media") || lowerInput.Contains("facebook") || lowerInput.Contains("instagram"))
                return "social media safety";
            if (lowerInput.Contains("backup") || lowerInput.Contains("data loss"))
                return "data backup";
            if (lowerInput.Contains("wifi") || lowerInput.Contains("wi-fi") || lowerInput.Contains("wireless"))
                return "wi-fi security";
            if (lowerInput.Contains("identity theft") || lowerInput.Contains("id theft"))
                return "identity theft prevention";
            return null;
        }
    }
}