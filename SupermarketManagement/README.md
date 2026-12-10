# SupermarketManagement — projet complet corrigé (.NET 10)

Application console C# qui réunit les cinq modules selon l'architecture demandée : **MVC + Repository + Service**. Le projet cible `net10.0` et utilise C# 14.

## Prérequis
- SDK .NET 10 installé (`dotnet --list-sdks` doit afficher une version 10.x).
- VS Code avec l'extension C# ou C# Dev Kit.
- Git installé pour le travail d'équipe.

## Démarrer dans VS Code
1. Décompresser l'archive.
2. Ouvrir le dossier `SupermarketManagement_Complet_NET10_CORRIGE` dans VS Code.
3. Ouvrir Terminal > Nouveau terminal.
4. Exécuter :

```powershell
dotnet --version
dotnet restore
dotnet build
dotnet run
```

Le point d'entrée unique est `Program.cs`. Le projet ne requiert pas de package NuGet tiers.

## Identifiants de démonstration
- Utilisateur : `admin`
- Mot de passe : `admin123!`

Changez ce compte pour une utilisation autre que la démonstration.

## Répartition des cinq membres
| Membre | Module | Dossiers |
|---|---|---|
| 1 | Architecture, utilisateurs, rôles et intégration | `Core/`, `Users/`, `Program.cs` |
| 2 | Produits, catégories, stocks et mouvements | `Products/` |
| 3 | Ventes, caisse, paiements, tickets et annulations | `Sales/` |
| 4 | Fournisseurs, commandes et réceptions | `Purchases/` |
| 5 | Clients, fidélité et rapports | `Customers/`, `Reports/` |

## Membre 4 — adaptation exacte du module autonome
Le module `Purchases/` est repris à partir des classes et règles du projet autonome `Module04_Fournisseurs_Achats_NET10.zip` précédemment généré :
- `Supplier`, `ProductInfo`, `PurchaseLine`, `PurchaseOrder`, `PurchaseStatus` ;
- contrats `ISupplierService`, `IPurchaseService`, `ISupplierRepository`, `IPurchaseOrderRepository`, `IProductCatalog` et `IStockService` ;
- `SupplierRepository`, `PurchaseOrderRepository`, `SupplierService` et `PurchaseService` ;
- vues de saisie et affichage fournisseurs/commandes, avec le menu du module.

Les namespaces et le câblage ont été adaptés au projet commun. Le `Program.cs` autonome et son `MainView` ne sont pas recopiés, car l'application complète possède déjà son unique point d'entrée et son menu général.

### Liaison au membre 2
- `ProductCatalogAdapter` implémente `IProductCatalog` et lit les produits du `IProductService` partagé.
- La référence affichée dans le module achats est l'ID du produit du membre 2. Les références numériques sont aussi utilisées dans les lignes de commande.
- `ProductStockAdapter` implémente `IStockService` et délègue la réception à `IProductService.RegisterStockMovement(..., StockMovementType.Entry, ...)`.
- Il n'existe donc pas de deuxième stock indépendant pour les achats : les quantités reçues augmentent le stock unique et ajoutent un mouvement `Entry`.

Dans la commande, sélectionner l'option 9 permet d'afficher le stock partagé et les mouvements récents.

### Règles d'achat conservées
- Ajout, recherche, affichage et modification d'un fournisseur.
- Commandes contenant plusieurs produits.
- Quantités et prix unitaires HT positifs.
- Calcul HT et TTC avec taux de démonstration `19,25 %` (`0.1925m`) configurable dans `Purchases/Services/Implementations/PurchaseService.cs`.
- Réception partielle ou complète, sans dépasser le reliquat commandé.
- Une réception met à jour le stock du membre 2 et enregistre un mouvement d'entrée.
- Statuts : `EnAttente`, `PartiellementRecue`, `Recue`.

**Référence produit dans la commande :** utiliser l'ID affiché par le catalogue intégré, par exemple `1`, `2` ou `3`, et non les références fictives `P001`/`P002`/`P003` utilisées dans le mode de démonstration autonome.

## Scénario de démonstration conseillé
1. Se connecter avec `admin` / `admin123!`.
2. Ouvrir le module Produits et vérifier les identifiants des produits.
3. Ouvrir le module Achats et ajouter un fournisseur.
4. Créer une commande et ajouter au moins deux produits par leurs ID.
5. Consulter la commande : vérifier les quantités, HT et TTC.
6. Réceptionner une partie de la quantité d'un produit.
7. Consulter la commande : le statut doit être `PartiellementRecue`.
8. Choisir l'option 9 du module Achats : constater l'augmentation du stock et le mouvement `Entry`.
9. Réceptionner le reliquat : le statut doit devenir `Recue`.
10. Revenir au module Produits et vérifier que la même quantité est visible dans le stock.

## Stockage
Les repositories utilisent des `List<T>` en mémoire. Les données sont perdues lorsque le processus se termine. Une persistance JSON ou SQL pourra être ajoutée si elle est autorisée par l'enseignant.

## GitHub
Consulter le fichier `GITHUB_ETAPES.md` fourni à la racine de l'archive pour les commandes de création du dépôt, branches `main`/`develop`, branches `feature/...` et Pull Requests.

## Limites connues
Cette version est un prototype académique local : elle ne comporte pas de persistance après fermeture, de fonctionnement multi-postes, ni de facturation fournisseur réglementaire. Le taux de TVA est une valeur de démonstration et doit être validé avant de présenter des factures comme documents fiscaux officiels.

## Vérification
Le code cible `net10.0`. La compilation doit être effectuée sur la machine de développement avec le SDK .NET 10. L'environnement de préparation de cette archive ne dispose pas de `dotnet`, donc aucune réussite de `dotnet build` n'est revendiquée ici.

## Correction du namespace du module Achats

La classe `ProductInfo` est déclarée dans le namespace `SupermarketManagement.Purchases.Models`. Le fichier `Purchases/Data/ProductStockAdapter.cs` importe donc `using SupermarketManagement.Purchases.Models;` (et non `SupermarketManagement.Products.Models.ProductInfo`).


## Persistance JSON — achats et stock partagé

Le module Produits/Stock recharge et sauvegarde ses produits, catégories et mouvements dans `Data/Storage/`. Le module Fournisseurs/Achats recharge et sauvegarde `suppliers.json` et `purchase-orders.json`. Le stock reçu par le module 4 passe par le `ProductStockAdapter` et le `ProductService` du membre 2 : aucune seconde liste de stock n'est créée. Les dépôts Utilisateurs, Produits/Stock, Ventes, Fournisseurs/Achats et Clients rechargent leurs fichiers JSON au démarrage et sauvegardent après les écritures. Pour un déploiement multi-utilisateur, utiliser MySQL/ADO.NET.

Voir `Purchases/Docs/API_INTERNES_ET_JSON.md` pour les six contrats et le scénario de test de réception.


## Persistance JSON — achats et stock partagé

Le module Produits/Stock recharge et sauvegarde ses produits, catégories et mouvements dans `Data/Storage/`. Le module Fournisseurs/Achats recharge et sauvegarde `suppliers.json` et `purchase-orders.json`. Le stock reçu par le module 4 passe par le `ProductStockAdapter` et le `ProductService` du membre 2 : aucune seconde liste de stock n'est créée. Les données Utilisateurs, Ventes et Clients de cette version restent en mémoire; elles ne sont pas encore persistées. Pour un déploiement multi-utilisateur, utiliser MySQL/ADO.NET.

Voir `Purchases/Docs/API_INTERNES_ET_JSON.md` pour les six contrats et le scénario de test de réception.


## Persistance JSON — achats et stock partagé

Le module Produits/Stock recharge et sauvegarde ses produits, catégories et mouvements dans `Data/Storage/`. Le module Fournisseurs/Achats recharge et sauvegarde `suppliers.json` et `purchase-orders.json`. Le stock reçu par le module 4 passe par le `ProductStockAdapter` et le `ProductService` du membre 2 : aucune seconde liste de stock n'est créée. Les données Utilisateurs, Ventes et Clients de cette version restent en mémoire; elles ne sont pas encore persistées. Pour un déploiement multi-utilisateur, utiliser MySQL/ADO.NET.

Voir `Purchases/Docs/API_INTERNES_ET_JSON.md` pour les six contrats et le scénario de test de réception.


## Persistance JSON — achats et stock partagé

Le module Produits/Stock recharge et sauvegarde ses produits, catégories et mouvements dans `Data/Storage/`. Le module Fournisseurs/Achats recharge et sauvegarde `suppliers.json` et `purchase-orders.json`. Le stock reçu par le module 4 passe par le `ProductStockAdapter` et le `ProductService` du membre 2 : aucune seconde liste de stock n'est créée. Les données Utilisateurs, Ventes et Clients de cette version restent en mémoire; elles ne sont pas encore persistées. Pour un déploiement multi-utilisateur, utiliser MySQL/ADO.NET.

Voir `Purchases/Docs/API_INTERNES_ET_JSON.md` pour les six contrats et le scénario de test de réception.


## Connexion MySQL + persistance JSON

- Base : `gestion_supermarche` ; serveur `127.0.0.1:3306` ; utilisateur applicatif MySQL `shop` ; mot de passe local demandé `123456`.
- Connexion utilisateur de l'application : `admin` / `admin123!` (mot de passe haché PBKDF2 dans le repository utilisateurs).
- Le démarrage teste la connexion MySQL et vérifie les 12 tables du dump SQL.
- Chaque `JsonFileStore<T>` écrit atomiquement son fichier dans `%LOCALAPPDATA%\SupermarketManagement\Data\Storage` et synchronise le même instantané JSON dans la table technique `application_snapshots` de la base. À la première exécution sur un dossier sans fichier JSON, il restaure l'instantané MySQL puis recrée le fichier local.
- Le dump SQL fourni contient des tables métier vides. Il faut l'importer dans `gestion_supermarche` avant le premier lancement. Le programme ajoute uniquement `application_snapshots`; il ne supprime aucune table métier.
- Les instantanés sont des sauvegardes de repositories, et non une migration automatique de chaque modèle vers les colonnes métier du dump. Les tables métier fournies sont vérifiées au démarrage ; la persistance applicative actuelle reste compatible avec l'architecture JSON/Repositories précédente.

### Démarrage

```powershell
dotnet restore
dotnet build
dotnet run
```

### Sécurité

Les identifiants demandés sont intégrés à la configuration locale pour cet exercice. Ne publiez pas ces identifiants dans GitHub ni en production. Utilisez ensuite des variables d'environnement et un mot de passe MySQL distinct.

## État de migration MySQL CRUD

Les produits, catégories, fournisseurs, commandes d'achat, lignes de commande et mouvements de stock utilisent directement MySQL. Les modules historiques Utilisateurs/Authentification, Ventes et Clients conservent leurs repositories JSON et ne sont pas encore migrés.
