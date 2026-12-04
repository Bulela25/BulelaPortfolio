namespace BulelaPortfolio.Models;

// Mirrors Data/profile.json. Edit the JSON file to change the site's content.
public class Profile
{
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public string Location { get; set; } = "";
    public string Intro { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Github { get; set; } = "";
    public string Linkedin { get; set; } = "";
    public string CvFile { get; set; } = "";
    public List<PipelineRun> Pipelines { get; set; } = new();
    public List<Experience> Experience { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public List<SkillGroup> Skills { get; set; } = new();
    public List<Education> Education { get; set; } = new();
    public List<string> Languages { get; set; } = new();

    public string FirstName => Name.Split(' ', 2)[0];
    public string Surname => Name.Contains(' ') ? Name.Split(' ', 2)[1] : "";
}

public class PipelineRun
{
    public string Project { get; set; } = "";
    public string Detail { get; set; } = "";
    public string Tool { get; set; } = "";
}

public class Experience
{
    public string Title { get; set; } = "";
    public string Organisation { get; set; } = "";
    public string Client { get; set; } = "";
    public string Period { get; set; } = "";
    public string Summary { get; set; } = "";
    public List<string> Points { get; set; } = new();
    public List<string> Stack { get; set; } = new();
    public string Link { get; set; } = "";
}

public class Project
{
    public string Name { get; set; } = "";
    public string Tagline { get; set; } = "";
    public List<string> Points { get; set; } = new();
    public List<string> Stack { get; set; } = new();
    public string Link { get; set; } = "";
}

public class SkillGroup
{
    public string Group { get; set; } = "";
    public List<string> Items { get; set; } = new();
}

public class Education
{
    public string Qualification { get; set; } = "";
    public string School { get; set; } = "";
    public string Period { get; set; } = "";
    public string Note { get; set; } = "";
}

public class ContactMessage
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime SentAtUtc { get; set; }
}
