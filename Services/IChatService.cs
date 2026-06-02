using System.Threading.Tasks;

namespace optimus.Services
{
    public interface IChatService
    {
        /// <summary>
        /// Sends the user message to the Groq API and retrieves the response asynchronously.
        /// </summary>
        Task<string> GetResponseAsync(string userMessage, string detectedLang);

        /// <summary>
        /// Asks the LLM to generate a short 2-3 word title summarizing the first user message.
        /// </summary>
        Task<string> GetConversationTitleAsync(string firstMessage);
    }
}
