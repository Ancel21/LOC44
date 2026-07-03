# Car Rental Platform 🚗

Plateforme moderne de location de voitures développée avec ASP.NET Core et React.

## 🎯 Fonctionnalités

### Pour les clients
- ✅ Inscription et connexion sécurisée
- 🚙 Parcourir le catalogue de véhicules
- 🔍 Recherche avancée par dates et critères
- 📅 Vérifier la disponibilité en temps réel
- 📝 Demande de réservation avec formulaire
- 👤 Suivi de ses réservations

### Pour l'administrateur
- ✅ Validation des demandes de réservation
- ❌ Rejet avec motif
- 💰 Enregistrement des paiements
- 📊 Export Excel mensuel automatique
- 📧 Notifications par email
- 🚗 Gestion du parc automobile

## 🛠️ Technologies

### Backend
- **ASP.NET Core 8** - Web API
- **Entity Framework Core** - ORM
- **PostgreSQL** - Base de données
- **JWT** - Authentification
- **EPPlus** - Export Excel
- **MailKit** - Envoi d'emails

### Frontend
- **React 18** - Framework UI
- **TypeScript** - Type safety
- **Tailwind CSS** - Styling
- **Vite** - Build tool
- **Zustand** - State management
- **Axios** - HTTP client

## 📦 Installation

### Prérequis
- .NET 8 SDK
- Node.js 18+
- PostgreSQL

### Backend

```bash
cd src/CarRental.API

# Configurer la base de données dans appsettings.json
# Modifier la ConnectionString et les paramètres Email

# Créer la base de données
dotnet ef migrations add InitialCreate --project ../CarRental.Infrastructure
dotnet ef database update --project ../CarRental.Infrastructure

# Lancer l'API
dotnet run
```

L'API sera disponible sur `http://localhost:5000`
Swagger UI: `http://localhost:5000/swagger`

### Frontend

```bash
cd client

# Installer les dépendances
npm install

# Lancer en développement
npm run dev
```

L'application sera disponible sur `http://localhost:3000`

## 🔧 Configuration

### Backend (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=CarRentalDB;Username=postgres;Password=votre_password"
  },
  "JwtSettings": {
    "SecretKey": "VotreCleSuperSecreteQuiDoitEtreTresLongue123456789!",
    "Issuer": "CarRentalAPI",
    "Audience": "CarRentalApp"
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": "587",
    "FromEmail": "votre-email@gmail.com",
    "Username": "votre-email@gmail.com",
    "Password": "mot-de-passe-app-gmail"
  },
  "AdminEmail": "admin@carlocation.com"
}
```

### Frontend (.env)

```env
VITE_API_URL=http://localhost:5000/api
```

## 📱 Utilisation

### Créer un compte administrateur

Après le premier lancement, vous pouvez créer un compte admin en modifiant directement dans la base de données :

```sql
UPDATE "Users" 
SET "Role" = 1 
WHERE "Email" = 'votre-email@example.com';
```

### Ajouter des voitures

En tant qu'admin, utilisez Swagger ou Postman pour ajouter des voitures via l'endpoint POST `/api/cars`.

Exemple de payload :
```json
{
  "brand": "Renault",
  "model": "Clio",
  "year": 2023,
  "color": "Blanc",
  "licensePlate": "AB-123-CD",
  "vin": "VF1RJ000123456789",
  "seats": 5,
  "transmission": "Manual",
  "fuelType": "Gasoline",
  "mileage": 15000,
  "dailyRate": 45.00,
  "depositAmount": 500.00,
  "description": "Citadine économique et confortable",
  "imageUrl": "https://example.com/clio.jpg",
  "features": ["Climatisation", "Bluetooth", "GPS"],
  "location": "Paris"
}
```

## 🚀 Déploiement

### Azure (Recommandé)

**Backend:**
1. Créer un Azure App Service
2. Créer une Azure SQL Database (ou PostgreSQL)
3. Configurer les variables d'environnement
4. Déployer via GitHub Actions ou Azure CLI

**Frontend:**
1. Build: `npm run build`
2. Déployer sur Azure Static Web Apps
3. Configurer l'URL de l'API

### Alternative: Docker

```bash
# Backend
cd src/CarRental.API
docker build -t car-rental-api .
docker run -p 5000:8080 car-rental-api

# Frontend
cd client
docker build -t car-rental-client .
docker run -p 3000:80 car-rental-client
```

## 📊 Export Excel

Les rapports mensuels contiennent :
- Liste détaillée des réservations
- Transactions avec paiements
- Statistiques du mois (revenus, cautions, etc.)

Accessible depuis le dashboard admin ou par API :
```
GET /api/reports/monthly/{year}/{month}
POST /api/reports/monthly/{year}/{month}/send-email
```

## 🔐 Sécurité

- Authentification JWT avec expiration
- Mots de passe hashés avec BCrypt
- Validation des données côté serveur et client
- Protection CORS configurée
- HTTPS en production

## 📄 License

MIT License - Libre d'utilisation pour votre business

## 🤝 Support

Pour toute question ou problème, créez une issue dans le repository.

---

**Bonne chance avec votre business de location de voitures ! 🚀**
 