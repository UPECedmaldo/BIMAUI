# BIMAUI

Application . NET MAUI pour la gestion et la consultation de la Bible avec une API backend ASP.NET Core. 

## 📋 Description

BIMAUI est une solution complète comprenant :
- **Application mobile/desktop** (. NET MAUI) - Interface utilisateur pour parcourir et consulter la Bible
- **API REST** (ASP.NET Core) - Backend pour gérer les données bibliques

## 🏗️ Architecture du projet

Le projet est structuré en deux parties principales :

### BIMAUI (Application . NET MAUI)
Application multi-plateforme permettant de : 
- Se connecter avec un compte utilisateur
- Parcourir les livres de la Bible
- Consulter les catégories bibliques
- Gérer son profil utilisateur

### APIBIBLE (API ASP.NET Core)
API REST fournissant les services backend pour l'application MAUI.

## 🚀 Fonctionnalités

- ✅ **Authentification utilisateur** - Page de connexion sécurisée
- 📖 **Navigation biblique** - Parcourir les livres de la Bible
- 📑 **Catégories** - Organisation par catégories bibliques
- 👤 **Gestion de profil** - Page utilisateur personnalisée
- 🌐 **API REST** - Communication avec le backend

## 🛠️ Technologies utilisées

- **. NET MAUI** - Framework multi-plateforme (Android, iOS, Windows, macOS)
- **C#** - Langage de programmation
- **XAML** - Interface utilisateur
- **ASP.NET Core** - API backend
- **.NET 8.0** (ou version utilisée)

## 📦 Structure du projet

```
BIMAUI/
├── BIMAUI/                    # Application . NET MAUI
│   ├── App.xaml              # Configuration de l'application
│   ├── AppShell.xaml         # Shell de navigation
│   ├── MainPage.xaml         # Page principale
│   ├── LoginPage.xaml        # Page de connexion
│   ├── LivrePage.xaml        # Page des livres
│   ├── UserPage.xaml         # Page utilisateur
│   ├── Livre.cs              # Modèle Livre
│   ├── Categorie.cs          # Modèle Catégorie
│   ├── MauiProgram.cs        # Point d'entrée MAUI
│   └── Platforms/            # Code spécifique par plateforme
│
├── APIBIBLE/                  # API ASP.NET Core
│   ├── Controllers/          # Contrôleurs API
│   ├── Program.cs            # Point d'entrée API
│   ├── appsettings.json      # Configuration
│   └── WeatherForecast.cs    # Exemple de modèle
│
└── BIMAUI.sln                # Solution Visual Studio
```

## ⚙️ Installation et configuration

### Prérequis

- [. NET 8.0 SDK](https://dotnet.microsoft.com/download) ou version supérieure
- [Visual Studio 2022](https://visualstudio.microsoft.com/) avec la charge de travail . NET MAUI
- Pour Android : Android SDK
- Pour iOS : Xcode (macOS uniquement)

### Étapes d'installation

1. **Cloner le repository**
   ```bash
   git clone https://github.com/UPECedmaldo/BIMAUI.git
   cd BIMAUI
   ```

2. **Restaurer les packages NuGet**
   ```bash
   dotnet restore
   ```

3. **Configurer l'API**
   - Ouvrir `APIBIBLE/appsettings. json`
   - Configurer la chaîne de connexion à la base de données si nécessaire

4. **Lancer l'API**
   ```bash
   cd APIBIBLE
   dotnet run
   ```

5. **Lancer l'application MAUI**
   ```bash
   cd BIMAUI
   dotnet build
   dotnet run
   ```

## 🎯 Utilisation

1. **Démarrer l'API** - L'API doit être en cours d'exécution avant de lancer l'application
2. **Lancer l'application** - Choisir la plateforme cible (Android, iOS, Windows, macOS)
3. **Se connecter** - Utiliser les identifiants de connexion
4. **Naviguer** - Parcourir les livres et catégories de la Bible

## 🔧 Configuration

### Configuration de l'API
Modifier `APIBIBLE/appsettings.json` pour personnaliser :
- Les paramètres de connexion
- Les niveaux de journalisation
- Les URL autorisées

### Configuration de l'application MAUI
Dans `BIMAUI/MauiProgram.cs`, vous pouvez personnaliser :
- Les polices
- Les services injectés
- Les configurations spécifiques aux plateformes

## 📱 Plateformes supportées

- ✅ Android
- ✅ iOS
- ✅ Windows
- ✅ macOS

## 🤝 Contribution

Les contributions sont les bienvenues ! N'hésitez pas à : 
1. Forker le projet
2. Créer une branche pour votre fonctionnalité (`git checkout -b feature/AmazingFeature`)
3. Commiter vos changements (`git commit -m 'Add some AmazingFeature'`)
4. Pusher vers la branche (`git push origin feature/AmazingFeature`)
5. Ouvrir une Pull Request

## 📝 Licence

Ce projet est sous licence [spécifier la licence].  Voir le fichier `LICENSE` pour plus de détails.

## 👤 Auteur

**UPECedmaldo**
- GitHub: [@UPECedmaldo](https://github.com/UPECedmaldo)

## 📞 Contact

Pour toute question ou suggestion, n'hésitez pas à ouvrir une issue sur GitHub.

---

⭐ N'oubliez pas de mettre une étoile si ce projet vous a été utile ! 
