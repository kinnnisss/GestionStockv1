using System.Collections.Generic;
using System.Linq;
using GestionStockv1.Model;

namespace GestionStockv1.Repository
{
    public class InMemoryCategorieRepository : ICategorieRepository
    {
        private readonly List<Categorie> _categories;
        private int _nextId = 1;

        public InMemoryCategorieRepository()
        {
            _categories = new List<Categorie>();
           
        }

        public void Add(Categorie categorie)
        {
            categorie.Id = _nextId++;
            _categories.Add(categorie);
        }

        public List<Categorie> FindAll()
        {
            return _categories.ToList();
        }

        public Categorie? FindById(int id)
        {
            return _categories.FirstOrDefault(c => c.Id == id);
        }
    }
}
