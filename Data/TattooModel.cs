namespace ASPzaMastilo.Data
{
    public class TattooModel
    {
        public int ID {  get; set; }
        public string Name { get; set; }
        //public string Style { get; set; }
        //public string Desc {  get; set; }
        public string Size {  get; set; }
        public decimal Price {  get; set; }
        //public int Date {  get; set; }
        public string ImageURL {  get; set; }
        public int CategoryID {  get; set; }
        public Category Categories { get; set; }
        public DateTime DateRegister { get; set;}
        public ICollection<Booking> Bookings {  get; set; }
    }
}
