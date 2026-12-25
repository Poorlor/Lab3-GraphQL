namespace GraphQL.DataAccess.Entity
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public int ScreeningId { get; set; }
        public int Row { get; set; }
        public int Number { get; set; }
    }

    public record Seat(int Row, int Number);
    public record TicketChange(int ScreeningId, int Row, int Number, bool Sold);
}
