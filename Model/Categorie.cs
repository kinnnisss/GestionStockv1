namespace GestionStockv1.Model
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Libelle { get; set; }

        public Categorie()
        {
        }

        public Categorie(int id, string libelle)
        {
            Id = id;
            Libelle = libelle;
        }

        public override string ToString()
        {
            return $"{Id} - {Libelle}";
        }
    }
}
