namespace LudwigJobHub.Models;

public sealed class JobApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Company { get; set; } = "";
    public string Url { get; set; } = "";
    public string ApplicationUrl { get; set; } = "";
    public string Location { get; set; } = "";
    public string WorkMode { get; set; } = "";
    public string EmploymentType { get; set; } = "";
    public string Salary { get; set; } = "";
    public DateTime? PublishedAt { get; set; }
    public DateTime? Deadline { get; set; }
    public string Description { get; set; } = "";
    public string Stage { get; set; } = "Discovered";
    public string Source { get; set; } = "Manual";
    public bool IsTraineeProgram { get; set; }
    public string ApplicationOpensText { get; set; } = "";
    public string ApplicationDeadlineText { get; set; } = "";
    public string ProgramStartText { get; set; } = "";
    public int OverallScore { get; set; }
    public int TechnicalScore { get; set; }
    public int ExperienceScore { get; set; }
    public int LocationScore { get; set; }
    public int JuniorScore { get; set; }
    public string MatchJson { get; set; } = "{}";
    public string Notes { get; set; } = "";
    public DateTime? FollowUpDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
