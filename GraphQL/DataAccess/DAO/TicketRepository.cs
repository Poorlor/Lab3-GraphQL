using GraphQL.DataAccess.Entity;
using HotChocolate.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.DAO
{
    public class TicketRepository
    {
        private readonly ScreeningRepository _screenings;
        private readonly AppDbContext _context;
        private readonly ITopicEventSender _sender;

        public TicketRepository(AppDbContext context, ScreeningRepository screenings, ITopicEventSender sender)
        {
            _context = context;
            _screenings = screenings;
            _sender = sender;
        }

        public List<Seat> GetOccupiedSeats(int screeningId)
        {
            return _screenings.GetScreening(screeningId).Tickets
                .OrderBy(t => t.Row).ThenBy(t => t.Number).Select(t => new Seat(t.Row, t.Number)).ToList();
        }

        public List<Seat> GetFreeSeats(int screeningId)
        {
            var screening = _screenings.GetScreening(screeningId);
            var occupied = screening.Tickets.Select(t => (t.Row, t.Number)).ToHashSet();
            var seats = new List<Seat>();
            for (int row = 1; row <= screening.Hall.Rows; row++)
                for (int number = 1; number <= screening.Hall.SeatsPerRow; number++)
                    if (!occupied.Contains((row, number))) seats.Add(new Seat(row, number));
            return seats;
        }

        public async Task<TicketChange> ChangeTicket(int screeningId, int row, int number, bool sell)
        {
            var screening = _screenings.GetScreening(screeningId);
            if (!screening.SalesOpen)
                throw new ArgumentException("После начала сеанса продажа и возврат закрыты.");
            if (row < 1 || row > screening.Hall.Rows || number < 1 || number > screening.Hall.SeatsPerRow)
                throw new ArgumentException("Такого места в зале нет.");

            var ticket = screening.Tickets.FirstOrDefault(t => t.Row == row && t.Number == number);
            if (sell)
            {
                if (ticket != null) throw new ArgumentException("Место уже занято.");
                _context.Ticket.Add(new Ticket { ScreeningId = screeningId, Row = row, Number = number });
            }
            else
            {
                if (ticket == null) throw new ArgumentException("На это место билет не продавался.");
                _context.Ticket.Remove(ticket);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new ArgumentException("Не удалось изменить билет. Обновите список мест.");
            }
            var change = new TicketChange(screeningId, row, number, sell);
            await _sender.SendAsync("TicketChanged", change);
            return change;
        }
    }
}
