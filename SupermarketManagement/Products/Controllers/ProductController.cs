using SupermarketManagement.Core;
using SupermarketManagement.Products.Models;
using SupermarketManagement.Products.Services.Interfaces;
using SupermarketManagement.Products.Views;

namespace SupermarketManagement.Products.Controllers;

public class ProductController
{
    private readonly IProductService _service;
    private readonly ProductView _view;
    public ProductController(IProductService service, ProductView view) { _service = service; _view = view; }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            _view.ShowMenu();
            int choice = InputHelper.ReadInt("Votre choix : ", 0, 10);
            try
            {
                switch (choice)
                {
                    case 1:
                        var added = _service.AddProduct(_view.ReadProduct(_service.GetCategories()));
                        Console.WriteLine($"Produit #{added.Id} enregistré."); break;
                    case 2: _view.DisplayProducts(_service.GetAll()); break;
                    case 3:
                        string keyword = InputHelper.ReadRequired("Nom ou code-barres : ");
                        _view.DisplayProducts(_service.Search(keyword)); break;
                    case 4:
                        int editId = InputHelper.ReadInt("ID du produit : ", 1);
                        Product old = _service.GetById(editId) ?? throw new GestionException("Produit introuvable.");
                        _service.UpdateProduct(_view.ReadProduct(_service.GetCategories(), old));
                        Console.WriteLine("Produit modifié."); break;
                    case 5:
                        _service.DeactivateProduct(InputHelper.ReadInt("ID à désactiver : ", 1));
                        Console.WriteLine("Produit désactivé."); break;
                    case 6:
                        var category = _service.AddCategory(InputHelper.ReadRequired("Nom de la catégorie : "));
                        Console.WriteLine($"Catégorie #{category.Id} créée."); break;
                    case 7:
                        _view.DisplayProducts(_service.GetAll());
                        int productId = InputHelper.ReadInt("ID produit : ", 1);
                        Console.WriteLine("1. Entrée  2. Sortie  3. Perte/casse");
                        var type = (StockMovementType)InputHelper.ReadInt("Type : ", 1, 3);
                        int quantity = InputHelper.ReadInt("Quantité : ", 1);
                        string reason = InputHelper.ReadRequired("Motif : ");
                        _service.RegisterStockMovement(productId, quantity, type, reason);
                        Console.WriteLine("Mouvement enregistré."); break;
                    case 8: _view.DisplayProducts(_service.GetLowStockProducts()); break;
                    case 9: _view.DisplayProducts(_service.GetExpensiveProducts()); break;
                    case 10: _view.DisplayMovements(_service.GetMovements()); break;
                    case 0: running = false; break;
                }
            }
            catch (GestionException ex) { Console.WriteLine($"Erreur : {ex.Message}"); }
            if (running) InputHelper.Pause();
        }
    }
}
