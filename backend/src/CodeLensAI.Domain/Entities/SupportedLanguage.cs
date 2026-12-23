namespace CodeLensAI.Domain.Entities;

public class SupportedLanguage
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public int Phase { get; set; } = 2;
    public string Description { get; set; } = string.Empty;
    public string? SampleCode { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
