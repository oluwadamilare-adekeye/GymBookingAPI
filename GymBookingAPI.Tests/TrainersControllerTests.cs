using GymBookingAPI.Controllers;
using GymBookingAPI.Dtos;
using GymBookingAPI.Models;
using GymBookingAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace GymBookingAPI.Tests;

public class TrainersControllerTests
{
    private readonly Mock<ITrainerRepository> _repo = new();

    [Fact]
    public async Task GetById_NotFound_Returns404()
    {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Trainer?)null);
        var controller = new TrainersController(_repo.Object);

        var result = await controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_DuplicateEmail_Returns409()
    {
        _repo.Setup(r => r.EmailExistsAsync("aoife@gym.ie", null)).ReturnsAsync(true);
        var controller = new TrainersController(_repo.Object);

        var result = await controller.Create(new CreateTrainerDto("Copy", "aoife@gym.ie", "HIIT"));

        Assert.IsType<ConflictObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_TrainerWithClasses_Returns409()
    {
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Trainer { Id = 1 });
        _repo.Setup(r => r.HasClassesAsync(1)).ReturnsAsync(true);
        var controller = new TrainersController(_repo.Object);

        var result = await controller.Delete(1);

        Assert.IsType<ConflictObjectResult>(result);
        _repo.Verify(r => r.DeleteAsync(It.IsAny<Trainer>()), Times.Never);
    }
}