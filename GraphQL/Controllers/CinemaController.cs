using Microsoft.AspNetCore.Mvc;

namespace GraphQL.Controllers
{
    public class CinemaController : Controller
    {
        [HttpGet("/")]
        [HttpGet("/report")]
        [HttpGet("/Cinema/Index")]
        public IActionResult Index() => File("/index.html", "text/html");

        [HttpGet("/Cinema/Report")]
        public IActionResult Report(int? movieId) =>
            Redirect(movieId.HasValue ? $"/report?movieId={movieId.Value}" : "/report");
    }
}
