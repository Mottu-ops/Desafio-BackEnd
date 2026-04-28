using Moq;
using MottuRental.Application.Commands.Motorcycles;
using MottuRental.Application.Commands.Motorcycles.MottuRental.Application.Commands.Motorcycles;
using MottuRental.Domain.Repositories;

namespace MottuRental.UnitTests.Application.Motorcycles
{
    public class DeleteMotorcycleHandlerTests
    {
        private readonly Mock<IMotorcycleRepository> _repositoryMock;
        private readonly DeleteMotorcycleHandler _handler;

        public DeleteMotorcycleHandlerTests()
        {
            _repositoryMock = new Mock<IMotorcycleRepository>();
            _handler = new DeleteMotorcycleHandler(_repositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldInvokeDeleteOnRepository_WhenCalled()
        {
            // Arrange
            var motorcycleId = Guid.NewGuid();
            var command = new DeleteMotorcycleCommand(motorcycleId);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _repositoryMock.Verify(x => x.DeleteAsync(motorcycleId), Times.Once);
        }
    }
}
