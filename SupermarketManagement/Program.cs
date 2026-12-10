using SupermarketManagement.Core;
using SupermarketManagement.Users.Repositories.Implementations;
using SupermarketManagement.Users.Services.Implementations;
using SupermarketManagement.Users.Views;
using SupermarketManagement.Users.Controllers;
using SupermarketManagement.Products.Repositories.Implementations;
using SupermarketManagement.Products.Services.Implementations;
using SupermarketManagement.Products.Views;
using SupermarketManagement.Products.Controllers;
using SupermarketManagement.Sales.Repositories.Implementations;
using SupermarketManagement.Sales.Services.Implementations;
using SupermarketManagement.Sales.Views;
using SupermarketManagement.Sales.Controllers;
using SupermarketManagement.Purchases.Repositories.Implementations;
using SupermarketManagement.Purchases.Services.Implementations;
using SupermarketManagement.Purchases.Views;
using SupermarketManagement.Purchases.Controllers;
using SupermarketManagement.Purchases.Data;
using SupermarketManagement.Customers.Repositories.Implementations;
using SupermarketManagement.Customers.Services.Implementations;
using SupermarketManagement.Customers.Views;
using SupermarketManagement.Customers.Controllers;
using SupermarketManagement.Reports.Services.Implementations;
using SupermarketManagement.Reports.Views;
using SupermarketManagement.Reports.Controllers;

// Démarrage de l'API MySQL : la base fournie est vérifiée avant de construire les repositories.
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

// Composition manuelle des dépendances : chaque module partage les mêmes repositories et services.
var userRepository = new UserRepository();
var userService = new UserService(userRepository);
var userController = new UserController(userService, new UserView());

var productRepository = new ProductRepository();
var productService = new ProductService(productRepository);
var productController = new ProductController(productService, new ProductView());

var saleRepository = new SaleRepository();
var customerRepository = new CustomerRepository();
var customerService = new CustomerService(customerRepository);
var saleService = new SaleService(saleRepository, productService, customerService);
var saleController = new SaleController(saleService, productService, customerService, new SaleView());

// Module 4 repris du projet autonome Module04_Fournisseurs_Achats_NET10.zip.
// Les adaptateurs ci-dessous relient son catalogue et ses réceptions au ProductService unique du membre 2.
var supplierRepository = new SupplierRepository();
var purchaseRepository = new PurchaseOrderRepository();
var productCatalog = new ProductCatalogAdapter(productService);
var stockAdapter = new ProductStockAdapter(productService, productCatalog);
var supplierService = new SupplierService(supplierRepository);
var purchaseService = new PurchaseService(purchaseRepository, supplierRepository, productCatalog, stockAdapter);
var purchaseController = new PurchaseController(
    supplierService, purchaseService, productCatalog, stockAdapter,
    new SupplierView(), new PurchaseView());

var customerController = new CustomerController(customerService, saleRepository, new CustomerView());
var reportService = new ReportService(saleRepository, productService, customerService);
var reportController = new ReportController(reportService, new ReportView());

var application = new MenuPrincipal(userController, productController, saleController,
    purchaseController, customerController, reportController, new MenuView());
application.Run();
