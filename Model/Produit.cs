namespace GestionStockv1.Model
{
    public class Produit
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public decimal Prix { get; set; }
        public int QuantiteEnStock { get; set; }
        public Categorie Categorie { get; set; }

        // Montant en stock = prix * qté
        public decimal MontantEnStock
        {
            get { return Prix * QuantiteEnStock; }
        }

        public Produit()
        {
        }

        public Produit(int id, string libelle, decimal prix, int quantiteEnStock, Categorie categorie)
        {
            Id = id;
            Libelle = libelle;
            Prix = prix;
            QuantiteEnStock = quantiteEnStock;
            Categorie = categorie;
        }

        public override string ToString()
        {
            string cat = Categorie != null ? Categorie.Libelle : "Aucune catégorie";
            return $"{Id} - {Libelle} | {Prix} FCFA | Qté: {QuantiteEnStock} | Cat: {cat} | Montant stock: {MontantEnStock}";
        }
    }
}
