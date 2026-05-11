using Microsoft.AspNetCore.Identity;

namespace ASPzaMastilo.Data
{
    public class Client:IdentityUser
    {
      
        public string FirstName { get; set; }
        public string LastName { get; set; }
       
       
        public ICollection<Booking> Bookings { get; set; }
    }
}
