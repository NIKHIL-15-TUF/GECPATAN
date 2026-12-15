namespace GECPatan.Api.Models.Dtos
{
    // Public shape of the current principal. Deliberately NOT exposed:
    // phone number, date of birth, transfer info, audit columns.
    public class PrincipalDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Designation { get; set; } = "Principal";
        public string? Email { get; set; }
        public string? PhotoPath { get; set; }
        public string? Message { get; set; }
        public string? AreaOfInterest { get; set; }

        public string? Qualification { get; set; }          // "Ph.D., M.E., B.E."
        public int ExperienceYears { get; set; }
        public DateTime? DateOfJoiningInstitute { get; set; }
        public DateTime? DateOfJoiningDept { get; set; }

        public PrincipalPublicationSummaryDto Summary { get; set; } = new();
        public List<PrincipalQualificationDto> Qualifications { get; set; } = new();
        public List<PrincipalExperienceDto> Experiences { get; set; } = new();
        public List<PrincipalPublicationDto> Publications { get; set; } = new();
        public List<PrincipalBookDto> Books { get; set; } = new();
        public List<PrincipalExpertTalkDto> ExpertTalks { get; set; } = new();
        public List<PrincipalAchievementDto> Achievements { get; set; } = new();
        public List<string> Memberships { get; set; } = new();

        // Admin-created custom sections (DynamicSection with PageType.Principal), visible only, in display order.
        public List<PrincipalDynamicSectionDto> DynamicSections { get; set; } = new();
    }

    public class PrincipalDynamicSectionDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        // RichText | PDFViewer | PDFDownload | ImageGallery | FileList | Table | ExternalLink
        public string SectionType { get; set; } = "RichText";
        public string? HtmlContent { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public string? ExternalUrl { get; set; }
        public List<PrincipalDynamicSectionFileDto> Files { get; set; } = new();
    }

    public class PrincipalDynamicSectionFileDto
    {
        public string FilePath { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string FileType { get; set; } = "Image";
    }

    public class PrincipalPublicationSummaryDto
    {
        public int Books { get; set; }
        public int ResearchPublications { get; set; }   // journals + conferences
        public int Patents { get; set; }
    }

    public class PrincipalQualificationDto
    {
        public string Degree { get; set; } = string.Empty;
        public string? University { get; set; }
        public string? Year { get; set; }
        public string? Result { get; set; }
    }

    public class PrincipalExperienceDto
    {
        public string Designation { get; set; } = string.Empty;
        public string? Organization { get; set; }
        public string? Place { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }      // null = till date
        public string Duration { get; set; } = string.Empty;
    }

    public class PrincipalPublicationDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Venue { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Year { get; set; }
        public string? DOI { get; set; }
    }

    public class PrincipalBookDto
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

    public class PrincipalExpertTalkDto
    {
        public string? Year { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string? Place { get; set; }
        public string? Details { get; set; }
    }

    public class PrincipalAchievementDto
    {
        public string Text { get; set; } = string.Empty;
        public string? Year { get; set; }
    }
}