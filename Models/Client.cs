public class Client
{
    public int ClientID { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }

    public ICollection<Booking> Bookings { get; set; }
}
