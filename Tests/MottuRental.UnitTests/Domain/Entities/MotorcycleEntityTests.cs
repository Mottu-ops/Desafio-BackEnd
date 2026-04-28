using MottuRental.Domain.Entities;
namespace MottuRental.UnitTests.Domain.Entities
{
    public class MotorcycleEntityTests
    {
        [Fact]
        public void Constructor_ShouldInitializePropertiesCorrectly()
        {
            // Arrange
            var year = 2024;
            var model = "Ninja 400";
            var plate = "ABC1234";

            // Act
            var motorcycle = new Motorcycle(year, model, plate);

            // Assert
            Assert.NotEqual(Guid.Empty, motorcycle.Id);
            Assert.Equal(year, motorcycle.Year);
            Assert.Equal(model, motorcycle.Model);
            Assert.Equal(plate, motorcycle.LicensePlate);
        }

        [Fact]
        public void UpdateLicensePlate_ShouldChangePlateValue()
        {
            // Arrange
            var motorcycle = new Motorcycle(2024, "CG 160", "OLD-0000");
            var newPlate = "NEW-1234";

            // Act
            motorcycle.UpdateLicensePlate(newPlate);

            // Assert
            Assert.Equal(newPlate, motorcycle.LicensePlate);
        }
    }
}
