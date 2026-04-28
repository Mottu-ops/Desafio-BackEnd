namespace MottuRental.Application.DTOs
{
    public record RentalCalculationResponse(
        decimal TotalValue,
        decimal PenaltyValue,
        int TotalDays,
        bool IsEarlyReturn
    );
}
