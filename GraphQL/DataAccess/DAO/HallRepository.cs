using GraphQL.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.DAO
{
    public class HallRepository
    {
        private readonly AppDbContext _context;

        public HallRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Hall> GetHalls()
        {
            return _context.Hall.AsNoTracking().OrderBy(h => h.HallId).ToList();
        }

        public async Task<Hall> CreateHall(string name, int rows, int seatsPerRow)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 60)
                throw new ArgumentException("Введите название зала до 60 символов.");
            if (rows < 1 || rows > 50 || seatsPerRow < 1 || seatsPerRow > 50)
                throw new ArgumentException("Допустимо от 1 до 50 рядов и от 1 до 50 мест в ряду.");
            if (_context.Hall.Any(h => h.Name == name.Trim()))
                throw new ArgumentException("Такой зал уже есть.");

            var hall = new Hall { Name = name.Trim(), Rows = rows, SeatsPerRow = seatsPerRow };
            _context.Hall.Add(hall);
            await _context.SaveChangesAsync();
            return hall;
        }
    }
}
