using System;
using GestionStockv1.Service;

namespace GestionStockv1.View
{
    public class AppConsole
    {
        private readonly ICategorieService _categorieService;
        private readonly IProduitService _produitService;

        public AppConsole(ICategorieService categorieService, IProduitService produitService)
        {
            _categorieService = categorieService;
            _produitService = produitService;
        }

        public void Run()
        {
            int choix = -1;
            do
            {
                AfficherMenu();
                Console.Write("Votre choix : ");
                var saisie = Console.ReadLine();
                int.TryParse(saisie, out choix);

                switch (choix)
                {
                    case 1:
                        AjouterCategorie();
                        break;
                    case 2:
                        ListerCategories();
                        break;
                    case 3:
                        AjouterProduit();
                        break;
                    case 4:
                        ListerProduits();
                        break;
                    case 5:
                        ListerProduitsParCategorie();
                        break;
                    case 6:
                        ProduitLePlusCher();
                        break;
                    case 7:
                        Console.WriteLine("Au revoir !");
                        break;
                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }

                Console.WriteLine();
            } while (choix != 7);
        }

        private void AfficherMenu()
        {
            Console.WriteLine("===== GESTION STOCK v1 =====");
            Console.WriteLine("1. Ajouter Catégorie");
            Console.WriteLine("2. Lister Catégories");
            Console.WriteLine("3. Ajouter Produit");
            Console.WriteLine("4. Lister Produits");
            Console.WriteLine("5. Lister Produits par Catégorie");
            Console.WriteLine("6. Produit le plus cher");
            Console.WriteLine("7. Quitter");
        }

        private void AjouterCategorie()
        {
            Console.Write("Libellé catégorie : ");
            string libelle = Console.ReadLine();
            _categorieService.AddCategorie(libelle);
            Console.WriteLine("Catégorie ajoutée.");
        }

        private void ListerCategories()
        {
            var cats = _categorieService.GetAllCategories();
            if (cats.Count == 0)
            {
                Console.WriteLine("Aucune catégorie.");
                return;
            }

            Console.WriteLine("Liste des catégories :");
            foreach (var c in cats)
            {
                Console.WriteLine($"{c.Id} - {c.Libelle}");
            }
        }

        private void AjouterProduit()
        {
            Console.Write("Libellé produit : ");
            string libelle = Console.ReadLine();

            Console.Write("Prix : ");
            decimal prix = 0;
            decimal.TryParse(Console.ReadLine(), out prix);

            Console.Write("Quantité en stock : ");
            int qte = 0;
            int.TryParse(Console.ReadLine(), out qte);

            Console.Write("Id catégorie : ");
            int catId = 0;
            int.TryParse(Console.ReadLine(), out catId);

            _produitService.AddProduit(libelle, prix, qte, catId);
            Console.WriteLine("Produit ajouté.");
        }

        private void ListerProduits()
        {
            var produits = _produitService.GetAllProduits();
            if (produits.Count == 0)
            {
                Console.WriteLine("Aucun produit.");
                return;
            }

            Console.WriteLine("Liste des produits :");
            foreach (var p in produits)
            {
                Console.WriteLine(p.ToString());
            }
        }

        private void ListerProduitsParCategorie()
        {
            Console.Write("Id catégorie : ");
            int catId = 0;
            int.TryParse(Console.ReadLine(), out catId);

            var produits = _produitService.GetProduitsByCategorie(catId);
            if (produits.Count == 0)
            {
                Console.WriteLine("Aucun produit pour cette catégorie.");
                return;
            }

            Console.WriteLine("Produits de la catégorie :");
            foreach (var p in produits)
            {
                Console.WriteLine(p.ToString());
            }
        }

        private void ProduitLePlusCher()
        {
            var prod = _produitService.GetProduitLePlusCher();
            if (prod == null)
            {
                Console.WriteLine("Aucun produit enregistré.");
                return;
            }

            Console.WriteLine("Produit le plus cher :");
            Console.WriteLine(prod.ToString());
        }
    }
}

