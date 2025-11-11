using System.Collections.Generic;
using GestionStockv1.Model;

namespace GestionStockv1.Repository
{
    public interface IProduitRepository
    {
        void Add(Produit produit);
        List<Produit> FindAll();
        List<Produit> FindByCategorie(int categorieId);
        Produit? FindMostExpensive();
    }
}
