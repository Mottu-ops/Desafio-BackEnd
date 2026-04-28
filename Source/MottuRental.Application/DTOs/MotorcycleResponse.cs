namespace MottuRental.Application.DTOs
{
    public record MotorcycleResponse(
        Guid Id,
        int Year,
        string Model,
        string LicensePlate
    );
}
