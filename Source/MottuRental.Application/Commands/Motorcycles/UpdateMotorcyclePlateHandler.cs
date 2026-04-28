using MediatR;
using MottuRental.Domain.Repositories;

namespace MottuRental.Application.Commands.Motorcycles
{
    public class UpdateMotorcyclePlateHandler(IMotorcycleRepository repository) : IRequestHandler<UpdateMotorcyclePlateCommand>
    {
        public async Task Handle(UpdateMotorcyclePlateCommand request, CancellationToken cancellationToken)
        {
            var motorcycle = await repository.GetByIdAsync(request.Id);

            if (motorcycle == null)
                throw new Exception("Moto não encontrada");

            motorcycle.UpdateLicensePlate(request.NewPlate);
            await repository.UpdateAsync(motorcycle);
        }
    }
}
