using System.Collections.Generic;
using GestionStockv1.Model;

namespace GestionStockv1.Service
{
    public interface IProduitService
    {
        void AddProduit(string libelle, decimal prix, int qte, int categorieId);
        List<Produit> GetAllProduits();
        List<Produit> GetProduitsByCategorie(int categorieId);
        Produit? GetProduitLePlusCher();
    }
}
