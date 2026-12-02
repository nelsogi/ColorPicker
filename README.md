# ![icone](/ColorPicker/Resources/colorPickerIcon.ico) ColorPicker

**Application rapide et intuitive pour extraire/capturer les couleurs sur Windows.**

![Logo](ColorPicker/Resources/ColorPickerLogo.png)

[![Release](https://github.com/nelsogi/ColorPicker/actions/workflows/release.yml/badge.svg)](https://github.com/nelsogi/ColorPicker/actions/workflows/release.yml)
![Version](https://img.shields.io/badge/version-1.4-blue)
![License](https://img.shields.io/badge/license-MIT-yellow)
![Platform](https://img.shields.io/badge/platform-Windows-blue)
![Language](https://img.shields.io/badge/C%23-100%25-4F4F4F.svg?logo=c-sharp)
![Stars](https://img.shields.io/github/stars/nelsogi/ColorPicker?style=social)
![Issues](https://img.shields.io/github/issues/nelsogi/ColorPicker)
![Last Release](https://img.shields.io/github/v/release/nelsogi/ColorPicker)

---

## Table des matières

- [Aperçu](#apercu)
- [Nouveautés de la 1.4](#nouveautés-de-la-14)
- [Fonctionnalités](#fonctionnalités)
- [Installation](#installation)
- [Utilisation](#utilisation)
- [Publier une nouvelle version](#publier-une-nouvelle-version)
- [Bugs et suggestions](#bugs)
- [Communauté](#communauté)
- [Créateur](#créateur)
- [Licence](#licence)

---

## Apercu

Outil desktop pour Windows permettant de sélectionner n’importe quelle couleur sur votre écran grâce à un outil pipette, de récupérer son code en un clic ou avec un raccourci clavier, et de la travailler (nuances, harmonies, contraste, palette de favoris).

---

## Nouveautés de la 1.4

- **Nouvelle interface** avec thème clair, sombre ou automatique (comme Windows), entièrement en français
- **Favoris** : épinglez et nommez vos couleurs, exportez la palette en variables CSS ou en JSON
- **Outils** : saisie d’un code couleur, nuances, harmonies (complémentaire, analogues, triadiques) et vérificateur de contraste WCAG (AA / AAA)
- **Historique amélioré** : code affiché sur chaque couleur, infobulle HEX / RGB / HSL, clic droit pour copier dans un format, ajouter aux favoris ou supprimer
- **Pipette** : zoom réglable à la molette, mesure d’une zone 3×3 ou 5×5 (moyenne), valeur affichée dans le format choisi
- **Menu sur l’icône de la barre système** (clic droit)
- **Lancement au démarrage** réglable dans les options
- **Vérification des mises à jour** au démarrage, avec notification quand une nouvelle version est disponible

---

## Fonctionnalités

| Fonctionnalité                           | Statut | Description                                                                 |
|------------------------------------------|--------|-----------------------------------------------------------------------------|
| Sélection de couleur pipette             | ✔️     | Prélève une couleur n’importe où sur l’écran, sur tous les écrans           |
| Raccourci clavier global                 | ✔️     | Lance la pipette depuis n’importe où (`Ctrl + Alt + P` par défaut, configurable) |
| Loupe de précision                       | ✔️     | Zoom réglable, déplacement au pixel près, mesure 1 pixel / 3×3 / 5×5        |
| Formats HEX / RGB / HSL                  | ✔️     | Format copié au choix, les trois formats affichés et copiables              |
| Historique                               | ✔️     | Sans doublons, taille configurable, menu clic droit                         |
| Favoris et export de palette             | ✔️     | Couleurs nommées, export CSS / JSON (presse-papiers ou fichier)             |
| Nuances et harmonies                     | ✔️     | Générées à partir de la couleur actuelle, un clic pour copier               |
| Contraste WCAG                           | ✔️     | Ratio de contraste et niveaux AA / AAA entre deux couleurs                  |
| Thème clair / sombre                     | ✔️     | Automatique selon Windows, ou forcé dans les options                        |
| Discret                                  | ✔️     | Tourne dans la barre système, lancement au démarrage en option              |
| Mises à jour                             | ✔️     | Vérification au démarrage (désactivable) ou à la demande                    |
| Compatible Windows 7 SP1 / 10 / 11       | ✔️     | Nécessite le .NET Framework 4.7.2 (inclus dans Windows 10 et 11)            |

> ColorPicker est une application **Windows uniquement**.

---

## Installation

### Par installateur (recommandé)

1. Téléchargez `ColorPicker-Setup-x.y.z.exe` depuis la [dernière version](https://github.com/nelsogi/ColorPicker/releases/latest)
2. Lancez l’assistant et suivez les étapes à l’écran

Pas besoin de droits administrateur : l’application s’installe pour votre compte. Vous pouvez choisir de la lancer au démarrage de Windows et d’ajouter un raccourci sur le bureau. Elle se désinstalle depuis *Paramètres → Applications*.

### Version portable

Téléchargez `ColorPicker-x.y.z-portable.zip` depuis la [dernière version](https://github.com/nelsogi/ColorPicker/releases/latest), décompressez-le où vous voulez et lancez `ColorPicker.exe`.

### Depuis les sources

```bash
git clone https://github.com/nelsogi/ColorPicker.git
```

- Ouvrez `ColorPicker.sln` dans Visual Studio
- Compilez en mode Release
- Lancez l’exécutable depuis `ColorPicker/bin/Release/`

---

## Utilisation

1. Démarrez l’application (`ColorPicker.exe`) : son icône s’affiche dans la barre système Windows
2. Appuyez sur `Ctrl + Alt + P` et cliquez sur une couleur n’importe où sur l’écran
3. Le code couleur est copié dans le presse-papiers et la fenêtre ColorPicker s’ouvre

Un clic gauche sur l’icône ouvre la fenêtre, un clic droit affiche le menu (pipette, historique, favoris, outils, options, quitter).

### La fenêtre

| Onglet         | Contenu                                                                                   |
|----------------|-------------------------------------------------------------------------------------------|
| **Couleur**    | Couleur actuelle en HEX / RGB / HSL (bouton *Copier* pour chaque format), ajout aux favoris |
| **Historique** | Couleurs prises, de la plus récente à la plus ancienne. Clic : copier · Clic droit : options |
| **Favoris**    | Votre palette. Double-clic : renommer · *Exporter* : variables CSS ou JSON                 |
| **Outils**     | Saisie d’un code couleur, nuances, harmonies, vérificateur de contraste                   |

Raccourcis dans la fenêtre : `Ctrl + 1` à `Ctrl + 4` pour changer d’onglet, `Ctrl + C` pour copier la couleur actuelle, `Échap` pour masquer.

### Raccourcis dans la pipette

| Action                          | Touche                                       |
|---------------------------------|----------------------------------------------|
| Ouvrir la pipette               | `Ctrl + Alt + P` (modifiable dans *Options*) |
| Prélever la couleur             | Clic gauche, `Entrée` ou `Espace`            |
| Déplacer le curseur d’un pixel  | Flèches (`Shift` + flèches = 10 pixels)      |
| Zoomer / dézoomer               | Molette, `+` / `-`                           |
| Zone mesurée                    | `1` (1 pixel), `3` (moyenne 3×3), `5` (moyenne 5×5) |
| Annuler                         | `Échap` ou clic droit                        |

### Options

- **Pipette** : raccourci clavier, format copié (HEX `#FF8800`, RGB `rgb(255, 136, 0)` ou HSL `hsl(32, 100%, 50%)`), zoom de la loupe, zone mesurée
- **Apparence** : thème comme Windows, clair ou sombre
- **Historique** : nombre de couleurs conservées, vider l’historique
- **Système** : lancement au démarrage de Windows, vérification des mises à jour

Les données (historique, favoris et options) sont enregistrées dans `%AppData%\ColorPicker`.

---

## Publier une nouvelle version

Les versions sont publiées automatiquement par [GitHub Actions](.github/workflows/release.yml). Il suffit de pousser un tag `vX.Y.Z` :

```bash
git tag v1.4.0
git push origin v1.4.0
```

Le workflow compile l’application en Release, inscrit le numéro de version dans l’exécutable, puis crée la release GitHub avec :

- `ColorPicker-Setup-X.Y.Z.exe` : l’installateur ([Inno Setup](https://jrsoftware.org/isinfo.php), script dans [`installer/ColorPicker.iss`](installer/ColorPicker.iss))
- `ColorPicker-X.Y.Z-portable.zip` : la version portable

Un tag avec un suffixe (par exemple `v1.5.0-beta.1`) crée une *pre-release*. Le workflow peut aussi être lancé à la main depuis l’onglet **Actions** pour tester la compilation : les fichiers sont alors disponibles en artefacts, sans créer de release.

---

## Bugs

Avant d’ouvrir une [issue](https://github.com/nelsogi/ColorPicker/issues), merci de vérifier qu’elle n’existe pas déjà !
Donnez autant de détails et d’étapes de reproduction que possible.

---

## Communauté

- Discussions et suggestions : [GitHub Discussions](https://github.com/nelsogi/ColorPicker/discussions)
- Envoyez vos questions ou parcours d’utilisation !

---

## Créateur

Développé par [Nelsogi](https://github.com/nelsogi).

---

## Licence

Ce projet est sous licence MIT — voir le fichier [LICENSE](LICENSE).
