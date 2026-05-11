namespace ASPzaMastilo.Data
{
    public class Category
    {
        public int CategoryID {  get; set; }
        public string Name {  get; set; }
        public ICollection<TattooModel> TattooModels {  get; set; }
    }
}
