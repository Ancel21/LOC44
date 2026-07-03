# 🚀 GUIDE DE DÉMARRAGE RAPIDE

## ✅ Étapes d'installation

### 1. Prérequis

Installez les outils suivants :
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [PostgreSQL](https://www.postgresql.org/download/) ou utilisez Docker

### 2. Configuration de la base de données

**Option A : PostgreSQL local**
```bash
# Créer la base de données
createdb CarRentalDB
```

**Option B : Docker PostgreSQL**
```bash
docker run --name postgres-carrental -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=CarRentalDB -p 5432:5432 -d postgres
```

### 3. Configuration du Backend

Modifiez `src/CarRental.API/appsettings.json` :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=CarRentalDB;Username=postgres;Password=VOTRE_MOT_DE_PASSE"
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": "587",
    "FromEmail": "votre-email@gmail.com",
    "Username": "votre-email@gmail.com",
    "Password": "votre-mot-de-passe-app"
  },
  "AdminEmail": "admin@votresite.com"
}
```

**Pour Gmail:**
1. Activez la vérification en 2 étapes
2. Créez un "Mot de passe d'application" : https://myaccount.google.com/apppasswords
3. Utilisez ce mot de passe dans `EmailSettings.Password`

### 4. Initialiser la base de données

```bash
cd src/CarRental.API
dotnet ef migrations add InitialCreate --project ../CarRental.Infrastructure
dotnet ef database update --project ../CarRental.Infrastructure
```

### 5. Lancer l'application

**Option A : Script automatique (Recommandé)**

Windows :
```bash
start.bat
```

Linux/Mac :
```bash
chmod +x start.sh
./start.sh
```

**Option B : Manuel**

Terminal 1 (Backend) :
```bash
cd src/CarRental.API
dotnet run
```

Terminal 2 (Frontend) :
```bash
cd client
npm install
npm run dev
```

### 6. Accéder à l'application

- 🌐 **Frontend**: http://localhost:3000
- 📡 **API**: http://localhost:5000
- 📚 **Swagger**: http://localhost:5000/swagger

### 7. Créer un compte administrateur

**Méthode 1 : Via Swagger**
1. Allez sur http://localhost:5000/swagger
2. Créez un compte via POST `/api/auth/register`
3. Connectez-vous à PostgreSQL :
```sql
UPDATE "Users" 
SET "Role" = 1 
WHERE "Email" = 'votre-email@example.com';
```

**Méthode 2 : Via SQL direct**
```sql
INSERT INTO "Users" (
    "Id", "FirstName", "LastName", "Email", "PasswordHash", 
    "PhoneNumber", "Role", "IsActive", "IsEmailVerified", "CreatedAt"
)
VALUES (
    gen_random_uuid(),
    'Admin',
    'Principal',
    'admin@example.com',
    '$2a$11$abcdefghijklmnopqrstuvwxyz1234567890',  -- Mot de passe hashé
    '+33612345678',
    1,  -- 1 = Admin, 0 = Customer
    true,
    true,
    NOW()
);
```

### 8. Ajouter des voitures de test

Via Swagger (nécessite authentification admin) :
```json
{
  "brand": "Peugeot",
  "model": "308",
  "year": 2023,
  "color": "Gris",
  "licensePlate": "AB-123-CD",
  "vin": "VF3LAYHZPJS123456",
  "seats": 5,
  "transmission": "Automatic",
  "fuelType": "Diesel",
  "mileage": 5000,
  "dailyRate": 55.00,
  "depositAmount": 600.00,
  "description": "Berline confortable et économique",
  "imageUrl": "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2",
  "features": ["Climatisation", "GPS", "Bluetooth", "Régulateur de vitesse"],
  "location": "Paris"
}
```

## 🎯 Workflow utilisateur

### Client (Customer)
1. **Inscription** → Créer un compte
2. **Parcourir** → Voir les voitures disponibles
3. **Rechercher** → Filtrer par dates et critères
4. **Réserver** → Demander une réservation
5. **Attendre** → La demande est analysée par l'admin
6. **Payer** → Si confirmée, procéder au paiement
7. **Récupérer** → Récupérer le véhicule avec caution

### Administrateur (Admin)
1. **Dashboard** → Voir toutes les demandes
2. **Vérifier** → Analyser la demande
3. **Décider** → Confirmer ou rejeter
4. **Paiement** → Enregistrer le paiement reçu
5. **Rapport** → Télécharger l'export Excel mensuel

## 📊 Fonctionnalités implémentées

✅ **Authentification sécurisée** (JWT)
✅ **Gestion des utilisateurs**
✅ **Catalogue de voitures**
✅ **Recherche avancée avec filtres**
✅ **Vérification disponibilité en temps réel**
✅ **Système de réservation avec validation**
✅ **Workflow de confirmation admin**
✅ **Historique des réservations**
✅ **Export Excel mensuel automatique**
✅ **Envoi d'emails de notification**
✅ **Interface responsive (mobile-friendly)**
✅ **Dashboard administrateur**

## 🔧 Commandes utiles

```bash
# Backend
dotnet build                  # Compiler
dotnet run                    # Lancer
dotnet test                   # Tests (si implémentés)
dotnet ef migrations add XXX  # Créer migration
dotnet ef database update     # Appliquer migrations

# Frontend
npm install                   # Installer dépendances
npm run dev                   # Mode développement
npm run build                 # Build production
npm run preview               # Prévisualiser build

# Base de données
psql -U postgres              # Connexion PostgreSQL
\c CarRentalDB               # Sélectionner la DB
\dt                          # Lister les tables
```

## 🚀 Déploiement en production

### Backend (Azure App Service)
```bash
# Publier
dotnet publish -c Release -o ./publish

# Déployer sur Azure
az webapp up --name votre-app-name --resource-group votre-rg
```

### Frontend (Azure Static Web Apps)
```bash
cd client
npm run build

# Le dossier dist/ peut être déployé sur Azure Static Web Apps
```

### Variables d'environnement production
```
ConnectionStrings__DefaultConnection=votre_connection_string_production
JwtSettings__SecretKey=votre_clé_secrète_production_très_longue
EmailSettings__Password=votre_password_email
```

## 📝 Idées pour le paiement avant entreprise

1. **Stripe Express** - Compte personnel temporaire
2. **PayPal** - Facile à configurer
3. **Virement manuel** - IBAN avec référence unique
4. **Cash** - Paiement en personne
5. **Lydia/Sumup** - Solutions mobiles

## 🆘 Résolution de problèmes

**Erreur de connexion DB :**
```bash
# Vérifier que PostgreSQL est lancé
sudo systemctl status postgresql  # Linux
# ou
Get-Service postgresql*           # Windows
```

**Port déjà utilisé :**
```bash
# Changer le port dans appsettings.json ou vite.config.ts
```

**CORS Error :**
- Vérifiez que l'API est bien lancée
- Vérifiez la configuration CORS dans Program.cs

## 📚 Ressources

- [Documentation ASP.NET Core](https://docs.microsoft.com/aspnet/core)
- [Documentation React](https://react.dev)
- [Tailwind CSS](https://tailwindcss.com/docs)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)

---

**Félicitations ! Votre plateforme est prête à démarrer ! 🎉**

Pour toute question : créez une issue ou contactez le support.
