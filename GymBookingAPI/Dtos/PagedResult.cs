namespace GymBookingAPI.Dtos;

// Wraps a page of results with the info a client needs to show page controls
public record PagedResult<T>(IEnumerable<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);