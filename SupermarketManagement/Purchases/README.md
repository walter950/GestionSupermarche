# Module 4 — Fournisseurs et achats

Ce dossier adapte le code du projet autonome `Module04_Fournisseurs_Achats_NET10.zip` au projet commun.

- Le modèle de fournisseur et de commande, les repositories, les services, les interfaces et les vues conservent le déroulement et les règles du module autonome.
- `ProductCatalogAdapter` lit le vrai catalogue du membre 2 ; saisir l'ID produit affiché.
- `ProductStockAdapter` appelle le `ProductService` commun pour créer une entrée de stock et un mouvement `Entry`.
- L'application complète conserve un seul `Program.cs` et un seul menu principal.

Lancement : depuis la racine de la solution, exécuter `dotnet run`.
