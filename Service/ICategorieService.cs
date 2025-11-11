using System.Collections.Generic;
using GestionStockv1.Model;

namespace GestionStockv1.Service
{
    public interface ICategorieService
    {
        void AddCategorie(string libelle);
        List<Categorie> GetAllCategories();
        Categorie? GetById(int id);
    }
}
