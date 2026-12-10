# Module 04 — Fournisseurs et Achats | .NET 10

Version pédagogique exécutable du module 4 avec six API internes C# (interfaces), MVC console, Repository, Service et `GestionException`.

## Prérequis
- SDK .NET 10 installé (`dotnet --version` doit afficher `10.x`).
- VS Code avec l'extension C#.
- Aucune bibliothèque NuGet externe n'est nécessaire.

## Lancer l'application
Ouvrir le dossier qui contient `Module04_Fournisseurs_Achats_API_NET10.csproj`, puis exécuter :

```powershell
dotnet restore
dotnet build
dotnet run
```

## Tester automatiquement les API

```powershell
dotnet run -- --list-apis
dotnet run -- --demo
```

`--demo` exécute un scénario reproductible : création d'un fournisseur, création d'une commande de deux produits, réception partielle, réception totale, mise à jour du stock et contrôle du statut final.

## Produits de démonstration

| Référence | Produit | Stock initial |
|---|---|---:|
| P001 | Riz parfumé 5 kg | 20 |
| P002 | Huile végétale 1 L | 35 |
| P003 | Sucre 1 kg | 50 |
| P004 | Savon de ménage | 40 |
| P005 | Lait en poudre 400 g | 15 |

## API comprises

- `IProductCatalog` : rechercher/lister les produits.
- `IStockService` : enregistrer une entrée, consulter le stock et les mouvements.
- `ISupplierRepository` : stockage des fournisseurs.
- `IPurchaseOrderRepository` : stockage des commandes.
- `ISupplierService` : opérations métier des fournisseurs.
- `IPurchaseService` : opérations métier des commandes et réceptions.

Ce sont des API internes C# fondées sur des interfaces, et non des API REST/HTTP. La version contient des implémentations en mémoire pour pouvoir fonctionner seule. Consultez `Docs/ARCHITECTURE.md` pour l'architecture et `Docs/GUIDE_API.md` pour les explications détaillées des six API et l'intégration avec le membre 2. Vous pouvez exécuter `./scripts/test-api.ps1` dans PowerShell pour lancer le build et le scénario automatique.

## TVA
Le taux de 19,25 % est une valeur de démonstration configurable dans `Program.cs`. Vérifiez le taux applicable à votre exercice avant de présenter des factures réelles.

## Persistance
Les données sont en mémoire et sont réinitialisées à la fermeture du programme. C'est volontaire pour cette première version d'apprentissage, conformément à la consigne d'origine. Les repositories peuvent ensuite être remplacés par une persistance JSON ou SQL.


## Persistance JSON automatique (version enrichie)

Au démarrage, les repositories rechargent les fichiers JSON présents dans `Data/Storage/` à la racine du projet. Après chaque ajout/modification, la sauvegarde est effectuée automatiquement par écriture temporaire puis remplacement du fichier. Fichiers : `suppliers.json`, `purchase-orders.json`, `products.json`, `stock.json`, `stock-movements.json`. Ne supprimez pas ces fichiers si vous souhaitez conserver les données.

Les six contrats internes restent : `IProductCatalog`, `IStockService`, `ISupplierRepository`, `IPurchaseOrderRepository`, `ISupplierService`, `IPurchaseService`. Ce sont des interfaces C# internes, pas des API HTTP/REST. En intégration, les deux contrats catalogue/stock doivent être reliés aux services partagés du membre 2 plutôt que de dupliquer les produits et le stock.

### Vérification rapide

```powershell
dotnet run -- --demo
dotnet run
```

Le scénario `--demo` crée un fournisseur, une commande, effectue une réception partielle puis le solde, et vérifie que le stock augmente uniquement des quantités reçues. Relancez `dotnet run -- --list-apis` pour afficher les six contrats.


## Persistance JSON automatique (version enrichie)

Au démarrage, les repositories rechargent les fichiers JSON présents dans `Data/Storage/` à la racine du projet. Après chaque ajout/modification, la sauvegarde est effectuée automatiquement par écriture temporaire puis remplacement du fichier. Fichiers : `suppliers.json`, `purchase-orders.json`, `products.json`, `stock.json`, `stock-movements.json`. Ne supprimez pas ces fichiers si vous souhaitez conserver les données.

Les six contrats internes restent : `IProductCatalog`, `IStockService`, `ISupplierRepository`, `IPurchaseOrderRepository`, `ISupplierService`, `IPurchaseService`. Ce sont des interfaces C# internes, pas des API HTTP/REST. En intégration, les deux contrats catalogue/stock doivent être reliés aux services partagés du membre 2 plutôt que de dupliquer les produits et le stock.

### Vérification rapide

```powershell
dotnet run -- --demo
dotnet run
```

Le scénario `--demo` crée un fournisseur, une commande, effectue une réception partielle puis le solde, et vérifie que le stock augmente uniquement des quantités reçues. Relancez `dotnet run -- --list-apis` pour afficher les six contrats.


## Persistance JSON automatique (version enrichie)

Au démarrage, les repositories rechargent les fichiers JSON présents dans `Data/Storage/` à la racine du projet. Après chaque ajout/modification, la sauvegarde est effectuée automatiquement par écriture temporaire puis remplacement du fichier. Fichiers : `suppliers.json`, `purchase-orders.json`, `products.json`, `stock.json`, `stock-movements.json`. Ne supprimez pas ces fichiers si vous souhaitez conserver les données.

Les six contrats internes restent : `IProductCatalog`, `IStockService`, `ISupplierRepository`, `IPurchaseOrderRepository`, `ISupplierService`, `IPurchaseService`. Ce sont des interfaces C# internes, pas des API HTTP/REST. En intégration, les deux contrats catalogue/stock doivent être reliés aux services partagés du membre 2 plutôt que de dupliquer les produits et le stock.

### Vérification rapide

```powershell
dotnet run -- --demo
dotnet run
```

Le scénario `--demo` crée un fournisseur, une commande, effectue une réception partielle puis le solde, et vérifie que le stock augmente uniquement des quantités reçues. Relancez `dotnet run -- --list-apis` pour afficher les six contrats.


## Persistance JSON automatique (version enrichie)

Au démarrage, les repositories rechargent les fichiers JSON présents dans `bin/Debug/net10.0/Data/Storage/`. Après chaque ajout/modification, la sauvegarde est effectuée automatiquement par écriture temporaire puis remplacement du fichier. Fichiers : `suppliers.json`, `purchase-orders.json`, `products.json`, `stock.json`, `stock-movements.json`. Ne supprimez pas ces fichiers si vous souhaitez conserver les données.

Les six contrats internes restent : `IProductCatalog`, `IStockService`, `ISupplierRepository`, `IPurchaseOrderRepository`, `ISupplierService`, `IPurchaseService`. Ce sont des interfaces C# internes, pas des API HTTP/REST. En intégration, les deux contrats catalogue/stock doivent être reliés aux services partagés du membre 2 plutôt que de dupliquer les produits et le stock.

### Vérification rapide

```powershell
dotnet run -- --demo
dotnet run
```

Le scénario `--demo` crée un fournisseur, une commande, effectue une réception partielle puis le solde, et vérifie que le stock augmente uniquement des quantités reçues. Relancez `dotnet run -- --list-apis` pour afficher les six contrats.


## Persistance et connexion MySQL

Le module vérifie la connexion à `gestion_supermarche` via `shop` sur `127.0.0.1:3306`. Les repositories JSON continuent d'enregistrer les fichiers sous `%LOCALAPPDATA%\Module04_Fournisseurs_Achats\Data\Storage` et synchronisent chaque instantané dans `application_snapshots`. Au redémarrage, le JSON local est prioritaire ; s'il manque, le module restaure l'instantané depuis MySQL. Le dump `gestion_supermarche.sql` doit avoir été importé avant le lancement.

```powershell
dotnet restore
dotnet build
dotnet run
```

## Persistance MySQL

Le Module 4 utilise directement les tables `fournisseurs`, `produits`, `commandes_fournisseur`, `lignes_commande` et `mouvements_stock` de `gestion_supermarche`. Les réceptions modifient le stock et créent un mouvement dans une transaction SQL.
