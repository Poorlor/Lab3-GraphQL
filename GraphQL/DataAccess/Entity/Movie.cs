using System.ComponentModel.DataAnnotations;

namespace GraphQL.DataAccess.Entity
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }
        [Required, MaxLength(120)]
        public string Title { get; set; } = "";
        [Range(1, 600)]
        public int Duration { get; set; }
    }
}
