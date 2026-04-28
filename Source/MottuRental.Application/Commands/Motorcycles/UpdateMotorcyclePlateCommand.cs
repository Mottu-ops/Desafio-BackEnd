using MediatR;
namespace MottuRental.Application.Commands.Motorcycles
{
    public record UpdateMotorcyclePlateCommand(Guid Id, string NewPlate) : IRequest;
}
