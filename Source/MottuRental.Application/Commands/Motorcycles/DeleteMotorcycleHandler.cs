using MediatR;
using MottuRental.Domain.Repositories;

namespace MottuRental.Application.Commands.Motorcycles
{
    namespace MottuRental.Application.Commands.Motorcycles
    {
        public class DeleteMotorcycleHandler(IMotorcycleRepository repository) : IRequestHandler<DeleteMotorcycleCommand>
        {
            public async Task Handle(DeleteMotorcycleCommand request, CancellationToken cancellationToken)
            {
                await repository.DeleteAsync(request.Id);
            }
        }
    }
}
