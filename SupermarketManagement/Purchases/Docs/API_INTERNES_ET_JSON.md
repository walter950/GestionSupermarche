# Module 4 intégré — six API internes et persistance

Les six contrats du module autonome sont `IProductCatalog`, `IStockService`, `ISupplierRepository`, `IPurchaseOrderRepository`, `ISupplierService`, `IPurchaseService`. Dans le projet intégré, les contrats équivalents sont répartis entre `Purchases/Interfaces`, `Purchases/Repositories/Interfaces` et `Purchases/Services/Interfaces`. Les adaptateurs `ProductCatalogAdapter` et `ProductStockAdapter` utilisent le `ProductService` partagé du membre 2 : il n'existe donc pas de catalogue ni de stock parallèle.

Les données du membre 2 et du membre 4 sont conservées dans `Data/Storage/` sous `AppContext.BaseDirectory` : `products-shared.json`, `categories.json`, `stock-movements-shared.json`, `suppliers.json`, `purchase-orders.json`. Les dépôts rechargent les fichiers dans leurs constructeurs puis sauvegardent chaque mutation.

## Test manuel de réception
1. Démarrer l'application et créer/choisir un fournisseur.
2. Créer une commande de 10 unités du produit ID 1.
3. Vérifier que le stock n'a pas changé à la création de commande.
4. Réceptionner 4 unités : le stock augmente de 4 et la commande passe à `PartiellementRecue`.
5. Fermer l'application et la relancer : fournisseur, commande, réception et stock restent présents.
6. Réceptionner les 6 restantes : la commande passe à `Recue`; le stock cumule exactement +10.
7. Essayer de réceptionner encore 1 unité : l'opération doit être refusée.

La sauvegarde JSON n'est pas une base de données multi-utilisateur. Pour une utilisation concurrente ou en réseau, migrer les repositories vers MySQL/ADO.NET.
