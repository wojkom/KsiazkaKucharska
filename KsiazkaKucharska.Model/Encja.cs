namespace KsiazkaKucharska.Model
{
    public abstract class Encja
    {
        public int Id { get; set; }
        public DateTime MomentUtworzenia { get; set; } = DateTime.Now;
        public DateTime MomentModyfikacji { get; set; } = DateTime.Now;
    }
}
