using System.Collections.Generic;
using System.Linq;
using GestionStockv1.Model;

namespace GestionStockv1.Repository
{
    public class InMemoryProduitRepository : IProduitRepository
    {
        private readonly List<Produit> _produits;
        private int _nextId = 1;

        public InMemoryProduitRepository()
        {
            _produits = new List<Produit>();
        }

        public void Add(Produit produit)
        {
            produit.Id = _nextId++;
            _produits.Add(produit);
        }

        public List<Produit> FindAll()
        {
            return _produits.ToList();
        }

        public List<Produit> FindByCategorie(int categorieId)
        {
            return _produits
                .Where(p => p.Categorie != null && p.Categorie.Id == categorieId)
                .ToList();
        }

        public Produit? FindMostExpensive()
        {
            if (_produits.Count == 0)
                return null;

            return _produits
                .OrderByDescending(p => p.Prix)
                .FirstOrDefault();
        }
    }
}
