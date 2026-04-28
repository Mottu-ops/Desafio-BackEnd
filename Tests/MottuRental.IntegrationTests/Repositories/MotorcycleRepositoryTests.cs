using Microsoft.EntityFrameworkCore;
using MottuRental.Domain.Entities;
using MottuRental.Infrastructure.Context;
using MottuRental.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace MottuRental.IntegrationTests.Repositories
{
    public class MotorcycleRepositoryTests
    {
        private ApplicationDbContext GetDatabaseContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        [Fact]
        public async Task AddAsync_ShouldPersistMotorcycleInDatabase()
        {
            // Arrange
            var context = GetDatabaseContext();
            var repository = new MotorcycleRepository(context, null!);
            var motorcycle = new Motorcycle(2024, "Fazer 250", "BRA2E24");

            // Act
            await repository.AddAsync(motorcycle);

            // Assert
            var savedBike = await context.Motorcycles.FirstOrDefaultAsync(x => x.LicensePlate == "BRA2E24");
            Assert.NotNull(savedBike);
            Assert.Equal("Fazer 250", savedBike.Model);
        }
    }
}
