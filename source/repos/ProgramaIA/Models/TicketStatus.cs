using System.ComponentModel.DataAnnotations;

namespace ProgramaIA.Models;

public class TicketStatus
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
