@echo off
echo 🚀 Démarrage de la plateforme de location de voitures...

echo 📦 Installation des dépendances backend...
cd src\CarRental.API
call dotnet restore

echo 🗄️  Configuration de la base de données...
call dotnet ef database update --project ..\CarRental.Infrastructure

echo 🔧 Démarrage de l'API...
start "CarRental API" dotnet run

echo 📦 Installation des dépendances frontend...
cd ..\..\client
call npm install

echo 🎨 Démarrage de l'application React...
start "CarRental Frontend" npm run dev

echo ✅ Application lancée !
echo 📡 API: http://localhost:5000
echo 🌐 Frontend: http://localhost:3000
echo 📚 Swagger: http://localhost:5000/swagger

pause
