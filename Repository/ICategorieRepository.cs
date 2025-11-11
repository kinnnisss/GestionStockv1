using System.Collections.Generic;
using GestionStockv1.Model;

namespace GestionStockv1.Repository
{
    public interface ICategorieRepository
    {
        void Add(Categorie categorie);
        List<Categorie> FindAll();
        Categorie? FindById(int id);
    }
}
