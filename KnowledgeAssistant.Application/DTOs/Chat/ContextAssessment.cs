namespace KnowledgeAssistant.Application.DTOs.Chat
{
    public class ContextAssessment
    {
        public bool CanAnswer { get; set; }
        public string Reason { get; set; } = string.Empty;
        public List<string> MissingInformation { get; set; } = [];
    }
}
