# Game Trac — Unity, ville et conduite

Prototype de jeu de conduite en ville sous Windows, prévu pour **Unity 6** et une manette.

## Ouvrir et jouer

1. Ouvrir le dépôt avec Unity Hub et attendre l'import des packages.
2. Dans Unity, choisir **Game Trac > Create or reset demo city scene**.
3. Ouvrir `Assets/Scenes/Main.unity` et appuyer sur **Play**.

La ville procédurale comprend une grille de rues, marquages au sol, trottoirs, lampadaires, arbres et bâtiments variés. Le véhicule actuel est un placeholder de test : aucun modèle commercial réel n'est inclus.

## Contrôles

- Manette : gâchette droite = accélérer, gâchette gauche = frein/marche arrière, stick gauche = direction, RB/R1 = frein à main, Start = remettre la voiture en place.
- Clavier : `WASD` ou flèches pour conduire, `Espace` = frein à main, `R` = réinitialiser.

## Générer l'exécutable Windows

Je ne peux pas compiler un `.exe` depuis GitHub : cela nécessite Unity Editor et Windows Build Support installés sur une machine. Le projet comprend toutefois un script de build :

1. Ouvrir le projet dans Unity 6 sous Windows et installer **Windows Build Support (IL2CPP ou Mono)** via Unity Hub.
2. Créer la scène avec **Game Trac > Create or reset demo city scene** si elle n'existe pas encore.
3. Choisir **Game Trac > Build Windows EXE**.
4. Récupérer `Builds/Windows/GameTrac.exe` et le dossier `GameTrac_Data` à côté. Il faut distribuer les deux ensemble.

Alternative : **File > Build Profiles > Windows > Build**. Ajouter `Assets/Scenes/Main.unity` à la liste des scènes avant de compiler.

## Modèles 3D et limite de 14 Go

Pour intégrer une vraie sportive des années 90, importer un modèle dont la licence autorise l'utilisation souhaitée dans `Assets/Art/Vehicles/`, puis créer un prefab et assigner ses quatre `WheelCollider`. Respecter les licences et obligations d'attribution. Garder les modèles, textures et le build sous la limite totale de 14 Go ; les dossiers Unity `Library/`, `Temp/` et les builds ne sont pas à versionner.
