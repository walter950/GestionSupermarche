# Guide pédagogique — les API du module 4

## Que signifie « API » dans cette version ?

Dans ce projet console, les API sont des **interfaces C# internes**. Elles sont utilisées directement par les classes de l'application, dans le même processus. Elles ne passent pas par Internet, une URL, HTTP ou une clé API. Ce ne sont donc pas des API REST.

Une interface est un contrat : elle indique quelles opérations sont disponibles, sans définir leur réalisation. Une classe qui implémente l'interface fournit le code concret.

## Les six contrats API

| API | À quoi elle sert | Implémentation de démonstration |
|---|---|---|
| `IProductCatalog` | Rechercher un produit par référence et afficher le catalogue | `InMemoryProductCatalog` |
| `IStockService` | Enregistrer une entrée et consulter le stock / les mouvements | `InMemoryStockService` |
| `ISupplierRepository` | Enregistrer et retrouver les fournisseurs | `SupplierRepository` |
| `IPurchaseOrderRepository` | Enregistrer et retrouver les commandes | `PurchaseOrderRepository` |
| `ISupplierService` | Appliquer les règles métier des fournisseurs | `SupplierService` |
| `IPurchaseService` | Créer, consulter, réceptionner et annuler des commandes | `PurchaseService` |

## Exemple 1 — vérifier un produit

Le service Achat utilise `IProductCatalog` :

```csharp
ProductInfo? product = _products.FindByReference("P001");
if (product is null)
    throw new GestionException("Produit introuvable.");
```

Le service ne sait pas si le catalogue est une liste, un fichier JSON ou une base SQL. Il connaît uniquement le contrat `IProductCatalog`.

## Exemple 2 — appeler l'API Stock après une réception

```csharp
_stock.RegisterStockEntry(
    line.ProductReference,
    quantityReceived,
    order.Id,
    $"Réception commande fournisseur #{order.Id}");
```

L'implémentation `InMemoryStockService` ajoute la quantité au stock et crée un `StockMovement` de type `ENTREE`.

## Pourquoi passer par une interface ?

Le membre 4 peut développer les achats sans connaître les détails internes du module 2. Lors de l'intégration, le membre 2 fournit un adaptateur qui implémente `IProductCatalog` et `IStockService`, ou les contrats peuvent être déplacés dans un projet `Shared` référencé par les deux modules.

La règle essentielle : le module Achat ne doit pas posséder une deuxième copie indépendante du stock. Il doit appeler le service officiel du module Stock.

## Composition des API dans Program.cs

`Program.cs` relie les contrats aux implémentations :

```csharp
IProductCatalog productCatalog = new InMemoryProductCatalog(...);
IStockService stockService = new InMemoryStockService(productCatalog, ...);
ISupplierRepository supplierRepository = new SupplierRepository();
IPurchaseOrderRepository orderRepository = new PurchaseOrderRepository();
ISupplierService supplierService = new SupplierService(supplierRepository);
IPurchaseService purchaseService = new PurchaseService(
    orderRepository, supplierRepository, productCatalog, stockService, 0.1925m);
```

C'est une injection de dépendances manuelle : `PurchaseService` reçoit ses dépendances depuis le point de démarrage.

## Lancer les vérifications

```powershell
dotnet run -- --list-apis
dotnet run -- --demo
```

Le scénario `--demo` crée un fournisseur et une commande, reçoit une partie puis le reliquat, vérifie le stock final et confirme le statut `Recue`.

## Si l'on veut une vraie API REST plus tard

Il faudra créer un service HTTP (par exemple ASP.NET Core Web API) avec des routes comme `GET /api/products/P001` et `POST /api/stock/entries`. Le programme console utilisera alors `HttpClient` pour envoyer des requêtes HTTP et lire des réponses JSON. Cette couche REST n'est pas incluse ici, car les besoins du module 4 du projet académique définissent des interfaces C# internes et non un serveur Web.
