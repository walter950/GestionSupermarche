# Publier SupermarketManagement sur GitHub

## 1. Créer le dépôt distant
1. Se connecter sur https://github.com.
2. Cliquer sur **New repository**.
3. Nommer le dépôt `SupermarketManagement`.
4. Choisir Public ou Private selon les consignes de l'équipe.
5. Pour un premier envoi depuis un dossier déjà préparé, ne pas initialiser le dépôt distant avec un README, une licence ou un `.gitignore`.
6. Cliquer sur **Create repository**.

## 2. Envoyer la version initiale
Ouvrir le dossier qui contient `SupermarketManagement.sln` dans VS Code, puis exécuter :

```powershell
git init
git add .
git commit -m "Initialisation du projet SupermarketManagement .NET 10"
git branch -M main
git remote add origin https://github.com/VOTRE-PSEUDO/SupermarketManagement.git
git push -u origin main
```

Remplacer `VOTRE-PSEUDO` par le nom du compte GitHub réel.

Si Git demande une identité, la configurer une fois :

```powershell
git config --global user.name "Votre Nom"
git config --global user.email "votre-adresse@example.com"
```

## 3. Créer la branche d'intégration

```powershell
git switch -c develop
git push -u origin develop
```

`main` contient la version stable ; `develop` reçoit les fonctionnalités après vérification.

## 4. Une branche par membre
Chaque membre clone le dépôt puis crée sa branche à partir de `develop`.

```powershell
git clone https://github.com/VOTRE-PSEUDO/SupermarketManagement.git
cd SupermarketManagement
git switch develop
git pull origin develop
```

Branches proposées :

| Membre | Branche |
|---|---|
| 1 | `feature/core-users` |
| 2 | `feature/products-stock` |
| 3 | `feature/sales-pos` |
| 4 | `feature/purchases-suppliers` |
| 5 | `feature/customers-reports` |

Exemple pour le membre 4 :

```powershell
git switch -c feature/purchases-suppliers
```

Après son travail :

```powershell
git add .
git commit -m "Adaptation du module fournisseurs et achats"
git push -u origin feature/purchases-suppliers
```

## 5. Pull Request et intégration
1. Sur GitHub, ouvrir une Pull Request de `feature/purchases-suppliers` vers `develop`.
2. Faire relire les changements par un autre membre.
3. Vérifier que `dotnet restore` et `dotnet build` fonctionnent après fusion.
4. Fusionner dans `develop` seulement après validation.
5. Lorsque l'ensemble de l'application est testé, fusionner `develop` dans `main`.

## 6. Mettre à jour sa branche avant de travailler

```powershell
git switch develop
git pull origin develop
git switch feature/ma-branche
 git merge develop
```

Ne pas travailler directement sur `main`. Éviter que plusieurs membres modifient simultanément `Program.cs`, les mêmes modèles partagés ou les contrats de service ; convenir des changements d'interfaces avec le membre 1 avant de les fusionner.
