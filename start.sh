#!/bin/bash

echo "🚀 Démarrage de la plateforme de location de voitures..."

# Vérifier les prérequis
command -v dotnet >/dev/null 2>&1 || { echo "❌ .NET 8 SDK requis. Installez-le depuis https://dotnet.microsoft.com/download"; exit 1; }
command -v node >/dev/null 2>&1 || { echo "❌ Node.js requis. Installez-le depuis https://nodejs.org"; exit 1; }

# Backend
echo "📦 Installation des dépendances backend..."
cd src/CarRental.API
dotnet restore

echo "🗄️  Configuration de la base de données..."
dotnet ef database update --project ../CarRental.Infrastructure

echo "🔧 Démarrage de l'API..."
dotnet run &
API_PID=$!

# Frontend
echo "📦 Installation des dépendances frontend..."
cd ../../client
npm install

echo "🎨 Démarrage de l'application React..."
npm run dev &
CLIENT_PID=$!

echo "✅ Application lancée !"
echo "📡 API: http://localhost:5000"
echo "🌐 Frontend: http://localhost:3000"
echo "📚 Swagger: http://localhost:5000/swagger"
echo ""
echo "Appuyez sur Ctrl+C pour arrêter..."

# Attendre et nettoyer
trap "kill $API_PID $CLIENT_PID" EXIT
wait
