using GECPatan.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace GECPatan.Web.Controllers
{
    // Public page:  /principal
    // Named PrincipalPageController (not PrincipalController) to avoid clashing with
    // the Admin project's PrincipalController if its controllers ever leak into Web.
    [Route("principal")]
    public class PrincipalPageController : Controller
    {
        private readonly IPrincipalApiService _principalService;

        public PrincipalPageController(IPrincipalApiService principalService)
            => _principalService = principalService;

        [HttpGet("Index")]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            ViewData["Title"] = "Principal";
            var vm = await _principalService.GetPrincipalAsync(ct);
            return View(vm);          // null -> view shows a friendly "not available" message
        }
    }
}
