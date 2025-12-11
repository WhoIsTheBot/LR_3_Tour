public class Tour
{
    public int TourID { get; set; }
    public string TourName { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }

    public ICollection<Booking> Bookings { get; set; }
}
