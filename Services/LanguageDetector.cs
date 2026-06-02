using System;
using System.Linq;

namespace optimus.Services
{
    public class LanguageDetector : ILanguageDetector
    {
        private static readonly string[] TurkishWords = {
            "ve", "bir", "bu", "ne", "araba", "motor", "araç", "nasılsın", "selam", 
            "merhaba", "evet", "hayır", "nedir", "hakkında", "bilgi", "nasıl", "hangi", 
            "özellikleri", "tekerlek", "fren", "şanzıman", "yakıt", "hız", "güç"
        };

        private static readonly string[] EnglishWords = {
            "the", "and", "you", "what", "car", "vehicle", "engine", "hello", "how", 
            "yes", "no", "is", "about", "spec", "specs", "specification", "specifications", 
            "wheel", "brake", "gearbox", "transmission", "fuel", "speed", "power", "hi"
        };

        private static readonly char[] TurkishChars = {
            'ş', 'ı', 'ğ', 'ç', 'ö', 'ü', 'Ş', 'İ', 'Ğ', 'Ç', 'Ö', 'Ü'
        };

        public string DetectLanguage(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "tr";

            text = text.ToLowerInvariant();

            int trScore = 0;
            int enScore = 0;

            // 1. Check for specific Turkish characters (strong indicator)
            foreach (char c in text)
            {
                if (TurkishChars.Contains(c))
                {
                    trScore += 3; // Give high weight to Turkish letters
                }
            }

            // 2. Tokenize and count common words
            string[] tokens = text.Split(new[] { ' ', '.', ',', '?', '!', ';', ':', '-', '\n', '\r' }, 
                                         StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (TurkishWords.Contains(token))
                {
                    trScore += 2;
                }
                else if (EnglishWords.Contains(token))
                {
                    enScore += 2;
                }
            }

            // Default to Turkish if they tie or if Turkish has higher score
            return trScore >= enScore ? "tr" : "en";
        }
    }
}
