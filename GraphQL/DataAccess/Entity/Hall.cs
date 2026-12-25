using System.ComponentModel.DataAnnotations;

namespace GraphQL.DataAccess.Entity
{
    public class Hall
    {
        [Key]
        public int HallId { get; set; }
        [Required, MaxLength(60)]
        public string Name { get; set; } = "";
        [Range(1, 50)]
        public int Rows { get; set; }
        [Range(1, 50)]
        public int SeatsPerRow { get; set; }
        public int Capacity => Rows * SeatsPerRow;
    }
}
