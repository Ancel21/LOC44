# 🚗 Données de test pour votre plateforme

## Voitures à ajouter (exemples)

### Voiture 1 - Citadine économique
```json
{
  "brand": "Renault",
  "model": "Clio V",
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
  "description": "Citadine parfaite pour la ville. Économique et maniable.",
  "imageUrl": "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2",
  "features": ["Climatisation", "Bluetooth", "USB", "Vitres électriques"],
  "location": "Paris 15e"
}
```

### Voiture 2 - Berline confort
```json
{
  "brand": "Peugeot",
  "model": "308",
  "year": 2023,
  "color": "Gris Métallisé",
  "licensePlate": "EF-456-GH",
  "vin": "VF3LAYHZPJS234567",
  "seats": 5,
  "transmission": "Automatic",
  "fuelType": "Diesel",
  "mileage": 8000,
  "dailyRate": 55.00,
  "depositAmount": 600.00,
  "description": "Berline spacieuse et confortable, idéale pour les longs trajets.",
  "imageUrl": "https://images.unsplash.com/photo-1552519507-da3b142c6e3d",
  "features": ["GPS", "Climatisation auto", "Régulateur de vitesse", "Sièges chauffants", "Caméra de recul"],
  "location": "Paris 15e"
}
```

### Voiture 3 - SUV familial
```json
{
  "brand": "Dacia",
  "model": "Duster",
  "year": 2022,
  "color": "Noir",
  "licensePlate": "IJ-789-KL",
  "vin": "UU1HSJBH8JS345678",
  "seats": 5,
  "transmission": "Manual",
  "fuelType": "Diesel",
  "mileage": 25000,
  "dailyRate": 45.00,
  "depositAmount": 500.00,
  "description": "SUV robuste et spacieux. Parfait pour les familles et les escapades.",
  "imageUrl": "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b",
  "features": ["Grand coffre", "Climatisation", "Bluetooth", "Barres de toit"],
  "location": "Nantes"
}
```

### Voiture 4 - Monospace 7 places
```json
{
  "brand": "Citroën",
  "model": "Grand C4 SpaceTourer",
  "year": 2021,
  "color": "Bleu",
  "licensePlate": "MN-012-OP",
  "vin": "VF7UARHS5JS456789",
  "seats": 7,
  "transmission": "Automatic",
  "fuelType": "Diesel",
  "mileage": 35000,
  "dailyRate": 65.00,
  "depositAmount": 700.00,
  "description": "Monospace spacieux 7 places. Idéal pour les grandes familles.",
  "imageUrl": "https://images.unsplash.com/photo-1464219789935-c2d9d9aba644",
  "features": ["7 places", "GPS", "Climatisation tri-zone", "Portes électriques", "Nombreux rangements"],
  "location": "Lyon"
}
```

### Voiture 5 - Électrique
```json
{
  "brand": "Renault",
  "model": "Zoé",
  "year": 2023,
  "color": "Blanc Nacré",
  "licensePlate": "QR-345-ST",
  "vin": "VF1AG00E2JS567890",
  "seats": 5,
  "transmission": "Automatic",
  "fuelType": "Electric",
  "mileage": 5000,
  "dailyRate": 45.00,
  "depositAmount": 500.00,
  "description": "Véhicule 100% électrique. Économique et écologique. Autonomie 300km.",
  "imageUrl": "https://images.unsplash.com/photo-1593941707882-a5bba14938c7",
  "features": ["Électrique", "GPS", "Climatisation", "Câble de charge inclus", "Mode ECO"],
  "location": "Bordeaux"
}
```

### Voiture 6 - Utilitaire
```json
{
  "brand": "Peugeot",
  "model": "Partner",
  "year": 2022,
  "color": "Blanc",
  "licensePlate": "UV-678-WX",
  "vin": "VF3YBAHYP9S678901",
  "seats": 2,
  "transmission": "Manual",
  "fuelType": "Diesel",
  "mileage": 40000,
  "dailyRate": 50.00,
  "depositAmount": 500.00,
  "description": "Utilitaire pratique pour déménagements et transports. Volume 4.4m³.",
  "imageUrl": "https://images.unsplash.com/photo-1527786356703-4b100091cd2c",
  "features": ["Grand volume", "Hayon arrière", "Climatisation", "Bluetooth"],
  "location": "Marseille"
}
```

## Utilisateurs de test

### Client 1
```json
{
  "firstName": "Marie",
  "lastName": "Dupont",
  "email": "marie.dupont@example.com",
  "password": "Password123!",
  "phoneNumber": "+33612345678",
  "address": "15 Rue de la Paix",
  "city": "Paris",
  "postalCode": "75002",
  "country": "France"
}
```

### Client 2
```json
{
  "firstName": "Pierre",
  "lastName": "Martin",
  "email": "pierre.martin@example.com",
  "password": "Password123!",
  "phoneNumber": "+33623456789",
  "address": "42 Avenue des Champs",
  "city": "Lyon",
  "postalCode": "69000",
  "country": "France"
}
```

### Admin
```json
{
  "firstName": "Admin",
  "lastName": "Principal",
  "email": "admin@carlocation.com",
  "password": "Admin123!",
  "phoneNumber": "+33634567890",
  "address": "1 Rue du Business",
  "city": "Paris",
  "postalCode": "75001",
  "country": "France"
}
```
**Puis en SQL:** `UPDATE "Users" SET "Role" = 1 WHERE "Email" = 'admin@carlocation.com';`

## Script SQL pour insertion directe

```sql
-- Insérer un utilisateur admin directement
INSERT INTO "Users" (
    "Id", "FirstName", "LastName", "Email", 
    "PasswordHash", "PhoneNumber", "Role", 
    "IsActive", "IsEmailVerified", "CreatedAt"
)
VALUES (
    gen_random_uuid(),
    'Admin',
    'Principal',
    'admin@carlocation.com',
    '$2a$11$XqjYZj3L5k3xQC5GqV5YQeKvWf8x6xH5YqjYZj3L5k3xQC5GqV5YQ',  -- Password: Admin123!
    '+33634567890',
    1,  -- Admin role
    true,
    true,
    NOW()
);

-- Insérer une voiture de test
INSERT INTO "Cars" (
    "Id", "Brand", "Model", "Year", "Color",
    "LicensePlate", "VIN", "Seats", "Transmission",
    "FuelType", "Mileage", "DailyRate", "DepositAmount",
    "Description", "Features", "Status", "Location", "CreatedAt"
)
VALUES (
    gen_random_uuid(),
    'Renault',
    'Clio V',
    2023,
    'Blanc',
    'AB-123-CD',
    'VF1RJ000123456789',
    5,
    0,  -- Manual
    0,  -- Gasoline
    15000,
    35.00,
    400.00,
    'Citadine parfaite pour la ville',
    '["Climatisation","Bluetooth","USB"]',
    0,  -- Available
    'Paris 15e',
    NOW()
);
```

## Scénarios de test

### Scénario 1 : Réservation simple
1. Créer compte client (Marie)
2. Rechercher voiture pour dates futures
3. Réserver Renault Clio
4. Admin confirme
5. Client "paie"
6. Admin marque comme payé
7. Vérifier statut = Paid

### Scénario 2 : Rejet de réservation
1. Client (Pierre) réserve
2. Admin rejette avec raison "Permis expiré"
3. Vérifier email de rejet reçu
4. Vérifier statut = Rejected

### Scénario 3 : Recherche avancée
1. Rechercher voitures automatiques
2. Prix max 50€/jour
3. Dates : dans 1 semaine pour 3 jours
4. Vérifier résultats filtrés

### Scénario 4 : Export Excel
1. Créer plusieurs réservations
2. Admin télécharge rapport mensuel
3. Vérifier contenu Excel
4. Envoyer par email

### Scénario 5 : Disponibilité
1. Réserver voiture A pour dates X
2. Essayer de réserver même voiture pour dates chevauchantes
3. Vérifier erreur "non disponible"
4. Réserver pour dates après → OK

## Données pour images (URLs Unsplash gratuites)

```
Citadines:
- https://images.unsplash.com/photo-1549317661-bd32c8ce0db2
- https://images.unsplash.com/photo-1533473359331-0135ef1b58bf

Berlines:
- https://images.unsplash.com/photo-1552519507-da3b142c6e3d
- https://images.unsplash.com/photo-1605559424843-9e4c228bf1c2

SUV:
- https://images.unsplash.com/photo-1519641471654-76ce0107ad1b
- https://images.unsplash.com/photo-1566023579190-c5c58b0d4d35

Électriques:
- https://images.unsplash.com/photo-1593941707882-a5bba14938c7
- https://images.unsplash.com/photo-1617788138017-80ad40651399

Monospaces:
- https://images.unsplash.com/photo-1464219789935-c2d9d9aba644
- https://images.unsplash.com/photo-1449965408869-eaa3f722e40d

Utilitaires:
- https://images.unsplash.com/photo-1527786356703-4b100091cd2c
- https://images.unsplash.com/photo-1586687520338-91f9b66e2cc2
```

## Checklist tests manuels

### Authentification
- [ ] Inscription nouveau compte
- [ ] Connexion avec bon mot de passe
- [ ] Connexion avec mauvais mot de passe
- [ ] Déconnexion
- [ ] Token persiste après refresh page
- [ ] Accès route protégée sans login → redirect
- [ ] Accès admin en tant que customer → interdit

### Catalogue voitures
- [ ] Affichage liste complète
- [ ] Affichage détails voiture
- [ ] Images chargent correctement
- [ ] Prix affichés correctement
- [ ] Responsive mobile

### Recherche
- [ ] Recherche sans filtres
- [ ] Recherche par dates
- [ ] Recherche par transmission
- [ ] Recherche par prix max
- [ ] Combinaison de filtres
- [ ] Aucun résultat → message approprié

### Réservation
- [ ] Créer réservation
- [ ] Date début < date fin (validation)
- [ ] Calcul montant total correct
- [ ] Affichage caution
- [ ] Notes optionnelles
- [ ] Email notification envoyé

### Admin
- [ ] Liste demandes en attente
- [ ] Confirmer réservation
- [ ] Rejeter réservation avec raison
- [ ] Marquer comme payé
- [ ] Voir toutes les réservations
- [ ] Filtres par statut
- [ ] Télécharger Excel
- [ ] Email avec rapport

### Performance
- [ ] Temps chargement page < 2s
- [ ] API response < 100ms
- [ ] Pas d'erreurs console
- [ ] Pas de memory leaks

## Commandes utiles pour tester

```bash
# Backend - Voir les logs
cd src/CarRental.API
dotnet run

# Créer des données de test via API
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"firstName":"Test","lastName":"User","email":"test@test.com","password":"Test123!","phoneNumber":"+33600000000"}'

# Tester endpoint authentifié
curl -X GET http://localhost:5000/api/bookings/my-bookings \
  -H "Authorization: Bearer VOTRE_TOKEN"

# Vérifier la DB
psql -U postgres -d CarRentalDB
SELECT * FROM "Users";
SELECT * FROM "Cars";
SELECT * FROM "Bookings";

# Frontend - Build de production
cd client
npm run build
npm run preview  # Tester le build
```

---

**Utilisez ces données pour tester toutes les fonctionnalités ! 🧪**
