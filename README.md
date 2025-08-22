# Application Météo

Cette application est un projet fullstack qui permet aux utilisateurs de consulter la météo pour différentes villes. Elle se compose d'un backend développé avec .NET 8 et d'un frontend créé avec Angular.

## Structure du Projet

- `application_météo_backend/` : API REST développée avec .NET 8
- `weatherapp-client_frontend/` : Application cliente développée avec Angular

## Backend (.NET)

### Technologies Utilisées

- .NET 8.0
- ASP.NET Core Web API
- MongoDB
- JWT pour l'authentification
- BCrypt pour le hachage des mots de passe

### Fonctionnalités

- API RESTful
- Authentification et autorisation des utilisateurs
- Gestion des utilisateurs (inscription, connexion)
- Intégration avec une API météo externe
- Stockage des données utilisateurs dans MongoDB

### Configuration Requise

- .NET SDK 8.0 ou supérieur
- MongoDB

### Installation et Démarrage (Backend)

1. Cloner le repository
2. Naviguer vers le dossier du backend :
```bash
cd application_météo_backend
```
3. Restaurer les packages :
```bash
dotnet restore
```
4. Lancer l'application :
```bash
dotnet run
```

L'API sera accessible à l'adresse `https://localhost:5001` ou `http://localhost:5000`

## Frontend (Angular)

### Technologies Utilisées

- Angular 17
- TypeScript
- Tailwind CSS
- Angular CLI

### Fonctionnalités

- Interface utilisateur responsive
- Authentification utilisateur
- Recherche de météo par ville
- Affichage des conditions météorologiques actuelles
- Historique des recherches
- Gestion du profil utilisateur

### Configuration Requise

- Node.js (version LTS recommandée)
- Angular CLI

### Installation et Démarrage (Frontend)

1. Naviguer vers le dossier du frontend :
```bash
cd weatherapp-client_frontend
```
2. Installer les dépendances :
```bash
npm install
```
3. Lancer l'application :
```bash
ng serve
```

L'application sera accessible à l'adresse `http://localhost:4200`

## Fonctionnalités Principales

- Recherche de la météo par ville
- Affichage des conditions météorologiques actuelles
- Authentification des utilisateurs
- Historique des recherches personnalisé
- Gestion du profil utilisateur

## Sécurité

- Authentification basée sur les JWT
- Hachage sécurisé des mots de passe avec BCrypt
- Interception des requêtes HTTP pour l'ajout automatique des tokens
- Protection des routes avec des guards Angular

## Documentation API

L'API backend est documentée avec Swagger et accessible à l'adresse :
`https://localhost:5001/swagger`


