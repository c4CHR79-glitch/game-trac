# Game Trac — Unity, ville et conduite

Prototype de jeu de conduite en ville sous Windows, prévu pour **Unity 6** et une manette.

## Version et configuration

- Unity 6 (6000.0.23f1 ou plus récent)
- Windows 64-bit
- URP et Input System
- Le projet garde le code et la configuration légers ; les assets artistiques sont à importer séparément.

## Créer la scène jouable

1. Ouvrir le dossier du dépôt avec Unity Hub et attendre l'import des packages.
2. Dans Unity, choisir **Game Trac > Create or reset demo city scene**.
3. Ouvrir `Assets/Scenes/Main.unity`, puis appuyer sur **Play**.

La scène génère une petite ville de démonstration avec une grille de rues, des bâtiments simples et un véhicule provisoire pour tester les contrôles. C'est un prototype procédural, pas encore une ville photoréaliste ni un modèle de voiture de production.

## Manette et clavier

Manette compatible avec Unity Input System (Xbox, PlayStation ou équivalent) :

- Gâchette droite : accélérer
- Gâchette gauche : frein / marche arrière
- Stick gauche horizontal : direction
- Bouton haut droit (RB/R1) : frein à main
- Bouton Start : replacer la voiture
- `WASD` ou flèches : conduite au clavier ; `Espace` : frein à main ; `R` : réinitialiser

## Voitures sportives des années 1990 et licences

Le projet ne prétend pas fournir de véritables modèles de marques : le véhicule provisoire est une forme de test. Pour intégrer une voiture 3D réelle, il faut obtenir un modèle avec licence autorisant l'usage dans le jeu, puis importer ses fichiers dans `Assets/Art/Vehicles/`. Les marques, logos, noms et modèles de véhicules peuvent être protégés. La configuration des quatre roues et le script `VehicleController` sont réutilisables avec une voiture importée ; crée ensuite un prefab et assigne ses WheelColliders.

## Carte et limite de 14 Go

La ville générée est un bloc de départ destiné au prototype. Elle n'est pas une grande carte finie. Pour rester sous la limite totale de 14 Go, privilégier les assets optimisés, les textures compressées, les niveaux chargés par zones et Addressables. Les fichiers `Library/`, `Temp/`, `Logs/` et les builds générés localement ne doivent pas être versionnés.

## Commandes de build

Dans **File > Build Profiles**, choisir Windows, ajouter `Assets/Scenes/Main.unity` aux scènes, puis lancer un build. Les assets de voitures et de ville doivent être ajoutés séparément et respecter leurs licences.
