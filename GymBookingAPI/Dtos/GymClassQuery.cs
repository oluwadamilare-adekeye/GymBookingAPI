using System.ComponentModel.DataAnnotations;

namespace GymBookingAPI.Dtos;

// Query-string options for GET /api/classes
public class GymClassQuery
{
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 50)] public int PageSize { get; set; } = 10;
    public int? TrainerId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? Search { get; set; }
}