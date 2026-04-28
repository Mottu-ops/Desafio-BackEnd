using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace MottuRental.EndToEndTests
{
    public class MotorcycleApiTests(WebApplicationFactory<Program> factory)
        : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client = factory.CreateClient();

        [Fact(Skip = "Desativado temporariamente: requer ambiente com Postgres e RabbitMQ ativos.")]
        public async Task Post_Motorcycle_ShouldReturnCreated_WhenDataIsValid()
        {
            // Arrange
            var command = new
            {
                Year = 2024,
                Model = "Mottu Sport 110",
                LicensePlate = "ABC1D23"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/motorcycles", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact(Skip = "Desativado temporariamente: requer banco de dados configurado.")]
        public async Task Get_MotorcycleByPlate_ShouldReturnNotFound_WhenPlateDoesNotExist()
        {
            // Act
            var response = await _client.GetAsync("/api/motorcycles/PLACA-INEXISTENTE");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}