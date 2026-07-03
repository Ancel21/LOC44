# 🐳 Guide Docker

## Démarrage rapide avec Docker

### Option 1 : Docker Compose (Recommandé)

Tout l'environnement en une commande !

```bash
# Construire et lancer
docker-compose up --build

# En arrière-plan
docker-compose up -d

# Arrêter
docker-compose down
```

**Accès:**
- Frontend: http://localhost:3000
- API: http://localhost:5000
- PostgreSQL: localhost:5432

### Option 2 : Docker manuel

**1. PostgreSQL**
```bash
docker run --name postgres-carrental \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=CarRentalDB \
  -p 5432:5432 \
  -d postgres:15-alpine
```

**2. Backend**
```bash
# Construire
docker build -f Dockerfile.backend -t carrental-api .

# Lancer
docker run -d \
  --name carrental-api \
  -p 5000:80 \
  -e ConnectionStrings__DefaultConnection="Host=host.docker.internal;Database=CarRentalDB;Username=postgres;Password=postgres" \
  carrental-api
```

**3. Frontend**
```bash
# Construire
docker build -f Dockerfile.frontend -t carrental-frontend .

# Lancer
docker run -d \
  --name carrental-frontend \
  -p 3000:80 \
  carrental-frontend
```

## Commandes utiles

```bash
# Voir les logs
docker-compose logs -f

# Logs d'un service spécifique
docker-compose logs -f backend

# Redémarrer un service
docker-compose restart backend

# Accéder au shell du conteneur
docker exec -it carrental-api bash
docker exec -it postgres-carrental psql -U postgres

# Nettoyer tout
docker-compose down -v  # Attention: supprime les volumes !

# Reconstruire après changements
docker-compose up --build
```

## Variables d'environnement

Créer `.env` à la racine :

```env
# Database
POSTGRES_DB=CarRentalDB
POSTGRES_USER=postgres
POSTGRES_PASSWORD=your_secure_password

# Backend
ASPNETCORE_ENVIRONMENT=Production
JWT_SECRET_KEY=your_super_secret_key_here_make_it_long
SMTP_SERVER=smtp.gmail.com
SMTP_PORT=587
SMTP_USERNAME=your-email@gmail.com
SMTP_PASSWORD=your-app-password
ADMIN_EMAIL=admin@carlocation.com
```

Puis modifier docker-compose.yml :
```yaml
services:
  backend:
    env_file:
      - .env
```

## Production

### Docker Hub

```bash
# Tag
docker tag carrental-api your-username/carrental-api:latest
docker tag carrental-frontend your-username/carrental-frontend:latest

# Push
docker push your-username/carrental-api:latest
docker push your-username/carrental-frontend:latest
```

### Déployer sur serveur

```bash
# Sur le serveur
docker pull your-username/carrental-api:latest
docker pull your-username/carrental-frontend:latest

docker-compose up -d
```

## Optimisation images

### Réduire la taille

**Backend** (actuellement ~200MB)
- Utiliser Alpine Linux ✅
- Multi-stage build ✅

**Frontend** (actuellement ~25MB)
- Nginx Alpine ✅
- Build optimisé ✅

### Volumes persistants

```yaml
volumes:
  postgres_data:      # Données DB
  api_logs:          # Logs API
  uploads:           # Photos voitures
```

## Monitoring

Ajouter à docker-compose.yml :

```yaml
  # Monitoring
  adminer:
    image: adminer
    ports:
      - 8080:8080
    depends_on:
      - postgres
    networks:
      - carrental-network
```

Accès DB via interface web: http://localhost:8080

## Troubleshooting

**Erreur de connexion DB:**
```bash
# Vérifier que postgres est prêt
docker-compose logs postgres

# Attendre que postgres soit prêt
docker-compose up backend  # Relancer après postgres
```

**Port déjà utilisé:**
```bash
# Changer les ports dans docker-compose.yml
ports:
  - "3001:80"  # Au lieu de 3000
```

**Rebuild après changements:**
```bash
docker-compose build --no-cache backend
docker-compose up -d
```

## Kubernetes (Avancé)

Si vous voulez passer à K8s plus tard :

```yaml
# deployment.yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: carrental-api
spec:
  replicas: 3
  selector:
    matchLabels:
      app: carrental-api
  template:
    metadata:
      labels:
        app: carrental-api
    spec:
      containers:
      - name: api
        image: your-username/carrental-api:latest
        ports:
        - containerPort: 80
        env:
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: db-secret
              key: connection-string
```

---

**Docker = Déploiement simplifié ! 🐳**
