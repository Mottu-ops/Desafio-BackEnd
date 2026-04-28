using MottuRental.Domain.Entities;
namespace MottuRental.Application.Interfaces
{
    public interface IMessagingService
    {
        Task PublishMotorcycleCreated(Motorcycle motorcycle);
    }
}
