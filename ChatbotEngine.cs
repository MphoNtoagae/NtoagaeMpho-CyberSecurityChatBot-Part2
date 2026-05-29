using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbot
{
    public class ChatbotEngine
    {
        private Dictionary<string, string> userMemory;
        private string currentTopic = "";
        private List<string> conversationHistory;
        private Dictionary<string, List<string>> keywordResponses;
        private List<string> phishingTips;
        private List<string> generalTips;
        private List<string> encouragementMessages;
        private Random random;
        private Dictionary<string, List<string>> sentimentKeywords;

        public ChatbotEngine()
        {
            userMemory = new Dictionary<string, string>();
            conversationHistory = new List<string>();
            random = new Random();
            InitializeResponses();
            InitializeSentimentKeywords();
        }

        private void InitializeResponses()
        {
            keywordResponses = new Dictionary<string, List<string>>
            {
                ["password"] = new List<string>
                {
                    "🔐 Use strong passwords with 12+ characters, including uppercase, lowercase, numbers, and symbols.",
                    "Consider using a password manager like Bitwarden or LastPass.",
                    "Enable two-factor authentication (2FA) whenever possible."
                },
                ["scam"] = new List<string>
                {
                    "⚠️ Never share personal information with unknown callers or emails.",
                    "If something seems too good to be true, it probably is.",
                    "Block and report suspicious numbers immediately."
                },
                ["privacy"] = new List<string>
                {
                    "🛡️ Review your social media privacy settings regularly.",
                    "Use a VPN on public WiFi to encrypt your traffic.",
                    "Clear your browser cookies regularly."
                },
                ["phishing"] = new List<string>
                {
                    "Check email sender addresses carefully.",
                    "Never click links in suspicious emails.",
                    "Look for red flags: urgent language or grammar errors."
                },
                ["malware"] = new List<string>
                {
                    "Keep your antivirus software updated.",
                    "Don't download software from untrusted sources.",
                    "Enable automatic updates for your operating system."
                },
                ["backup"] = new List<string>
                {
                    "Follow the 3-2-1 backup rule.",
                    "Test your backups regularly.",
                    "Use both cloud and physical storage."
                }
            };

            phishingTips = new List<string>
            {
                "📧 Be cautious of emails asking for urgent action.",
                "🔗 Hover over links before clicking to verify URLs.",
                "📞 Scammers often impersonate tech support.",
                "📱 Never share verification codes with anyone.",
                "💳 Banks never ask for your PIN over email or phone."
            };

            generalTips = new List<string>
            {
                "💡 Update your software regularly.",
                "🌐 Use unique passwords for every account.",
                "📁 Encrypt sensitive files before storing in cloud.",
                "📱 Lock your phone and computer when away.",
                "❓ Think before you click!"
            };

            encouragementMessages = new List<string>
            {
                "You're doing great by learning about cybersecurity!",
                "Staying safe online is a journey. Keep building good habits!",
                "The fact that you're asking shows you care about your security.",
                "Small actions today prevent big problems tomorrow!"
            };
        }

        private void InitializeSentimentKeywords()
        {
            sentimentKeywords = new Dictionary<string, List<string>>
            {
                ["worried"] = new List<string> { "worried", "scared", "nervous", "anxious", "concerned", "afraid" },
                ["frustrated"] = new List<string> { "frustrated", "annoyed", "tired", "confused", "overwhelmed" },
                ["curious"] = new List<string> { "curious", "interested", "want to learn", "tell me", "explain" },
                ["grateful"] = new List<string> { "thanks", "helpful", "great", "awesome", "appreciate" }
            };
        }

        public string ProcessInput(string userInput)
        {
            string lowerInput = userInput.ToLower();

            conversationHistory.Add(userInput);
            if (conversationHistory.Count > 10)
                conversationHistory.RemoveAt(0);

            ExtractUserInfo(userInput);
            string sentiment = DetectSentiment(lowerInput);

            if (IsFollowUpRequest(lowerInput))
            {
                return HandleFollowUp(sentiment);
            }

            if (lowerInput.Contains("what do you know about me") || lowerInput.Contains("remember"))
            {
                return RecallUserInfo();
            }

            if (lowerInput.Contains("help") || lowerInput.Contains("commands"))
            {
                return ShowHelp();
            }

            string response = GetKeywordResponse(lowerInput);
            response = AdjustResponseForSentiment(response, sentiment);

            if (string.IsNullOrEmpty(response))
            {
                response = GetDefaultResponse();
            }

            StoreCurrentTopic(lowerInput);
            return response;
        }

        private void ExtractUserInfo(string input)
        {
            string lowerInput = input.ToLower();

            if (lowerInput.Contains("my name is") || lowerInput.Contains("i'm ") || lowerInput.Contains("i am "))
            {
                string[] patterns = { "my name is ", "i'm ", "i am " };
                foreach (string pattern in patterns)
                {
                    if (lowerInput.Contains(pattern))
                    {
                        int startIndex = lowerInput.IndexOf(pattern) + pattern.Length;
                        if (startIndex < input.Length)
                        {
                            string name = input.Substring(startIndex).Trim().Split(' ')[0];
                            if (!string.IsNullOrEmpty(name) && name.Length > 1)
                            {
                                userMemory["name"] = name;
                            }
                        }
                        break;
                    }
                }
            }

            string[] interestKeywords = { "interested in ", "like ", "want to know about " };
            foreach (string keyword in interestKeywords)
            {
                if (lowerInput.Contains(keyword))
                {
                    foreach (var topic in keywordResponses.Keys)
                    {
                        if (lowerInput.Contains(topic))
                        {
                            userMemory["interest"] = topic;
                            break;
                        }
                    }
                }
            }
        }

        private string DetectSentiment(string input)
        {
            foreach (var sentiment in sentimentKeywords)
            {
                foreach (string keyword in sentiment.Value)
                {
                    if (input.Contains(keyword))
                    {
                        return sentiment.Key;
                    }
                }
            }
            return "neutral";
        }

        private string AdjustResponseForSentiment(string response, string sentiment)
        {
            if (string.IsNullOrEmpty(response)) return response;

            switch (sentiment)
            {
                case "worried":
                    return "😟 I understand your concern. " + response + "\n\n" + GetRandomEncouragement();
                case "frustrated":
                    return "😤 I know this can be frustrating. " + response + "\n\n" + GetRandomEncouragement();
                case "curious":
                    return "🤔 Great question! " + response;
                case "grateful":
                    return "😊 You're very welcome! " + GetRandomEncouragement() + "\n\n" + response;
                default:
                    return response;
            }
        }

        private string GetKeywordResponse(string input)
        {
            foreach (var keyword in keywordResponses.Keys)
            {
                if (input.Contains(keyword))
                {
                    currentTopic = keyword;
                    List<string> responses = keywordResponses[keyword];
                    return responses[random.Next(responses.Count)];
                }
            }

            if (input.Contains("phishing"))
            {
                return GetRandomPhishingTip();
            }

            if (input.Contains("tip") || input.Contains("advice") || input.Contains("suggestion"))
            {
                return GetRandomGeneralTip();
            }

            return null;
        }

        private bool IsFollowUpRequest(string input)
        {
            string[] followUpPhrases = { "tell me more", "explain more", "another tip", "more information", "elaborate", "continue" };
            return followUpPhrases.Any(phrase => input.Contains(phrase)) && !string.IsNullOrEmpty(currentTopic);
        }

        private string HandleFollowUp(string sentiment)
        {
            if (keywordResponses.ContainsKey(currentTopic))
            {
                string response = keywordResponses[currentTopic][random.Next(keywordResponses[currentTopic].Count)];
                return AdjustResponseForSentiment("📚 Following up on " + currentTopic + ": " + response, sentiment);
            }
            return GetRandomGeneralTip();
        }

        private string RecallUserInfo()
        {
            if (userMemory.Count == 0)
            {
                return "I don't know much about you yet. Tell me your name or what cybersecurity topic interests you!";
            }

            string recall = "Here's what I remember about you:\n";
            if (userMemory.ContainsKey("name"))
            {
                recall += $"• Your name is {userMemory["name"]}\n";
            }
            if (userMemory.ContainsKey("interest"))
            {
                recall += $"• You're interested in {userMemory["interest"]}\n";
            }
            recall += "\nAs " + (userMemory.ContainsKey("name") ? userMemory["name"] : "someone interested in security") + ", keep learning about staying safe online!";

            return recall;
        }

        private void StoreCurrentTopic(string input)
        {
            foreach (var keyword in keywordResponses.Keys)
            {
                if (input.Contains(keyword))
                {
                    currentTopic = keyword;
                    break;
                }
            }
        }

        private string GetRandomPhishingTip()
        {
            return phishingTips[random.Next(phishingTips.Count)];
        }

        private string GetRandomGeneralTip()
        {
            return generalTips[random.Next(generalTips.Count)];
        }

        private string GetRandomEncouragement()
        {
            return encouragementMessages[random.Next(encouragementMessages.Count)];
        }

        private string GetDefaultResponse()
        {
            string[] defaultResponses = {
                "I'm not sure I understand. Try asking about passwords, privacy, scams, or phishing!",
                "Hmm, I didn't catch that. Would you like to know about password safety, online privacy, or how to spot scams?",
                "I specialize in cybersecurity topics. Ask me about passwords, privacy, phishing, or malware protection!"
            };
            return defaultResponses[random.Next(defaultResponses.Length)];
        }

        private string ShowHelp()
        {
            return @"📖 AVAILABLE COMMANDS & TOPICS:

🔐 Topics I can help with:
• password - Password safety tips
• scam - Avoid online scams  
• privacy - Protect your privacy
• phishing - Spot phishing attempts
• malware - Malware protection
• backup - Data backup strategies

💬 Conversation features:
• Tell me your name: 'My name is John'
• Share interests: 'I'm interested in privacy'
• Ask for follow-ups: 'Tell me more', 'Another tip'
• Recall memory: 'What do you know about me?'

Type any cybersecurity question to get started!";
        }

        public string GetMemoryStatus()
        {
            int memoryCount = userMemory.Count;
            return memoryCount > 0 ? $"Remembers {memoryCount} fact(s)" : "No stored memories yet";
        }
    }
}
