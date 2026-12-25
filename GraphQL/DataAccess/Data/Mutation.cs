using GraphQL.DataAccess.DAO;
using GraphQL.DataAccess.Entity;

namespace GraphQL.DataAccess.Data
{
    public class Mutation
    {
        [GraphQLDescription("Добавить фильм")]
        public Task<Movie> CreateMovie([Service] MovieRepository movieRepository, string title, int duration)
        {
            return movieRepository.CreateMovie(title, duration);
        }

        [GraphQLDescription("Добавить зал")]
        public Task<Hall> CreateHall([Service] HallRepository hallRepository, string name, int rows, int seatsPerRow)
        {
            return hallRepository.CreateHall(name, rows, seatsPerRow);
        }

        [GraphQLDescription("Добавить сеанс")]
        public Task<Screening> CreateScreening([Service] ScreeningRepository screeningRepository, int movieId, int hallId, string start, decimal price)
        {
            return screeningRepository.CreateScreening(movieId, hallId, start, price);
        }

        [GraphQLDescription("Продать билет")]
        public Task<TicketChange> SellTicket([Service] TicketRepository ticketRepository, int screeningId, int row, int number)
        {
            return ticketRepository.ChangeTicket(screeningId, row, number, true);
        }

        [GraphQLDescription("Вернуть билет")]
        public Task<TicketChange> RefundTicket([Service] TicketRepository ticketRepository, int screeningId, int row, int number)
        {
            return ticketRepository.ChangeTicket(screeningId, row, number, false);
        }
    }
}
