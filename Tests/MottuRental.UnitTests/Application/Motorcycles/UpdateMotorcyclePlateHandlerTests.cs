using Moq;
using MottuRental.Application.Commands.Motorcycles;
using MottuRental.Domain.Entities;
using MottuRental.Domain.Repositories;

namespace MottuRental.UnitTests.Application.Motorcycles
{
    public class UpdateMotorcyclePlateHandlerTests
    {
        private readonly Mock<IMotorcycleRepository> _repositoryMock;
        private readonly UpdateMotorcyclePlateHandler _handler;

        public UpdateMotorcyclePlateHandlerTests()
        {
            _repositoryMock = new Mock<IMotorcycleRepository>();
            _handler = new UpdateMotorcyclePlateHandler(_repositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldThrowException_WhenMotorcycleDoesNotExist()
        {
            // Arrange
            var motorcycleId = Guid.NewGuid();
            var command = new UpdateMotorcyclePlateCommand(motorcycleId, "NEW-1234");

            _repositoryMock.Setup(x => x.GetByIdAsync(motorcycleId))
                           .ReturnsAsync((Motorcycle?)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _handler.Handle(command, CancellationToken.None));
            _repositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Motorcycle>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldUpdatePlate_WhenMotorcycleExists()
        {
            // Arrange
            var motorcycleId = Guid.NewGuid();
            var oldPlate = "OLD-1234";
            var newPlate = "NEW-5678";
            var motorcycle = new Motorcycle(2024, "Sport", oldPlate);

            _repositoryMock.Setup(x => x.GetByIdAsync(motorcycleId))
                           .ReturnsAsync(motorcycle);

            var command = new UpdateMotorcyclePlateCommand(motorcycleId, newPlate);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _repositoryMock.Verify(x => x.UpdateAsync(It.Is<Motorcycle>(m => m.LicensePlate == newPlate)), Times.Once);
        }
    }
}
