namespace GameZone.Models
{
    public class Game : BaseEntity
    {
        public int Id { get; set; }

        [MaxLength(250)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(2500)]
        public string Description { get; set; } = string.Empty;
        [MaxLength(500)]
        public int Cover { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; } = default!;   

        public ICollection<GameDevice> Devices { get; set; } = new List<GameDevice>();

    }
}
