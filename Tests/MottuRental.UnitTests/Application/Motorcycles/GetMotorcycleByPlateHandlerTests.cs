using Moq;
using MottuRental.Application.Queries.Motorcycles;
using MottuRental.Domain.Repositories;
using MottuRental.Domain.Entities;
using Xunit;

namespace MottuRental.UnitTests.Application.Motorcycles
{
    public class GetMotorcycleByPlateHandlerTests
    {
        private readonly Mock<IMotorcycleRepository> _repositoryMock;
        private readonly GetMotorcycleByPlateHandler _handler;

        public GetMotorcycleByPlateHandlerTests()
        {
            _repositoryMock = new Mock<IMotorcycleRepository>();
            _handler = new GetMotorcycleByPlateHandler(_repositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnResponse_WhenMotorcycleExists()
        {
            // Arrange
            var plate = "ABC1234";
            var motorcycle = new Motorcycle(2024, "Fazer 250", plate);

            _repositoryMock.Setup(x => x.GetByPlateAsync(plate))
                           .ReturnsAsync(motorcycle);

            var query = new GetMotorcycleByPlateQuery(plate);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(plate, result.LicensePlate);
        }

        [Fact]
        public async Task Handle_ShouldReturnNull_WhenMotorcycleDoesNotExist()
        {
            // Arrange
            _repositoryMock.Setup(x => x.GetByPlateAsync(It.IsAny<string>()))
                           .ReturnsAsync((Motorcycle?)null);

            var query = new GetMotorcycleByPlateQuery("NON-EXISTENT");

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Null(result);
        }
    }
}
