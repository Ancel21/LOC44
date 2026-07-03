# 🔄 GUIDE GIT - Push vers GitHub

## 📋 Étape 1 : Installer Git (si nécessaire)

### Télécharger Git
1. Allez sur : https://git-scm.com/download/win
2. Téléchargez la version 64-bit
3. Installez avec les options par défaut
4. Redémarrez PowerShell/Terminal

### Vérifier l'installation
```powershell
git --version
```

## 🔧 Étape 2 : Configuration initiale Git

```powershell
# Configurer votre nom
git config --global user.name "Votre Nom"

# Configurer votre email
git config --global user.email "votre.email@example.com"

# Vérifier la configuration
git config --list
```

## 📦 Étape 3 : Initialiser le dépôt local

```powershell
# Vous êtes déjà dans le dossier du projet
# Si non, allez-y :
# cd C:\Users\ancel.nkamngang\source\repos\Loc'auto44

# Initialiser Git
git init

# Vérifier le .gitignore (déjà créé ✅)
cat .gitignore
```

## 📝 Étape 4 : Premier commit

```powershell
# Ajouter tous les fichiers
git add .

# Créer le commit initial
git commit -m "Initial commit - Plateforme de location de voitures complète"
```

## 🌐 Étape 5 : Créer un dépôt GitHub

### Via le navigateur web

1. Allez sur https://github.com
2. Connectez-vous (ou créez un compte)
3. Cliquez sur le bouton **"+"** → **"New repository"**
4. Remplissez :
   - **Repository name** : `plateforme-location-voitures` (ou votre nom)
   - **Description** : `Plateforme moderne de location de voitures - .NET 10 + React`
   - **Public** ou **Private** (selon votre préférence)
   - ⚠️ **NE PAS cocher** "Initialize with README" (on a déjà des fichiers)
5. Cliquez sur **"Create repository"**

### GitHub vous donnera des commandes

Vous verrez quelque chose comme :
```
https://github.com/VOTRE_USERNAME/plateforme-location-voitures.git
```

## 🚀 Étape 6 : Lier et pousser vers GitHub

```powershell
# Ajouter le dépôt distant (remplacez par VOTRE URL)
git remote add origin https://github.com/VOTRE_USERNAME/plateforme-location-voitures.git

# Renommer la branche principale en 'main' (standard GitHub)
git branch -M main

# Pousser le code
git push -u origin main
```

### Si demande d'authentification

**Option 1 : Personal Access Token (Recommandé)**

1. GitHub → Settings → Developer settings → Personal access tokens → Tokens (classic)
2. Generate new token (classic)
3. Sélectionnez : `repo` (tous les droits)
4. Générez et copiez le token
5. Lors du push, utilisez :
   - Username : votre_username_github
   - Password : COLLEZ_LE_TOKEN (pas votre mot de passe)

**Option 2 : GitHub Desktop**

1. Téléchargez GitHub Desktop : https://desktop.github.com
2. Connectez-vous avec votre compte
3. File → Add Local Repository
4. Sélectionnez le dossier du projet
5. Publish repository

## 📋 Fichiers qui seront poussés

✅ **Code source** (70+ fichiers)
- Backend (.NET 10) - 30 fichiers
- Frontend (React) - 20 fichiers
- Documentation - 15+ fichiers
- Configuration - 10 fichiers

❌ **Fichiers ignorés** (.gitignore)
- `bin/`, `obj/` (fichiers compilés)
- `node_modules/` (dépendances npm)
- `.vs/`, `.vscode/` (config IDE)
- `*.user`, `*.suo` (fichiers personnels)
- Base de données locale

## 🔐 IMPORTANT : Sécurité

### Avant de pousser, vérifiez :

```powershell
# Vérifier qu'aucun secret n'est committé
git grep -i "password" -- "*.json" "*.cs"
git grep -i "secret" -- "*.json" "*.cs"
```

### Protéger les secrets

**Fichier `src/CarRental.API/appsettings.json` :**

Le fichier actuel contient des exemples. C'est OK ! 

Mais créez aussi un `appsettings.Development.json` pour vos vrais secrets :

```json
{
  "EmailSettings": {
    "Username": "VOTRE_VRAI_EMAIL",
    "Password": "VOTRE_VRAI_PASSWORD"
  }
}
```

Puis ajoutez-le au .gitignore :
```powershell
echo "appsettings.Development.json" >> .gitignore
```

## 📊 Structure du README GitHub

Votre README.md est déjà parfait ! Il contient :
- ✅ Description du projet
- ✅ Technologies utilisées
- ✅ Instructions d'installation
- ✅ Screenshots (à ajouter plus tard)

### Améliorations optionnelles

Ajoutez des badges en haut du README :

```markdown
# Plateforme de Location de Voitures 🚗

![.NET](https://img.shields.io/badge/.NET-10.0-purple)
![React](https://img.shields.io/badge/React-18-blue)
![License](https://img.shields.io/badge/license-MIT-green)

[Description existante...]
```

## 🔄 Workflow Git quotidien

### Après des modifications

```powershell
# Voir ce qui a changé
git status

# Ajouter les modifications
git add .

# Commiter
git commit -m "Description des changements"

# Pousser vers GitHub
git push
```

### Branches pour nouvelles fonctionnalités

```powershell
# Créer une nouvelle branche
git checkout -b feature/nom-fonctionnalite

# Travailler sur la branche
git add .
git commit -m "Ajout de la fonctionnalité X"

# Pousser la branche
git push -u origin feature/nom-fonctionnalite

# Créer une Pull Request sur GitHub
# Puis fusionner dans main
```

## 📁 Fichiers à vérifier avant push

```powershell
# Vérifier la taille du repo
git count-objects -vH

# Voir la liste des fichiers à commiter
git ls-files

# Taille totale (sans node_modules et bin)
# Devrait être < 5 MB
```

## ⚡ COMMANDES RAPIDES - Copier-Coller

```powershell
# 1. Configuration
git config --global user.name "Votre Nom"
git config --global user.email "votre@email.com"

# 2. Initialiser
git init

# 3. Premier commit
git add .
git commit -m "🚀 Initial commit - Plateforme de location complète (Backend .NET 10 + Frontend React)"

# 4. Lier à GitHub (remplacez l'URL)
git remote add origin https://github.com/VOTRE_USERNAME/VOTRE_REPO.git

# 5. Push
git branch -M main
git push -u origin main
```

## 🎯 Après le push

### Vérifier sur GitHub

1. Allez sur votre dépôt
2. Vérifiez que tous les fichiers sont là
3. Le README s'affiche automatiquement
4. Explorez les dossiers

### Ajouter des tags/releases

```powershell
# Créer une release v1.0.0
git tag -a v1.0.0 -m "Version 1.0.0 - MVP complet"
git push origin v1.0.0
```

### GitHub Actions (CI/CD) - Optionnel

Créez `.github/workflows/dotnet.yml` :

```yaml
name: .NET Build

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
    - uses: actions/checkout@v3
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 10.0.x
    - name: Restore dependencies
      run: dotnet restore
    - name: Build
      run: dotnet build --no-restore
```

## 📝 .gitignore déjà configuré

Votre `.gitignore` inclut déjà :
- ✅ Fichiers compilés (.NET)
- ✅ Node modules
- ✅ Fichiers IDE
- ✅ Base de données locale
- ✅ Logs

Parfait ! ✅

## 🔒 Sécurité - Checklist finale

Avant le push, vérifiez :

- [ ] Pas de mots de passe en clair dans les fichiers
- [ ] `appsettings.json` contient des exemples seulement
- [ ] `.gitignore` est correct
- [ ] Pas de tokens/clés API commitées
- [ ] Pas de fichiers de base de données

## 🎉 Résultat final

Une fois poussé, vous aurez :

- 📦 Repository GitHub avec tout le code
- 📚 Documentation complète visible
- 🌟 README.md professionnel
- 🔄 Historique Git propre
- 🚀 Prêt à partager ou déployer

---

## 🆘 Problèmes courants

**"git n'est pas reconnu"**
→ Installez Git : https://git-scm.com/download/win

**"Permission denied"**
→ Utilisez un Personal Access Token au lieu du mot de passe

**"Repository too large"**
→ Vérifiez que `node_modules/` et `bin/` sont ignorés

**"Merge conflict"**
→ C'est le premier commit, pas de conflit possible

---

## ✅ Commandes à exécuter MAINTENANT

```powershell
# 1. Installer Git si nécessaire
# https://git-scm.com/download/win

# 2. Redémarrez PowerShell, puis :
cd C:\Users\ancel.nkamngang\source\repos\Loc'auto44

git config --global user.name "Votre Nom"
git config --global user.email "votre@email.com"

git init
git add .
git commit -m "🚀 Initial commit - Plateforme location de voitures (Backend .NET 10 + React)"

# 3. Créez le repo sur GitHub, puis :
# git remote add origin https://github.com/VOTRE_USERNAME/VOTRE_REPO.git
# git branch -M main
# git push -u origin main
```

**Prêt à pousser ! 🚀**
