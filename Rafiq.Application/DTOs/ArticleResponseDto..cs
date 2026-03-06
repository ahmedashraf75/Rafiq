namespace Rafiq.Application.DTOs
{
    public class ArticleResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int ReadTimeMinutes { get; set; }

        public string MedicalDisclaimer { get; set; } = "هذه المعلومات توعوية فقط ولا تغني عن استشارة الطبيب المختص.";
        public string? TargetRiskLevel { get; set; }
    }
}