# 🌤️ Weather Searcher

**Weather Searcher** est une application Windows Forms (C#) moderne permettant de consulter la météo en temps réel et les prévisions sur 5 jours pour n'importe quelle ville du monde.

---
## Prérequis

  1. **Clé API OpenWeatherMap** : Vous devez posséder une clé valide.
  2. **.NET SDK (6.0 ou supérieur)** : Installé sur votre machine.

## ⚠️ ÉTAPE CRUCIALE : La Clé API (À faire avant de lancer)
Pour que l'application puisse récupérer la météo, vous **devez** renseigner votre propre clé API OpenWeatherMap. Sans cela, l'application affichera une erreur de connexion à chaque recherche.

1. Créez un compte gratuit sur [OpenWeatherMap](https://openweathermap.org/).
2. Allez dans votre profil et récupérez votre clé API (API Key).
3. Ouvrez le fichier `Form1.cs` avec votre éditeur de code.
4. Vers la ligne 13, remplacez le texte factice par votre vraie clé :
   ```csharp
   private string apiKey = "VOTRE_VRAIE_CLE_API_ICI";
   ```

## Fonctionnalités

  - Recherche instantanée : Tapez le nom d'une ville et appuyez sur Entrée.

  - Météo complète : Température, humidité, vent et couverture nuageuse.

  - Prévisions sur 5 jours : Liste détaillée avec descriptions et températures.

  - Gestion des favoris : Ajoutez vos villes préférées (sauvegardées automatiquement en JSON).

  - Interface dynamique : L'image de fond change selon l'état du ciel (Soleil, Pluie, Nuages, Orage, Neige).

## Installation et Lancement
### 1. Sur Windows (Méthode recommandée)

  La manière la plus simple est d'utiliser Visual Studio Community :

  1. Clonez le dépôt ou téléchargez le ZIP.

  2. N'oubliez pas d'ajouter votre clé API dans Form1.cs !

  3. Double-cliquez sur le fichier Weather_Searcher.sln.

  4. Une fois dans Visual Studio, appuyez sur la touche F5 (ou le bouton "Démarrer").

### 2. Via le Terminal (Windows / PowerShell)

Si vous n'avez pas Visual Studio mais que vous avez installé le SDK .NET :

  1. Ouvrez un terminal dans le dossier du projet (là où se trouve le fichier .csproj).

  2. Tapez la commande suivante :

  ```bash
  dotnet run
  ```
### 3. Avec Visual Studio Code (Toutes plateformes)

  1. Installez l'extension C# Dev Kit.

  2. Ouvrez le dossier racine du projet.

  3. Modifiez la variable apiKey dans Form1.cs.
  
  4. Appuyez sur F5 ou utilisez le terminal intégré avec la commande dotnet run.

### 4. Sur Linux / macOS (Avertissement)

Note : Cette application utilise WinForms, une technologie nativement liée à l'interface graphique de Windows.

  - Visualisation du code : Vous pouvez parfaitement ouvrir, lire et modifier le code sur Linux/macOS avec VS Code.

  - Exécution : L'exécution de l'interface graphique n'est pas supportée nativement sur Linux/macOS sans utiliser des couches de compatibilité tierces (comme Mono ou Wine). Il est recommandé de la tester sur Windows.

## Structure du projet

  - Form1.cs : Logique principale, gestion du design et appels API.

  - Form1.Designer.cs : Fichier généré pour l'interface graphique.

  - Resources/ : Contient les images de fond dynamiques.
    
  - favoris.json : Fichier généré automatiquement au premier lancement pour stocker vos villes favorites.
