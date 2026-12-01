using GymBookingAPI.Mappings;
using GymBookingAPI.Models;

namespace GymBookingAPI.Tests;

public class MappingTests
{
    [Fact]
    public void GymClassToDto_CalculatesSpacesLeft()
    {
        var gymClass = new GymClass
        {
            Id = 1, Title = "HIIT", Capacity = 10,
            Trainer = new Trainer { Name = "Aoife" },
            Bookings = new List<Booking> { new(), new(), new() }
        };

        var dto = gymClass.ToDto();

        Assert.Equal(7, dto.SpacesLeft);
        Assert.Equal("Aoife", dto.TrainerName);
    }
}