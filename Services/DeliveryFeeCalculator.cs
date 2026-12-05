
namespace ParcelTrack.Services
{
    public class DeliveryFeeCalculator : IDeliveryFeeCalculator
    {
        public decimal CalculateFee(decimal weightKg, string parish)
        {
            // Round the parcel's weight up to the next whole kilogram.
            decimal roundedWeight = (decimal)Math.Ceiling(weightKg);

            // Base fee plus weight charge.
            decimal fee = 500m + (roundedWeight * 150m);

            // Add J$300 if the destination is outside
            // Kingston and St Andrew.
            if (!string.Equals(parish, "Kingston",
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(parish, "St Andrew",
                    StringComparison.OrdinalIgnoreCase))
            {
                fee += 300m;
            }

            return fee;
        }
    }
}
