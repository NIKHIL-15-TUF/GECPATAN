using GECPatan.Api.Models.Dtos;
using GECPatan.Core.Data;
using GECPatan.Core.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GECPatan.Api.Controllers
{
    // GET /api/principal  ->  the CURRENT ACTIVE principal (public, read-only)
    [ApiController]
    [Route("api/[controller]")]
    public class PrincipalController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PrincipalController> _logger;

        public PrincipalController(ApplicationDbContext context, ILogger<PrincipalController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PrincipalDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PrincipalDto>> Get(CancellationToken ct)
        {
            // Only the current active principal. If bad data ever leaves two active,
            // the latest joiner wins (deterministic). Soft-deleted children excluded.
            var p = await _context.Principals
                .AsNoTracking()
                .AsSplitQuery()
                .Where(x => x.IsActive && !x.IsDeleted)
                .Include(x => x.Qualifications.Where(c => !c.IsDeleted).OrderBy(c => c.DisplayOrder))
                .Include(x => x.Experiences.Where(c => !c.IsDeleted))
                .Include(x => x.Publications.Where(c => !c.IsDeleted).OrderBy(c => c.DisplayOrder))
                .Include(x => x.BookPublications.Where(c => !c.IsDeleted).OrderBy(c => c.DisplayOrder))
                .Include(x => x.ExpertTalks.Where(c => !c.IsDeleted).OrderBy(c => c.DisplayOrder))
                .Include(x => x.Achievements.Where(c => !c.IsDeleted).OrderBy(c => c.DisplayOrder))
                .Include(x => x.Memberships.Where(c => !c.IsDeleted).OrderBy(c => c.DisplayOrder))
                .Include(x => x.Patents.Where(c => !c.IsDeleted))
                .OrderByDescending(x => x.DateOfJoiningInstitute)
                .ThenByDescending(x => x.Id)
                .FirstOrDefaultAsync(ct);

            if (p == null)
            {
                _logger.LogWarning("No active principal found.");
                return NotFound();
            }

            // Custom sections the admin added for the principal page (PageType.Principal, PageId = principal id).
            var sections = await _context.DynamicSections
                .AsNoTracking()
                .Where(s => s.PageType == PageType.Principal && s.PageId == p.Id && s.IsVisible && !s.IsDeleted)
                .Include(s => s.Files.Where(f => !f.IsDeleted).OrderBy(f => f.DisplayOrder))
                .OrderBy(s => s.DisplayOrder).ThenBy(s => s.Id)
                .ToListAsync(ct);

            var exps = p.Experiences.OrderByDescending(e => e.FromDate).ToList();   // newest first
            var firstStart = p.Experiences.Where(e => e.FromDate.HasValue).Min(e => e.FromDate)
                             ?? p.DateOfJoiningInstitute;

            var dto = new PrincipalDto
            {
                Id = p.Id,
                Name = p.Name,
                Designation = p.Designation ?? "Principal",
                Email = p.Email,
                PhotoPath = p.PhotoPath,
                Message = p.Message,
                AreaOfInterest = p.AreaOfInterest,
                Qualification = string.Join(", ", p.Qualifications.Select(q => q.Degree)),
                ExperienceYears = firstStart.HasValue
                    ? (int)((DateTime.Now - firstStart.Value).TotalDays / 365.25) : 0,
                DateOfJoiningInstitute = p.DateOfJoiningInstitute,
                DateOfJoiningDept = p.DateOfJoiningDept,

                Summary = new PrincipalPublicationSummaryDto
                {
                    Books = p.BookPublications.Count,
                    ResearchPublications = p.Publications.Count,
                    Patents = p.Patents.Count
                },

                Qualifications = p.Qualifications.Select(q => new PrincipalQualificationDto
                {
                    Degree = q.Degree, University = q.University, Year = q.Year, Result = q.Result
                }).ToList(),

                Experiences = exps.Select(e => new PrincipalExperienceDto
                {
                    Designation = e.Designation,
                    Organization = e.Organization,
                    Place = e.Place,
                    FromDate = e.FromDate,
                    ToDate = e.ToDate,
                    Duration = FormatDuration(e.FromDate, e.ToDate)
                }).ToList(),

                Publications = p.Publications.Select(x => new PrincipalPublicationDto
                {
                    Title = x.Title, Venue = x.JournalOrConference, Type = x.Type, Year = x.Year, DOI = x.DOI
                }).ToList(),

                Books = p.BookPublications.Select(b => new PrincipalBookDto
                {
                    Title = b.Title, BookCode = b.BookCode, University = b.University, Branch = b.Branch,
                    Semester = b.Semester, ISBN = b.ISBN, Publisher = b.Publisher, ContentTopics = b.ContentTopics
                }).ToList(),

                ExpertTalks = p.ExpertTalks.Select(t => new PrincipalExpertTalkDto
                {
                    Year = t.Year, Subject = t.Subject, Place = t.Place, Details = t.Details
                }).ToList(),

                Achievements = p.Achievements.Select(a => new PrincipalAchievementDto
                {
                    Text = a.AchievementText, Year = a.Year
                }).ToList(),

                Memberships = p.Memberships.Select(m => m.MembershipText).ToList(),

                DynamicSections = sections.Select(s => new PrincipalDynamicSectionDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    SectionType = s.SectionType.ToString(),
                    HtmlContent = s.HtmlContent,
                    FilePath = s.FilePath,
                    FileName = s.FileName,
                    ExternalUrl = s.ExternalUrl,
                    Files = s.Files.Select(f => new PrincipalDynamicSectionFileDto
                    {
                        FilePath = f.FilePath, Title = f.Title, FileType = f.FileType
                    }).ToList()
                }).ToList()
            };

            return Ok(dto);
        }

        private static string FormatDuration(DateTime? from, DateTime? to)
        {
            if (!from.HasValue) return string.Empty;
            var days = ((to ?? DateTime.Now) - from.Value).TotalDays;
            if (days < 0) return string.Empty;
            int yrs = (int)(days / 365.25);
            int mos = (int)((days % 365.25) / 30.44);
            return $"{yrs} Yrs {mos} Months";
        }
    }
}