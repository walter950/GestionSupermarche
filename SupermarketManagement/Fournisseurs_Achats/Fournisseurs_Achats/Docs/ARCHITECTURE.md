# Architecture — Module 04 Fournisseurs et Achats (.NET 10)

## 1. Structure

```text
Module04_Fournisseurs_Achats_API_NET10/
├── Program.cs
├── Module04_Fournisseurs_Achats_API_NET10.csproj
├── Core/
│   ├── GestionException.cs
│   └── ConsoleHelper.cs
├── Models/
│   ├── Supplier.cs
│   ├── ProductInfo.cs
│   ├── PurchaseItemRequest.cs
│   ├── PurchaseOrder.cs
│   ├── PurchaseLine.cs
│   ├── PurchaseStatus.cs
│   ├── StockLevel.cs
│   └── StockMovement.cs
├── Interfaces/                    # API internes C# (contrats)
│   ├── IProductCatalog.cs
│   ├── IStockService.cs
│   ├── ISupplierRepository.cs
│   ├── IPurchaseOrderRepository.cs
│   ├── ISupplierService.cs
│   └── IPurchaseService.cs
├── Repositories/                   # Implémentations d'accès aux données
│   ├── SupplierRepository.cs
│   └── PurchaseOrderRepository.cs
├── Services/                       # Logique métier
│   ├── SupplierService.cs
│   └── PurchaseService.cs
├── Data/                           # Implémentations de démonstration
│   ├── InMemoryProductCatalog.cs
│   ├── InMemoryStockService.cs
│   ├── AppDataSeeder.cs
│   └── DemoRunner.cs
├── Controllers/
│   └── PurchaseController.cs
├── Views/
│   ├── MainView.cs
│   ├── SupplierView.cs
│   ├── PurchaseView.cs
│   └── StockView.cs
└── Docs/
    └── ARCHITECTURE.md
```

## 2. Nature des API

Ce projet expose six API internes au sens de contrats C# : des interfaces consommées directement dans le même processus. Elles ne sont pas des API REST et ne passent pas par HTTP.

| Interface | Opérations principales | Implémentation dans cette version |
|---|---|---|
| `IProductCatalog` | `FindByReference`, `GetAll` | `InMemoryProductCatalog` |
| `IStockService` | entrée de stock, lecture du stock, mouvements | `InMemoryStockService` |
| `ISupplierRepository` | liste, recherche ID, ajout, modification | `SupplierRepository` |
| `IPurchaseOrderRepository` | liste, recherche ID, ajout, mise à jour | `PurchaseOrderRepository` |
| `ISupplierService` | ajouter, rechercher, modifier, désactiver fournisseur | `SupplierService` |
| `IPurchaseService` | créer, consulter, réceptionner, annuler commande | `PurchaseService` |

## 3. Flux lors d'une réception

1. La vue `PurchaseView` recueille l'identifiant commande, la référence produit et la quantité réellement reçue.
2. `PurchaseController` appelle `IPurchaseService.Receive`.
3. `PurchaseService` contrôle l'existence de la commande et la quantité restant à recevoir.
4. `PurchaseService` appelle `IStockService.RegisterStockEntry`.
5. Le service de stock augmente la quantité et ajoute un mouvement de type `ENTREE`.
6. Le service Achat met à jour la quantité reçue et le statut de la commande.

## 4. Remplacement des API de démonstration par celles du membre 2

Dans le dépôt commun, le membre 2 doit fournir des classes qui implémentent les contrats `IProductCatalog` et `IStockService`, ou un adaptateur qui délègue vers ses interfaces existantes.

Le membre 4 ne doit pas créer son propre stock. Il doit appeler le même service de stock que les ventes et les ajustements d'inventaire.

## 5. Persistance

Comme dans la consigne pédagogique, cette version utilise des listes et dictionnaires en mémoire. Les données sont perdues à la fermeture. La sauvegarde JSON ou SQL Server pourra être ajoutée ensuite sans changer les contrôleurs, à condition de conserver les interfaces des repositories.
