# Persistance — Projet complet

Les fournisseurs, commandes d'achat et lignes de commande sont lus et écrits directement dans les tables métier MySQL. Les insertions et modifications des commandes et de leurs lignes sont transactionnelles. Le Module 4 utilise le catalogue et le stock de la base partagée `gestion_supermarche`. Dans le projet complet, les produits, catégories, fournisseurs, mouvements de stock et achats utilisent les tables MySQL.

Important : certains modules historiques du projet complet (authentification/utilisateurs, ventes et clients) utilisent encore leurs repositories JSON. Ils ne sont pas encore migrés en CRUD SQL dans cette livraison. Les fichiers JSON de ces modules ne sont pas une source de vérité MySQL.

La base doit contenir les tables issues de `Database/gestion_supermarche.sql`. Le compte applicatif doit avoir les droits SELECT, INSERT, UPDATE et DELETE sur les tables métier concernées. Aucun code de démarrage ne crée automatiquement de table technique.
