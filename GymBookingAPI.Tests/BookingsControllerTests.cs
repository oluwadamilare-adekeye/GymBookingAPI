using System.Security.Claims;
using GymBookingAPI.Controllers;
using GymBookingAPI.Dtos;
using GymBookingAPI.Models;
using GymBookingAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace GymBookingAPI.Tests;

public class BookingsControllerTests
{
    private readonly Mock<IBookingRepository> _repo = new();
    private readonly Mock<IMemberRepository> _members = new();

    // Builds the controller with a fake logged-in user (role + user id)
    private BookingsController CreateController(string role, string userId = "user-1")
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Role, role)
        }, "TestAuth"));

        return new BookingsController(_repo.Object, _members.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } }
        };
    }

    [Fact]
    public async Task Create_ClassDoesNotExist_Returns404()
    {
        _repo.Setup(r => r.GetClassWithBookingsAsync(99)).ReturnsAsync((GymClass?)null);
        var controller = CreateController("Admin");

        var result = await controller.Create(new CreateBookingDto(1, 99));

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task Create_ClassFull_Returns409()
    {
        var fullClass = new GymClass
        {
            Id = 3, Capacity = 1,
            Bookings = new List<Booking> { new() { MemberId = 2 } }
        };
        _repo.Setup(r => r.GetClassWithBookingsAsync(3)).ReturnsAsync(fullClass);
        _repo.Setup(r => r.MemberExistsAsync(1)).ReturnsAsync(true);
        _repo.Setup(r => r.AlreadyBookedAsync(1, 3, null)).ReturnsAsync(false);
        var controller = CreateController("Admin");

        var result = await controller.Create(new CreateBookingDto(1, 3));

        Assert.IsType<ConflictObjectResult>(result.Result);
        _repo.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Never); // nothing saved
    }

    [Fact]
    public async Task Create_AlreadyBooked_Returns409()
    {
        _repo.Setup(r => r.GetClassWithBookingsAsync(1)).ReturnsAsync(new GymClass { Id = 1, Capacity = 10 });
        _repo.Setup(r => r.MemberExistsAsync(1)).ReturnsAsync(true);
        _repo.Setup(r => r.AlreadyBookedAsync(1, 1, null)).ReturnsAsync(true);
        var controller = CreateController("Admin");

        var result = await controller.Create(new CreateBookingDto(1, 1));

        Assert.IsType<ConflictObjectResult>(result.Result);
    }

    [Fact]
    public async Task Create_ValidBooking_Returns201()
    {
        _repo.Setup(r => r.GetClassWithBookingsAsync(2)).ReturnsAsync(new GymClass { Id = 2, Capacity = 10 });
        _repo.Setup(r => r.MemberExistsAsync(1)).ReturnsAsync(true);
        _repo.Setup(r => r.AlreadyBookedAsync(1, 2, null)).ReturnsAsync(false);
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(new Booking
        {
            MemberId = 1, GymClassId = 2,
            Member = new Member { Name = "Sean" },
            GymClass = new GymClass { Title = "Yoga" }
        });
        var controller = CreateController("Admin");

        var result = await controller.Create(new CreateBookingDto(1, 2));

        Assert.IsType<CreatedAtActionResult>(result.Result);
        _repo.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Once);
    }

    [Fact]
    public async Task Create_UserBookingForSomeoneElse_ReturnsForbid()
    {
        _members.Setup(m => m.GetByUserIdAsync("user-1")).ReturnsAsync(new Member { Id = 5 });
        var controller = CreateController("User");

        var result = await controller.Create(new CreateBookingDto(1, 2)); // member 1, but user is member 5

        Assert.IsType<ForbidResult>(result.Result);
    }

    [Fact]
    public async Task Delete_OwnBooking_Returns204()
    {
        _repo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(new Booking { Id = 10, MemberId = 5 });
        _members.Setup(m => m.GetByUserIdAsync("user-1")).ReturnsAsync(new Member { Id = 5 });
        var controller = CreateController("User");

        var result = await controller.Delete(10);

        Assert.IsType<NoContentResult>(result);
        _repo.Verify(r => r.DeleteAsync(It.IsAny<Booking>()), Times.Once);
    }

    [Fact]
    public async Task Delete_SomeoneElsesBooking_ReturnsForbid()
    {
        _repo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(new Booking { Id = 10, MemberId = 9 });
        _members.Setup(m => m.GetByUserIdAsync("user-1")).ReturnsAsync(new Member { Id = 5 });
        var controller = CreateController("User");

        var result = await controller.Delete(10);

        Assert.IsType<ForbidResult>(result);
        _repo.Verify(r => r.DeleteAsync(It.IsAny<Booking>()), Times.Never);
    }
}