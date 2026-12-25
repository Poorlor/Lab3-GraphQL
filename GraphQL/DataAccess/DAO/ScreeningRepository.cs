using KeyNotFoundException = System.Collections.Generic.KeyNotFoundException;
using GraphQL.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace GraphQL.DataAccess.DAO
{
    public class ScreeningRepository
    {
        private readonly AppDbContext _context;

        public ScreeningRepository(AppDbContext context)
        {
            _context = context;
        }

        private IQueryable<Screening> Screenings()
        {
            return _context.Screening.AsNoTracking()
                .Include(s => s.Movie).Include(s => s.Hall).Include(s => s.Tickets)
                .OrderBy(s => s.StartsAt).ThenBy(s => s.ScreeningId);
        }

        public Screening GetScreening(int id)
        {
            return Screenings().FirstOrDefault(s => s.ScreeningId == id)
                ?? throw new KeyNotFoundException("Сеанс не найден.");
        }

        private static DateTime ParseDate(string value, bool end = false)
        {
            string[] formats = { "yyyy-MM-dd", "yyyy-MM-dd HH:mm", "yyyy-MM-ddTHH:mm" };
            if (!DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                || date.Year < 1900 || date.Year > 9998)
                throw new ArgumentException("Укажите дату в формате ГГГГ-ММ-ДД или дату и время ГГГГ-ММ-ДД ЧЧ:ММ.");
            return end && value.Length == 10 ? date.AddDays(1) : date;
        }

        public List<Screening> GetRepertoire(string from, string to)
        {
            var start = ParseDate(from);
            var end = ParseDate(to, true);
            if (end <= start) throw new ArgumentException("Конец периода должен быть позже начала.");
            return Screenings().Where(s => s.StartsAt >= start && s.StartsAt < end).ToList();
        }

        public List<Movie> GetMoviesAtTime(string date, string time, bool startsOnly = false)
        {
            if (date?.Length != 10 || time?.Length != 5)
                throw new ArgumentException("Укажите дату и время в формате ЧЧ:ММ.");
            var point = ParseDate(date + " " + time);
            var list = _context.Screening.AsNoTracking().Include(s => s.Movie)
                .Where(s => s.StartsAt <= point && s.StartsAt >= point.AddDays(-1)).ToList();
            return list.Where(s => startsOnly ? s.StartsAt == point : s.StartsAt.AddMinutes(s.Movie.Duration) > point)
                .Select(s => s.Movie).DistinctBy(m => m.MovieId).OrderBy(m => m.Title).ToList();
        }

        public List<Screening> GetMovieScreenings(int movieId)
        {
            if (!_context.Movie.Any(m => m.MovieId == movieId))
                throw new KeyNotFoundException("Фильм не найден.");
            return Screenings().Where(s => s.MovieId == movieId).ToList();
        }

        public decimal GetRevenueForPeriod(string from, string to)
        {
            return GetRepertoire(from, to).Sum(s => s.Revenue);
        }

        public decimal GetLosses(string from, string to)
        {
            return GetRepertoire(from, to).Where(s => !s.SalesOpen).Sum(s => s.UnsoldCost);
        }

        public decimal GetMovieRevenue(int movieId)
        {
            return GetMovieScreenings(movieId).Sum(s => s.Revenue);
        }

        public async Task<Screening> CreateScreening(int movieId, int hallId, string start, decimal price)
        {
            var date = ParseDate(start);
            if (date <= DateTime.Now) throw new ArgumentException("Новый сеанс должен быть в будущем.");
            if (price <= 0 || price > 1000000 || decimal.Round(price, 2) != price)
                throw new ArgumentException("Укажите цену от 0,01 до 1 000 000 рублей с точностью до копеек.");


            var movie = await _context.Movie.FindAsync(movieId) ?? throw new KeyNotFoundException("Фильм не найден.");
            var hall = await _context.Hall.FindAsync(hallId) ?? throw new KeyNotFoundException("Зал не найден.");
            var end = date.AddMinutes(movie.Duration);
            var neighbours = await _context.Screening.Include(s => s.Movie)
                .Where(s => s.HallId == hallId && s.StartsAt >= date.AddDays(-1) && s.StartsAt < end).ToListAsync();
            if (neighbours.Any(s => s.StartsAt.AddMinutes(s.Movie.Duration) > date))
                throw new ArgumentException("В это время зал занят другим сеансом.");

            var screening = new Screening { Movie = movie, Hall = hall, StartsAt = date, Price = price };
            _context.Screening.Add(screening);
            await _context.SaveChangesAsync();
            return screening;
        }
    }
}
