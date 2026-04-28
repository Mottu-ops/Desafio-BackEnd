using Moq;
using MottuRental.Application.Commands.Motorcycles;
using MottuRental.Domain.Repositories;
using MottuRental.Application.Interfaces;
using MottuRental.Domain.Entities;
using Xunit;

namespace MottuRental.UnitTests.Application.Motorcycles
{
    public class CreateMotorcycleHandlerTests
    {
        private readonly Mock<IMotorcycleRepository> _repositoryMock;
        private readonly Mock<IMessagingService> _messagingMock;
        private readonly CreateMotorcycleHandler _handler;

        public CreateMotorcycleHandlerTests()
        {
            _repositoryMock = new Mock<IMotorcycleRepository>();
            _messagingMock = new Mock<IMessagingService>();
            _handler = new CreateMotorcycleHandler(_repositoryMock.Object, _messagingMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldThrowException_WhenPlateAlreadyExists()
        {
            // Arrange
            var command = new CreateMotorcycleCommand(2024, "Sport", "ABC1234");

            _repositoryMock.Setup(x => x.ExistsPlateAsync(It.IsAny<string>()))
                           .ReturnsAsync(true); 

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() =>
                _handler.Handle(command, CancellationToken.None));

            Assert.Equal("A placa informada já está cadastrada.", exception.Message);
        }
    }
}
