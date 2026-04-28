namespace MottuRental.Application.DTOs
{
    public record RiderResponse(
        Guid Id,
        string Name,
        string Cnpj,
        DateTime BirthDate,
        string CnhNumber,
        string CnhType,
        string? CnhImageUrl 
    );
}
