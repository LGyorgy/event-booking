using System.ComponentModel.DataAnnotations;

namespace WebApi;

public class EventPostDto
{
    [Required, MaxLength(100)]
    public string Title { get; set; }

    [Required]
    public DateTime? StartTime { get; set; }

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
}
