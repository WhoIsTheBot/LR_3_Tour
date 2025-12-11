public class Booking
{
    public int BookingID { get; set; }

    public int ClientID { get; set; }
    public Client Client { get; set; }

    public int TourID { get; set; }
    public Tour Tour { get; set; }

    public DateTime BookingDate { get; set; }
    public int Duration { get; set; }
    public int Quantity { get; set; }
    public decimal Discount { get; set; }
}
