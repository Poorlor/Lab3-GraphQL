using Microsoft.AspNetCore.Mvc;

namespace GraphQL.Controllers
{
    public class CinemaController : Controller
    {
        public IActionResult Index() => File("/index.html", "text/html");

        public IActionResult Report(int? movieId) =>
            Redirect(movieId.HasValue ? $"/report?movieId={movieId.Value}" : "/report");
    }
}
