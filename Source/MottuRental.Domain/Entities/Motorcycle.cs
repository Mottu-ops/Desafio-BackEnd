namespace MottuRental.Domain.Entities
{
    public class Motorcycle
    {
        public Guid Id { get; private set; }
        public int Year { get; private set; }
        public string Model { get; private set; }
        public string LicensePlate { get; private set; }

        public Motorcycle(int year, string model, string licensePlate)
        {
            Id = Guid.NewGuid();
            Year = year;
            Model = model;
            LicensePlate = licensePlate;
        }

        public void UpdateLicensePlate(string newPlate)
        {
            LicensePlate = newPlate;
        }
    }
}
