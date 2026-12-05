
namespace ParcelTrack.Models
{
    // What the API sends back for one parcel.
    public class ParcelDto
    {
        public int Id { get; set; }

        public string TrackingCode { get; set; } = "";

        public string Recipient { get; set; } = "";

        public double WeightKg { get; set; }

        public string Status { get; set; } = "";

        public int? BranchId { get; set; }

        public string? BranchName { get; set; }

        // Calculated delivery fee in Jamaican dollars.
        public decimal DeliveryFee { get; set; }
    }
}
