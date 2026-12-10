using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Controllers;
using Module04_Fournisseurs_Achats_API_NET10.Data;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Repositories;
using Module04_Fournisseurs_Achats_API_NET10.Services;
using Module04_Fournisseurs_Achats_API_NET10.Views;

namespace Module04_Fournisseurs_Achats_API_NET10;

internal static class Program
{
    private static void Main(string[] args)
    {
        var databaseApi = new MySqlDatabaseApi();
        if (!databaseApi.TestConnection(out var databaseMessage))
        {
            Console.WriteLine(databaseMessage);
            Console.WriteLine("Vérifiez MySQL, la base gestion_supermarche et les droits de l'utilisateur shop.");
            return;
        }
        try { databaseApi.Initialize(); }
        catch (Exception ex) { Console.WriteLine("Initialisation base de données impossible : " + ex.Message); return; }
        DatabaseRuntime.Configure(databaseApi);
        Console.WriteLine(databaseMessage);
        // Composition root : toutes les API internes sont raccordées ici.
        IProductCatalog productCatalog = new MySqlProductCatalog();
        IStockService stockService = new MySqlStockService();

        ISupplierRepository supplierRepository = new MySqlSupplierRepository();
        IPurchaseOrderRepository purchaseRepository = new MySqlPurchaseOrderRepository();

        ISupplierService supplierService = new SupplierService(supplierRepository);
        IPurchaseService purchaseService = new PurchaseService(
            purchaseRepository,
            supplierRepository,
            productCatalog,
            stockService,
            vatRate: 0.1925m);

        var supplierView = new SupplierView();
        var purchaseView = new PurchaseView();
        var stockView = new StockView();
        var controller = new PurchaseController(
            supplierService, purchaseService, productCatalog, stockService,
            supplierView, purchaseView, stockView);
        var mainView = new MainView(controller);

        if (args.Any(arg => arg.Equals("--demo", StringComparison.OrdinalIgnoreCase)))
        {
            DemoRunner.Run(supplierService, purchaseService, stockService);
            return;
        }

        if (args.Any(arg => arg.Equals("--list-apis", StringComparison.OrdinalIgnoreCase)))
        {
            DemoRunner.ListApis();
            return;
        }

        mainView.Run();
    }
}
