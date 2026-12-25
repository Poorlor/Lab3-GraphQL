using GraphQL.DataAccess.DAO;
using GraphQL.DataAccess.Entity;

namespace GraphQL.DataAccess.Data
{
    public class Query
    {
        [GraphQLDescription("Репертуар за период")]
        public List<Screening> Repertoire([Service] ScreeningRepository screeningRepository, string from, string to)
        {
            return screeningRepository.GetRepertoire(from, to);
        }

        [GraphQLDescription("Свободные места")]
        public List<Seat> FreeSeats([Service] TicketRepository ticketRepository, int screeningId)
        {
            return ticketRepository.GetFreeSeats(screeningId);
        }

        [GraphQLDescription("Занятые места")]
        public List<Seat> OccupiedSeats([Service] TicketRepository ticketRepository, int screeningId)
        {
            return ticketRepository.GetOccupiedSeats(screeningId);
        }

        [GraphQLDescription("Фильмы в заданное время")]
        public List<Movie> MoviesAtTime([Service] ScreeningRepository screeningRepository, string date, string time, bool startsOnly = false)
        {
            return screeningRepository.GetMoviesAtTime(date, time, startsOnly);
        }

        [GraphQLDescription("Стоимость проданных билетов на сеанс")]
        public decimal SoldCost([Service] ScreeningRepository screeningRepository, int screeningId)
        {
            return screeningRepository.GetScreening(screeningId).Revenue;
        }

        [GraphQLDescription("Стоимость непроданных билетов на сеанс")]
        public decimal UnsoldCost([Service] ScreeningRepository screeningRepository, int screeningId)
        {
            return screeningRepository.GetScreening(screeningId).UnsoldCost;
        }

        [GraphQLDescription("Выручка за период")]
        public decimal PeriodRevenue([Service] ScreeningRepository screeningRepository, string from, string to)
        {
            return screeningRepository.GetRevenueForPeriod(from, to);
        }

        [GraphQLDescription("Потери за период")]
        public decimal Losses([Service] ScreeningRepository screeningRepository, string from, string to)
        {
            return screeningRepository.GetLosses(from, to);
        }

        [GraphQLDescription("Выручка по фильму")]
        public decimal MovieRevenue([Service] ScreeningRepository screeningRepository, int movieId)
        {
            return screeningRepository.GetMovieRevenue(movieId);
        }

        [GraphQLDescription("Проданные и непроданные билеты по сеансам фильма")]
        public List<Screening> MovieScreenings([Service] ScreeningRepository screeningRepository, int movieId)
        {
            return screeningRepository.GetMovieScreenings(movieId);
        }

        [GraphQLDescription("Список фильмов")]
        public List<Movie> Movies([Service] MovieRepository movieRepository)
        {
            return movieRepository.GetMovies();
        }

        [GraphQLDescription("Список залов")]
        public List<Hall> Halls([Service] HallRepository hallRepository)
        {
            return hallRepository.GetHalls();
        }

        [GraphQLDescription("Сеанс по коду")]
        public Screening Screening([Service] ScreeningRepository screeningRepository, int screeningId)
        {
            return screeningRepository.GetScreening(screeningId);
        }
    }
}
