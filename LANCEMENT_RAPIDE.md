# 🚀 GUIDE DE LANCEMENT - PRÊT À L'EMPLOI !

## ✅ État actuel du projet

✅ **Projet compilé avec succès**
✅ **Base de données créée** (SQL Server LocalDB)
✅ **Migration appliquée** - Toutes les tables sont créées
✅ **Configuration mise à jour pour .NET 10**

## 🎯 LANCER L'APPLICATION MAINTENANT

### Option 1 : Lancement manuel (RECOMMANDÉ)

**Terminal 1 - Backend (API) :**
```powershell
cd src\CarRental.API
dotnet run
```

**Attendez de voir :**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5XXX
```

**Notez le port (ex: 5000, 5001, 5117, etc.)**

**Accédez à :**
- 🌐 Swagger UI : http://localhost:VOTRE_PORT/swagger
- 📡 API : http://localhost:VOTRE_PORT/api

---

**Terminal 2 - Frontend (React) :**
```powershell
cd client
npm install   # Première fois uniquement
npm run dev
```

**Accédez à :**
- 🎨 Application : http://localhost:3000

### Option 2 : Script automatique

**Windows :**
Double-cliquez sur `start.bat` à la racine du projet

### Option 3 : Visual Studio

1. Ouvrez `CarRentalPlatform.sln`
2. Projet de démarrage : `CarRental.API`
3. Appuyez sur F5 ou cliquez sur "Démarrer"

## 🧪 TESTER L'API IMMÉDIATEMENT

### Via Swagger (Interface web)

1. Ouvrez http://localhost:VOTRE_PORT/swagger
2. Testez l'endpoint **POST /api/auth/register**

**Body exemple :**
```json
{
  "firstName": "Test",
  "lastName": "User",
  "email": "test@example.com",
  "password": "Test123!",
  "phoneNumber": "+33600000000"
}
```

3. Cliquez sur "Execute"
4. ✅ Vous devriez recevoir un token JWT !

### Via PowerShell

```powershell
# Tester l'API
Invoke-RestMethod -Uri "http://localhost:5000/api/cars" -Method Get

# Créer un utilisateur
$body = @{
    firstName = "Admin"
    lastName = "Test"
    email = "admin@test.com"
    password = "Admin123!"
    phoneNumber = "+33612345678"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/auth/register" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

## 👤 CRÉER UN COMPTE ADMINISTRATEUR

### Méthode 1 : Via l'application

1. Ouvrez http://localhost:3000
2. Cliquez sur "S'inscrire"
3. Créez votre compte

### Méthode 2 : SQL Direct

```powershell
# Ouvrir SQL Server Management Studio ou utiliser la ligne de commande
sqlcmd -S "(localdb)\MSSQLLocalDB" -d CarRentalDB -Q "UPDATE Users SET Role = 1 WHERE Email = 'votre@email.com'"
```

### Méthode 3 : Via Visual Studio

1. Ouvrez "SQL Server Object Explorer"
2. Connectez-vous à `(localdb)\MSSQLLocalDB`
3. Base de données : `CarRentalDB`
4. Table : `Users`
5. Modifiez la colonne `Role` : 0 → 1 (Admin)

## 🚗 AJOUTER DES VOITURES DE TEST

### Via Swagger

1. Connectez-vous en tant qu'admin
2. Copiez le token reçu
3. Cliquez sur "Authorize" (🔒 en haut)
4. Entrez : `Bearer VOTRE_TOKEN`
5. Utilisez **POST /api/cars**

**Exemple de voiture :**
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
  "dailyRate": 35.00,
  "depositAmount": 400.00,
  "description": "Citadine économique et confortable",
  "imageUrl": "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2",
  "features": ["Climatisation", "Bluetooth", "USB"],
  "location": "Paris"
}
```

## 📊 VÉRIFIER LA BASE DE DONNÉES

### Via Visual Studio

1. Menu : View → SQL Server Object Explorer
2. Connectez à : `(localdb)\MSSQLLocalDB`
3. Bases de données → `CarRentalDB`
4. Tables → Voir les données

### Via ligne de commande

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d CarRentalDB -Q "SELECT * FROM Users"
sqlcmd -S "(localdb)\MSSQLLocalDB" -d CarRentalDB -Q "SELECT * FROM Cars"
```

## 🔍 DÉPANNAGE

### Port déjà utilisé

Si vous voyez "Address already in use" :
```powershell
# Trouver le processus
netstat -ano | findstr :5000

# Tuer le processus
taskkill /PID XXXX /F
```

### Base de données non accessible

```powershell
# Vérifier LocalDB
sqllocaldb info

# Démarrer LocalDB si nécessaire
sqllocaldb start MSSQLLocalDB
```

### Frontend ne se connecte pas

Modifiez `client/vite.config.ts` :
```typescript
server: {
  port: 3000,
  proxy: {
    '/api': {
      target: 'http://localhost:VOTRE_PORT_API',  // Changez ici
      changeOrigin: true
    }
  }
}
```

## 📱 ACCÈS AUX INTERFACES

Une fois tout lancé :

| Interface | URL | Description |
|-----------|-----|-------------|
| 🎨 **Application Web** | http://localhost:3000 | Interface utilisateur |
| 📚 **Swagger** | http://localhost:5XXX/swagger | Documentation API |
| 🔌 **API** | http://localhost:5XXX/api | Endpoints REST |

## ✅ CHECKLIST DE DÉMARRAGE

- [ ] Backend compilé (✅ FAIT)
- [ ] Base de données créée (✅ FAIT)
- [ ] Migration appliquée (✅ FAIT)
- [ ] API lancée (À faire)
- [ ] Frontend lancé (À faire)
- [ ] Compte créé
- [ ] Compte admin configuré
- [ ] Première voiture ajoutée
- [ ] Première réservation testée

## 🎉 PROCHAINES ÉTAPES

1. **Lancez l'API** : `cd src\CarRental.API && dotnet run`
2. **Lancez le Frontend** : `cd client && npm run dev`
3. **Ouvrez Swagger** : http://localhost:VOTRE_PORT/swagger
4. **Créez un compte admin**
5. **Ajoutez des voitures**
6. **Testez une réservation !**

---

## 🆘 BESOIN D'AIDE ?

**L'API ne démarre pas ?**
- Vérifiez les logs dans la console
- Vérifiez que LocalDB est démarré

**Le frontend ne se connecte pas ?**
- Vérifiez que l'API tourne
- Vérifiez le port dans vite.config.ts

**Erreur de base de données ?**
- Vérifiez la connexion string dans appsettings.json
- Relancez : `dotnet ef database update --project ..\CarRental.Infrastructure`

---

**VOTRE APPLICATION EST PRÊTE ! 🚀**

Bon développement ! 💪
