namespace optimus.Services
{
    public interface ILanguageDetector
    {
        /// <summary>
        /// Detects if the language of the given text is Turkish ("tr") or English ("en").
        /// </summary>
        string DetectLanguage(string text);
    }
}
