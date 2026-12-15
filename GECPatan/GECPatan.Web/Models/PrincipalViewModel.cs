namespace GECPatan.Web.Models
{
    // Mirrors the Api's PrincipalDto (JSON is matched by property name, case-insensitive).
    public class PrincipalViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Designation { get; set; } = "Principal";
        public string? Email { get; set; }
        public string? PhotoPath { get; set; }          // made absolute by PrincipalApiService
        public string? Message { get; set; }
        public string? AreaOfInterest { get; set; }
        public string? Qualification { get; set; }
        public int ExperienceYears { get; set; }
        public DateTime? DateOfJoiningInstitute { get; set; }
        public DateTime? DateOfJoiningDept { get; set; }

        public PrincipalSummaryVM Summary { get; set; } = new();
        public List<PrincipalQualificationRowVM> Qualifications { get; set; } = new();
        public List<PrincipalExperienceRowVM> Experiences { get; set; } = new();
        public List<PrincipalPublicationRowVM> Publications { get; set; } = new();
        public List<PrincipalBookRowVM> Books { get; set; } = new();
        public List<PrincipalExpertTalkRowVM> ExpertTalks { get; set; } = new();
        public List<PrincipalAchievementRowVM> Achievements { get; set; } = new();
        public List<string> Memberships { get; set; } = new();
        public List<PrincipalDynamicSectionVM> DynamicSections { get; set; } = new();
    }

    public class PrincipalDynamicSectionVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string SectionType { get; set; } = "RichText";   // RichText | PDFViewer | PDFDownload | ImageGallery | FileList | Table | ExternalLink
        public string? HtmlContent { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public string? ExternalUrl { get; set; }
        public List<PrincipalDynamicSectionFileVM> Files { get; set; } = new();
    }

    public class PrincipalDynamicSectionFileVM
    {
        public string FilePath { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string FileType { get; set; } = "Image";
    }

    public class PrincipalSummaryVM
    {
        public int Books { get; set; }
        public int ResearchPublications { get; set; }
        public int Patents { get; set; }
    }

    public class PrincipalQualificationRowVM
    {
        public string Degree { get; set; } = string.Empty;
        public string? University { get; set; }
        public string? Year { get; set; }
        public string? Result { get; set; }
    }

    public class PrincipalExperienceRowVM
    {
        public string Designation { get; set; } = string.Empty;
        public string? Organization { get; set; }
        public string? Place { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Duration { get; set; } = string.Empty;
    }

    public class PrincipalPublicationRowVM
    {
        public string Title { get; set; } = string.Empty;
        public string? Venue { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Year { get; set; }
        public string? DOI { get; set; }
    }

    public class PrincipalBookRowVM
    {
        public string Title { get; set; } = string.Empty;
        public string? BookCode { get; set; }
        public string? University { get; set; }
        public string? Branch { get; set; }
        public string? Semester { get; set; }
        public string? ISBN { get; set; }
        public string? Publisher { get; set; }
        public string? ContentTopics { get; set; }
    }

    public class PrincipalExpertTalkRowVM
    {
        public string? Year { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string? Place { get; set; }
        public string? Details { get; set; }
    }

    public class PrincipalAchievementRowVM
    {
        public string Text { get; set; } = string.Empty;
        public string? Year { get; set; }
    }
}