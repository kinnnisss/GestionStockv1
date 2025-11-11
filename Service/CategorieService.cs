using System.Collections.Generic;
using GestionStockv1.Model;
using GestionStockv1.Repository;

namespace GestionStockv1.Service
{
    public class CategorieService : ICategorieService
    {
        private readonly ICategorieRepository _categorieRepository;

        public CategorieService(ICategorieRepository categorieRepository)
        {
            _categorieRepository = categorieRepository;
        }

        public void AddCategorie(string libelle)
        {
            var cat = new Categorie
            {
                Libelle = libelle
            };
            _categorieRepository.Add(cat);
        }

        public List<Categorie> GetAllCategories()
        {
            return _categorieRepository.FindAll();
        }

        public Categorie? GetById(int id)
        {
            return _categorieRepository.FindById(id);
        }
    }
}
