using System.Collections.Generic;
using GestionStockv1.Model;
using GestionStockv1.Repository;

namespace GestionStockv1.Service
{
    public class ProduitService : IProduitService
    {
        private readonly IProduitRepository _produitRepository;
        private readonly ICategorieRepository _categorieRepository;

        public ProduitService(IProduitRepository produitRepository,
                              ICategorieRepository categorieRepository)
        {
            _produitRepository = produitRepository;
            _categorieRepository = categorieRepository;
        }

        public void AddProduit(string libelle, decimal prix, int qte, int categorieId)
        {
            var cat = _categorieRepository.FindById(categorieId);
            // on pourrait lever une exception, mais on reste simple
            var produit = new Produit
            {
                Libelle = libelle,
                Prix = prix,
                QuantiteEnStock = qte,
                Categorie = cat
            };
            _produitRepository.Add(produit);
        }

        public List<Produit> GetAllProduits()
        {
            return _produitRepository.FindAll();
        }

        public List<Produit> GetProduitsByCategorie(int categorieId)
        {
            return _produitRepository.FindByCategorie(categorieId);
        }

        public Produit? GetProduitLePlusCher()
        {
            return _produitRepository.FindMostExpensive();
        }
    }
}
