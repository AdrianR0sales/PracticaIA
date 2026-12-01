using System.ComponentModel.DataAnnotations;

namespace ProgramaIA.ViewModels;

public class CreateUserTicketViewModel
{
    [Required, MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string Description { get; set; } = string.Empty;
}
