# Game Trac — Unity Open World Driving Prototype

Prototype Unity pour un jeu de conduite en monde ouvert sous Windows.

## Version recommandée

- **Unity 6 (6000.0 LTS ou plus récent)**
- Plateforme : Windows 64-bit
- Rendu : URP, avec réglages prévus pour une scène extérieure

## Ce qui est inclus

- Contrôleur de véhicule basé sur quatre `WheelCollider`
- Direction, accélération, freinage, marche arrière et frein à main
- Caméra de poursuite avec zoom et amortissement
- HUD de vitesse et rapport
- Système de trafic extensible
- Scène de démarrage générée par code pour tester immédiatement le véhicule
- Structure prête pour intégrer une carte ouverte et des modèles 3D

## Ouvrir le projet

1. Installer Unity Hub puis Unity 6 avec le module **Windows Build Support (IL2CPP)**.
2. Cloner ce dépôt.
3. Dans Unity Hub, cliquer sur **Add > Add project from disk** et sélectionner le dossier du dépôt.
4. Ouvrir la scène `Assets/Scenes/Main.unity`.
5. Appuyer sur Play.

## Commandes

- `W` / `S` : accélérer / marche arrière-frein
- `A` / `D` : tourner
- `Espace` : frein à main
- `R` : réinitialiser le véhicule
- Souris / molette : contrôler et rapprocher la caméra

## Limite de 14 Go

Le dépôt contient uniquement le code, la configuration et une scène de prototype légère. Les modèles 3D, textures, sons et la carte ouverte doivent être ajoutés séparément. Pour rester sous 14 Go, privilégier les assets glTF/FBX optimisés, les textures compressées et les Addressables.

Ce dépôt ne contient pas encore de modèles 3D ultra-réalistes sous licence : il faut les importer avec leurs licences respectives.
