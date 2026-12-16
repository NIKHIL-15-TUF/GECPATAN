using System.Text.RegularExpressions;
using GECPatan.Web.Models.Dtos;

namespace GECPatan.Web.Models
{
    // View-ready shape of a CMS "dynamic section". Everything the shared partials
    // (_DynamicSectionTabs / _DynamicSectionContent) need is resolved here, so the
    // Razor views stay free of path/URL/id logic and Committee + Department render
    // sections identically.
    public class DynamicSectionViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        // Unique, DOM-safe id of the tab panel (e.g. "Sec_12_Newsletter").
        public string TabId { get; set; } = string.Empty;

        // RichText, PDFViewer, ImageGallery, FileList, Table, ExternalLink
        public string SectionType { get; set; } = string.Empty;

        public string? HtmlContent { get; set; }

        // When set, the tab is a link that opens in a new window (no panel is rendered).
        public string? ExternalUrl { get; set; }
        public bool IsExternal => !string.IsNullOrEmpty(ExternalUrl);

        // Single-file fallback (PDFViewer), URL already resolved.
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public bool FileIsPdf { get; set; }
        public bool FileIsImage { get; set; }

        public List<DynamicSectionFileViewModel> Files { get; set; } = new();
        public int DisplayOrder { get; set; }

        public bool HasPanel => !IsExternal;

        public bool HasSingleFile => !string.IsNullOrEmpty(FileUrl);

        // Every PDF attached to the section (single FilePath first, then Files), in order.
        public IEnumerable<(string Url, string Title)> AllPdfs()
        {
            if (HasSingleFile && FileIsPdf)
            {
                yield return (FileUrl!, FileName ?? Title);
            }
            foreach (var f in Files.Where(f => f.IsPdf))
            {
                yield return (f.Url, f.Title);
            }
        }

        // Every image attached to the section (single FilePath first, then Files).
        public IEnumerable<(string Url, string Title)> AllImages()
        {
            if (HasSingleFile && FileIsImage)
            {
                yield return (FileUrl!, FileName ?? Title);
            }
            foreach (var f in Files.Where(f => f.IsImage))
            {
                yield return (f.Url, f.Title);
            }
        }
    }

    public class DynamicSectionFileViewModel
    {
        public string Url { get; set; } = string.Empty;   // resolved against Api:BaseUrl
        public string Title { get; set; } = string.Empty;
        public bool IsPdf { get; set; }
        public bool IsImage { get; set; }
        public string IconClass { get; set; } = "fa-file-o";
    }

    public static class DynamicSectionMapper
    {
        // Maps API DTOs to view models: drops untitled sections, sorts by DisplayOrder,
        // resolves every file path against the API host (uploads are served by
        // GECPatan.Api, not this Web app), and builds unique tab ids.
        public static List<DynamicSectionViewModel> ToViewModels(
            IEnumerable<DynamicSectionDTO>? sections, string? apiBaseUrl)
        {
            var result = new List<DynamicSectionViewModel>();
            if (sections is null)
            {
                return result;
            }

            foreach (var s in sections
                         .Where(s => !string.IsNullOrWhiteSpace(s.Title))
                         .OrderBy(s => s.DisplayOrder)
                         .ThenBy(s => s.Id))
            {
                var files = (s.Files ?? new())
                    .Where(f => !string.IsNullOrWhiteSpace(f.FilePath))
                    .OrderBy(f => f.DisplayOrder)
                    .Select(f => MapFile(f, apiBaseUrl))
                    .ToList();

                var fileUrl = ResolveUrl(s.FilePath, apiBaseUrl);

                var externalUrl = SafeExternalUrl(s.ExternalUrl);

                // PDFViewer opens the PDF directly in a new browser tab: when the section
                // has exactly one PDF, it is exposed as a link-style tab (no panel), the
                // same way ExternalLink sections are.
                if (externalUrl is null && s.SectionType == "PDFViewer" && string.IsNullOrWhiteSpace(s.HtmlContent))
                {
                    var pdfUrls = new List<string>();
                    if (fileUrl is not null && IsPdf(null, s.FilePath)) pdfUrls.Add(fileUrl);
                    pdfUrls.AddRange(files.Where(f => f.IsPdf).Select(f => f.Url));
                    if (pdfUrls.Count == 1) externalUrl = pdfUrls[0];
                }

                result.Add(new DynamicSectionViewModel
                {
                    Id = s.Id,
                    Title = s.Title!.Trim(),
                    TabId = $"Sec_{s.Id}_{Regex.Replace(s.Title!, "[^a-zA-Z0-9]", "")}",
                    SectionType = s.SectionType ?? string.Empty,
                    HtmlContent = s.HtmlContent,
                    ExternalUrl = externalUrl,
                    FileUrl = fileUrl,
                    FileName = string.IsNullOrWhiteSpace(s.FileName) ? s.Title : s.FileName,
                    FileIsPdf = IsPdf(null, s.FilePath),
                    FileIsImage = IsImagePath(s.FilePath),
                    Files = files,
                    DisplayOrder = s.DisplayOrder
                });
            }
            return result;
        }

        private static DynamicSectionFileViewModel MapFile(DynamicSectionFileDTO f, string? apiBaseUrl)
        {
            var type = (f.FileType ?? string.Empty).Trim().ToUpperInvariant();
            var pdf = IsPdf(type, f.FilePath);
            var image = type == "IMAGE" || (!pdf && IsImagePath(f.FilePath));
            return new DynamicSectionFileViewModel
            {
                Url = ResolveUrl(f.FilePath, apiBaseUrl) ?? string.Empty,
                Title = string.IsNullOrWhiteSpace(f.Title)
                    ? System.IO.Path.GetFileName(f.FilePath ?? string.Empty)
                    : f.Title!,
                IsPdf = pdf,
                IsImage = image,
                IconClass = pdf ? "fa-file-pdf-o"
                    : image ? "fa-file-image-o"
                    : type is "WORD" or "DOC" or "DOCX" ? "fa-file-word-o"
                    : type is "EXCEL" or "XLS" or "XLSX" ? "fa-file-excel-o"
                    : "fa-file-o"
            };
        }

        private static bool IsPdf(string? type, string? path)
            => type == "PDF" || (path ?? string.Empty).EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);

        private static bool IsImagePath(string? path)
        {
            var p = (path ?? string.Empty).ToLowerInvariant();
            return p.EndsWith(".jpg") || p.EndsWith(".jpeg") || p.EndsWith(".png")
                || p.EndsWith(".gif") || p.EndsWith(".webp");
        }

        // Same rules the views used to apply inline as ResolveApiFileUrl().
        public static string? ResolveUrl(string? path, string? apiBaseUrl)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("//"))
            {
                return path;
            }
            var trimmed = path.TrimStart('~', '/');
            return string.IsNullOrEmpty(apiBaseUrl)
                ? "/" + trimmed
                : apiBaseUrl.TrimEnd('/') + "/" + trimmed;
        }

        // Only http(s) or site-relative links; blocks javascript: / data: URLs coming from the CMS.
        private static string? SafeExternalUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }
            url = url.Trim();
            return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || (url.StartsWith("/") && !url.StartsWith("//"))
                ? url : null;
        }
    }
}
