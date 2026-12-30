namespace LudwigJobHub.Models;

public sealed class CandidateProfile
{
    public int Id { get; set; } = 1;
    public string Name { get; set; } = "Ludwig Andersson";
    public string Email { get; set; } = "klopen942@hotmail.com";
    public string Phone { get; set; } = "072-182 68 66";
    public string Location { get; set; } = "Stockholm, Södermalm";
    public string Languages { get; set; } = "Svenska (modersmål), engelska (flytande)";
    public string Summary { get; set; } = "Nyexaminerad .NET Fullstack-utvecklare med erfarenhet av att modernisera affärskritiska system. Under LIA hos LilyTechnology/Securitas moderniserade jag ett JRuby/Rails-system till .NET 10 och Angular 21.";
    public string Experience { get; set; } = "Systemutvecklare, Collenta AB (november 2026–pågående): ASP.NET Core, funktionsanalys, kvalitetssäkring och förbättring av arbetsflöden.\nFullstack-utvecklare (LIA), LilyTechnology AB / Securitas (december 2025–april 2026): JRuby/Rails till .NET 10 + Angular 21; 52 REST-controllers, 140+ endpoints, 107 Angular-komponenter, laddningstid från cirka 8 sekunder till under 1 sekund, 815+ automatiserade tester, 85 % täckning samt Azure DevOps CI/CD.\nLeveransförare, Best/DHL/PostNord/ICA (2017–2024).\nIT-tekniker, Aerocrine / Circassia (2014–2015): datorer, OS-installation, backuper och felsökning.";
    public string Education { get; set; } = "KYH Yrkeshögskola, .NET Fullstack-utvecklare (YH-examen), 2024–2026.\nAxvalla Folkhögskola, spelutveckling, 2016–2017.\nThorildsplans Gymnasium, el- och energiprogrammet, dator- och kommunikationsteknik, 2011–2014.";
    public string Skills { get; set; } = "C#, .NET 10, ASP.NET Core, EF Core, REST API, xUnit, Angular, TypeScript, JavaScript, RxJS, HTML/CSS, SQL Server, EF Core Migrations, query-optimering, Azure DevOps, Azure, GitHub Actions, Docker, CI/CD, Git, Swagger/OpenAPI, Playwright, Moq, Scrum";
    public string Projects { get; set; } = "DevOps Monitoring Platform: .NET 10, ASP.NET Core, EF Core, SQL Server, Angular, Docker, GitHub Actions, Azure; 25 xUnit/Moq-tester.\nGCS Configuration (Securitas): enterprise-modernisering av larmscentralsystem.";
    public string PortfolioUrl { get; set; } = "";
    public string GithubUrl { get; set; } = "";
    public string LinkedInUrl { get; set; } = "";
    public string Preferences { get; set; } = "Junior .NET/C#/backend/ASP.NET Core/fullstack/systemutveckling; även QA, testautomation, integration och trainee. Stockholm förstahandsval, hybrid/distans prioriteras. Undvik senior-/lead-/arkitektroller och obligatoriska specialistkrav som inte stöds av profilen.";
    public string MasterCvText { get; set; } = "";
    public string MasterCvFileName { get; set; } = "";
    public DateTime? MasterCvUpdatedAt { get; set; }
}
