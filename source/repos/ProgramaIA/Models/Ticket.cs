using System.ComponentModel.DataAnnotations;

namespace ProgramaIA.Models;

public class Ticket
{
    public int Id { get; set; }
    [Required, MaxLength(20)]
    public string TicketNumber { get; set; } = string.Empty;
    [Required, MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string Description { get; set; } = string.Empty;
    public string? StatusId { get; set; }
    public TicketStatus? Status { get; set; }
    public int? PriorityId { get; set; }
    public PriorityTicket? Priority { get; set; }
    public DateTime CreatedAT { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAT { get; set; }
    public DateTime? ResolvedAT { get; set; }
    public DateTime? CloseAT { get; set; }
    public DateTime? DueDate { get; set; }
    public string? CreatedById { get; set; }
    public string? AssignedToId { get; set; }
    public string? ResolvedById { get; set; }
    public string? ClosedById { get; set; }
    public Users? CreatedBy { get; set; }
    public Users? AssignedTo { get; set; }
    public Users? ResolvedBy { get; set; }
    public Users? ClosedBy { get; set; }
}
