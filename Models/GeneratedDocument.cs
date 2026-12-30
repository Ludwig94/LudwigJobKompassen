namespace LudwigJobHub.Models;

public sealed class GeneratedDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid JobApplicationId { get; set; }
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Content { get; set; } = "";
    public string ContentType { get; set; } = "text/plain";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
