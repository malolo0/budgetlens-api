# BudgetTracker API

API REST de suivi de dépenses/budget — .NET 8, Entity Framework Core, authentification JWT.

## Fonctionnalités

- Inscription / connexion avec JWT (mots de passe hashés avec BCrypt)
- CRUD des catégories (propres à chaque utilisateur)
- CRUD des transactions (montant, date, description, catégorie)
- Filtres (date, catégorie, montant min/max)
- Résumé par catégorie
- Résumé mensuel (revenus vs dépenses, net)
- Swagger avec support du bouton "Authorize" pour tester avec un token JWT

## Prérequis

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local, LocalDB, ou Docker) — ou adapte `Program.cs` et le `.csproj` pour PostgreSQL/SQLite si tu préfères

## Installation

```bash
# Se placer dans le dossier du projet
cd BudgetTracker.Api

# Restaurer les packages
dotnet restore

# Installer l'outil EF Core (une seule fois, globalement)
dotnet tool install --global dotnet-ef

# Créer la première migration
dotnet ef migrations add InitialCreate

# Appliquer la migration (crée la base de données)
dotnet ef database update

# Lancer l'API
dotnet run
```

Swagger sera disponible sur `https://localhost:xxxx/swagger` (le port exact s'affiche au démarrage).

## Configuration

Avant de lancer en local, modifie `appsettings.json` :
- `ConnectionStrings:DefaultConnection` — ta chaîne de connexion SQL Server
- `Jwt:Key` — remplace par une vraie clé secrète longue et aléatoire (ne jamais commit une vraie clé sur GitHub — utilise `dotnet user-secrets` ou une variable d'environnement en prod)

## Tester l'API

1. `POST /api/auth/register` avec `{ "email": "test@test.com", "password": "MotDePasse123!" }`
2. Copier le `token` reçu
3. Dans Swagger, cliquer "Authorize" et entrer `Bearer <ton_token>`
4. Créer une catégorie via `POST /api/categories`
5. Créer une transaction via `POST /api/transactions` avec le `categoryId` obtenu

## Convention des montants

- Montant positif = revenu
- Montant négatif = dépense

Ça simplifie les calculs de résumé (net = somme directe).

## Prochaines étapes suggérées

- Pagination sur `GET /api/transactions`
- Tests unitaires (xUnit) sur la logique de résumé
- Déploiement sur Render/Railway/Azure App Service (gratuit)
- Front-end (React ou Blazor) qui consomme cette API
