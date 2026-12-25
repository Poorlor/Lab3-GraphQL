using GraphQL.DataAccess.DAO;
using GraphQL.DataAccess.Entity;
using Microsoft.AspNetCore.Mvc;

namespace GraphQL.Controllers
{
    public class CinemaController : Controller
    {
        private readonly ScreeningRepository _screenings;
        private readonly MovieRepository _movies;

        public CinemaController(ScreeningRepository screenings, MovieRepository movies)
        {
            _screenings = screenings;
            _movies = movies;
        }

        [HttpGet]
        public IActionResult Index(string? from, string? to, int? screeningId, string? time)
        {
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            from ??= today;
            to ??= from;
            if (from.Length != 10 || to.Length != 10)
                return BadRequest("Выберите даты начала и конца периода.");
            try
            {
                var list = _screenings.GetRepertoire(from, to);
                var selected = list.Find(s => s.ScreeningId == screeningId) ?? list.FirstOrDefault();
                var playing = time == null ? null : _screenings.GetMoviesAtTime(from, time);
                return View(new CinemaPage(from, to, list, selected, time, playing));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Report(int? movieId)
        {
            var movies = _movies.GetMovies();
            var movie = movies.Find(m => m.MovieId == movieId) ?? movies.FirstOrDefault();
            var list = movie == null ? new List<Screening>() : _screenings.GetMovieScreenings(movie.MovieId);
            return View(new MoviePage(movies, movie, list));
        }

    }

    public record CinemaPage(string From, string To, List<Screening> List, Screening? Selected,
        string? Time, List<Movie>? Playing);

    public record MoviePage(List<Movie> Movies, Movie? Selected, List<Screening> List);
}
