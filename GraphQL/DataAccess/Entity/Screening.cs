using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.Entity
{
    public class Screening
    {
        [Key]
        public int ScreeningId { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;
        public int HallId { get; set; }
        public Hall Hall { get; set; } = null!;
        [GraphQLIgnore]
        public DateTime StartsAt { get; set; }
        [Precision(12, 2)]
        public decimal Price { get; set; }
        [GraphQLIgnore]
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

        public string Start => StartsAt.ToString("yyyy-MM-dd HH:mm");
        public string End => StartsAt.AddMinutes(Movie.Duration).ToString("yyyy-MM-dd HH:mm");
        public int Sold => Tickets.Count;
        public int Unsold => Hall.Capacity - Sold;
        public decimal Revenue => Sold * Price;
        public decimal UnsoldCost => Unsold * Price;
        public bool SalesOpen => StartsAt > DateTime.Now;
    }
}
