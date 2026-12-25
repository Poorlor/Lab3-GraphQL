using GraphQL.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.DAO
{
    public class MovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Movie> GetMovies()
        {
            return _context.Movie.AsNoTracking().OrderBy(m => m.Title).ToList();
        }

        public async Task<Movie> CreateMovie(string title, int duration)
        {
            if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 120)
                throw new ArgumentException("Введите название фильма до 120 символов.");
            if (duration < 1 || duration > 600)
                throw new ArgumentException("Продолжительность должна быть от 1 до 600 минут.");

            var movie = new Movie { Title = title.Trim(), Duration = duration };
            _context.Movie.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }
    }
}
