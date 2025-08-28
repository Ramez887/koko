
namespace GameZone.Models
{
    public class Device : BaseEntity

    {
        [MaxLength(5)]
        public string Icon { get; set; } = string.Empty;

    }
}
