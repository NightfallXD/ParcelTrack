
namespace ParcelTrack.Services
{
    public interface IDeliveryFeeCalculator
    {
        decimal CalculateFee(decimal weightKg, string parish);
    }
}
