# Préparation MySQL

1. Démarrer MySQL (WampServer doit être vert).
2. Ouvrir phpMyAdmin.
3. Exécuter `01_preparer_mysql.sql` avec un compte administrateur MySQL.
4. Sélectionner la base `gestion_supermarche`.
5. Importer le fichier `gestion_supermarche.sql` fourni par l'utilisateur. Attention : le dump contient des `DROP TABLE IF EXISTS`; faites une sauvegarde avant de le réimporter dans une base qui contient déjà des données.
6. Vérifier que les 12 tables métier sont visibles.
7. Lancer le projet. Il créera automatiquement `application_snapshots`.

L'export JSON fourni avec le projet contient des collections vides : il n'ajoute donc aucune ligne métier.
