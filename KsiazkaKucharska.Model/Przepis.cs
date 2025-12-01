namespace KsiazkaKucharska.Model
{
    public class Przepis : Encja
    {
        public string Tytul { get; set; }
        public string Opis { get; set; }
        public string Kategoria { get; set; }
        public PoziomTrudnosci PoziomTrudnosci { get; set; }
        public int CzasPrzygotowaniaMin { get; set; }
        public int LiczbaPorcji { get; set; }
        public List<Skladnik> Skladniki { get; set; } = new();
        public List<Instrukcja> Instrukcje { get; set; } = new();
        public string Autor { get; set; }
    }
}
