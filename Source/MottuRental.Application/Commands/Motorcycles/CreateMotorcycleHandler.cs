using MediatR;
using MottuRental.Domain.Entities;
using MottuRental.Domain.Repositories;
using MottuRental.Application.Commands.Motorcycles;
using MottuRental.Application.DTOs;
using MottuRental.Application.Interfaces; 

namespace MottuRental.Application.Commands.Motorcycles
{
    public class CreateMotorcycleHandler : IRequestHandler<CreateMotorcycleCommand, MotorcycleResponse>
    {
        private readonly IMotorcycleRepository _repository;
        private readonly IMessagingService _messagingService;

        public CreateMotorcycleHandler(IMotorcycleRepository repository, IMessagingService messagingService)
        {
            _repository = repository;
            _messagingService = messagingService;
        }

        public async Task<MotorcycleResponse> Handle(CreateMotorcycleCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.ExistsPlateAsync(request.LicensePlate))
            {
                throw new Exception("A placa informada já está cadastrada.");
            }

            var motorcycle = new Motorcycle(request.Year, request.Model, request.LicensePlate);

            await _repository.AddAsync(motorcycle);

            await _messagingService.PublishMotorcycleCreated(motorcycle);

            return new MotorcycleResponse(motorcycle.Id, motorcycle.Year, motorcycle.Model, motorcycle.LicensePlate);
        }
    }
}
