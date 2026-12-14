namespace VeterinerKlinigi.Services
{
    public interface IClinicAiAssistantService
    {
        Task<string> AskAssistantAsync(string userPrompt);
    }
}