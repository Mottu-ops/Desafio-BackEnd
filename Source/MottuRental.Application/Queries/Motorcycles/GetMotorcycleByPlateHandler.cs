using MediatR;
using MottuRental.Application.DTOs;
using MottuRental.Application.Mappings;
using MottuRental.Domain.Repositories;

namespace MottuRental.Application.Queries.Motorcycles
{
    public class GetMotorcycleByPlateHandler : IRequestHandler<GetMotorcycleByPlateQuery, MotorcycleResponse?>
    {
        private readonly IMotorcycleRepository _repository;

        public GetMotorcycleByPlateHandler(IMotorcycleRepository repository)
        {
            _repository = repository;
        }

        public async Task<MotorcycleResponse?> Handle(GetMotorcycleByPlateQuery request, CancellationToken cancellationToken)
        {
            var motorcycle = await _repository.GetByPlateAsync(request.Plate);

            if (motorcycle == null) return null;

            return motorcycle?.ToResponse();
        }
    }
}