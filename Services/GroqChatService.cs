using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace optimus.Services
{
    public class GroqChatService : IChatService
    {
        private readonly HttpClient _httpClient;

        public GroqChatService()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
        }

        public async Task<string> GetResponseAsync(string userMessage, string detectedLang)
        {
            // Load configuration
            var config = ConfigService.Load();

            if (string.IsNullOrWhiteSpace(config.ApiKey))
            {
                throw new InvalidOperationException(
                    detectedLang == "tr" 
                    ? "Lütfen appsettings.json dosyasındaki 'ApiKey' alanına Groq API anahtarınızı giriniz."
                    : "Please enter your Groq API key in the 'ApiKey' field in appsettings.json."
                );
            }

            // System prompt according to language - general assistant (Forced English response)
            string systemPrompt = "You are Optimus, a friendly and expert AI assistant ready to help the user with any topic. You must respond in English at all times, even if the user messages you in another language.";

            // Create JSON request payload
            var requestBody = new
            {
                model = config.Model,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userMessage }
                }
            };

            string jsonPayload = JsonSerializer.Serialize(requestBody);

            // Construct HTTP request
            using var request = new HttpRequestMessage(HttpMethod.Post, config.BaseUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", config.ApiKey.Trim());
            request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            try
            {
                using var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    
                    // Specific quota or rate limit handling
                    if ((int)response.StatusCode == 429)
                    {
                        throw new HttpRequestException(
                            detectedLang == "tr"
                            ? "Groq API kota sınırına ulaşıldı veya çok fazla istek yapıldı. Lütfen biraz sonra tekrar deneyin."
                            : "Groq API quota limit reached or too many requests. Please try again in a moment."
                        );
                    }

                    throw new HttpRequestException(
                        detectedLang == "tr"
                        ? $"API Hatası ({response.StatusCode}): {errorContent}"
                        : $"API Error ({response.StatusCode}): {errorContent}"
                    );
                }

                string responseJson = await response.Content.ReadAsStringAsync();
                
                // Parse response
                using JsonDocument doc = JsonDocument.Parse(responseJson);
                JsonElement root = doc.RootElement;
                
                if (root.TryGetProperty("choices", out JsonElement choices) && 
                    choices.GetArrayLength() > 0)
                {
                    JsonElement firstChoice = choices[0];
                    if (firstChoice.TryGetProperty("message", out JsonElement message) &&
                        message.TryGetProperty("content", out JsonElement content))
                    {
                        return content.GetString() ?? "...";
                    }
                }

                return detectedLang == "tr" 
                    ? "Cevap formatı çözümlenemedi." 
                    : "Failed to parse the response format.";
            }
            catch (TaskCanceledException)
            {
                throw new TimeoutException(
                    detectedLang == "tr"
                    ? "Bağlantı zaman aşımına uğradı. Groq API yanıt vermedi (15 saniye sınırını aştı)."
                    : "Connection timed out. Groq API failed to respond within 15 seconds."
                );
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("quota") || ex.Message.Contains("429"))
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    detectedLang == "tr"
                    ? $"Bağlantı hatası: İnternet bağlantınızı kontrol edin veya daha sonra tekrar deneyin. Detay: {ex.Message}"
                    : $"Connection error: Please check your internet connection or try again later. Detail: {ex.Message}"
                );
            }
        }

        public async Task<string> GetConversationTitleAsync(string firstMessage)
        {
            var config = ConfigService.Load();
            if (string.IsNullOrWhiteSpace(config.ApiKey))
            {
                return firstMessage.Length > 24 ? firstMessage.Substring(0, 24) + "..." : firstMessage;
            }

            var requestBody = new
            {
                model = config.Model,
                messages = new[]
                {
                    new { role = "system", content = "You are a helper that summarizes a user's request into an extremely short conversation title of maximum 2-3 words. Respond ONLY with the title. Do not use quotes, punctuation, or explanations. Example: 'how do electric cars work' -> 'Electric Cars'. Example: 'hi do you use emojis' -> 'Emoji Support'." },
                    new { role = "user", content = firstMessage }
                },
                temperature = 0.5,
                max_tokens = 10
            };

            string jsonPayload = JsonSerializer.Serialize(requestBody);

            using var request = new HttpRequestMessage(HttpMethod.Post, config.BaseUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", config.ApiKey.Trim());
            request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            try
            {
                using var response = await _httpClient.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    string responseJson = await response.Content.ReadAsStringAsync();
                    using JsonDocument doc = JsonDocument.Parse(responseJson);
                    JsonElement root = doc.RootElement;
                    if (root.TryGetProperty("choices", out JsonElement choices) && choices.GetArrayLength() > 0)
                    {
                        string title = choices[0].GetProperty("message").GetProperty("content").GetString()?.Trim() ?? "";
                        if (!string.IsNullOrWhiteSpace(title))
                        {
                            title = title.Trim('"', '\'', ' ', '.');
                            return title;
                        }
                    }
                }
            }
            catch
            {
                // Fallback
            }

            return firstMessage.Length > 24 ? firstMessage.Substring(0, 24) + "..." : firstMessage;
        }
    }
}
