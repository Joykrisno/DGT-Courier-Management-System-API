namespace DGT_Courier_Management_System_API.Models
{
    public class Parcel
    {
        public int Id { get; set; }

        public int ParcelId { get; set; }
        public string TrackingNumber { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverAddress { get; set; }
        public int CourierStaffId { get; set; }
        public string Status { get; set; } // Pending, In Transit, Delivered
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

    }
}
