using System;
using System.IO;
using System.Text.Json;

namespace optimus.Services
{
    public class ConfigService
    {
        public string ApiKey { get; set; } = "";
        public string Model { get; set; } = "llama3-8b-8192";
        public string BaseUrl { get; set; } = "https://api.groq.com/openai/v1/chat/completions";

        public static ConfigService Load()
        {
            try
            {
                // AppContext.BaseDirectory usually points to bin/Debug/...
                // We also check directory above if not found.
                string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                
                if (!File.Exists(path))
                {
                    // Fallback to current working directory or parent directories
                    path = "appsettings.json";
                }

                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    using JsonDocument doc = JsonDocument.Parse(json);
                    JsonElement root = doc.RootElement;
                    if (root.TryGetProperty("Groq", out JsonElement groqElement))
                    {
                        var config = new ConfigService();
                        if (groqElement.TryGetProperty("ApiKey", out JsonElement apiKey))
                            config.ApiKey = apiKey.GetString() ?? "";
                        if (groqElement.TryGetProperty("Model", out JsonElement model))
                            config.Model = model.GetString() ?? "llama3-8b-8192";
                        if (groqElement.TryGetProperty("BaseUrl", out JsonElement baseUrl))
                            config.BaseUrl = baseUrl.GetString() ?? "https://api.groq.com/openai/v1/chat/completions";
                        return config;
                    }
                }
            }
            catch
            {
                // Ignore and use default
            }
            return new ConfigService();
        }
    }
}
