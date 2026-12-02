# ![icone](/ColorPicker/Resources/colorPickerIcon.ico) ColorPicker

**Application rapide et intuitive pour extraire/capturer les couleurs sur Windows.**

![Logo](ColorPicker/Resources/ColorPickerLogo.png)

[![Release](https://github.com/nelsogi/ColorPicker/actions/workflows/release.yml/badge.svg)](https://github.com/nelsogi/ColorPicker/actions/workflows/release.yml)
![Version](https://img.shields.io/badge/version-1.3-blue)
![License](https://img.shields.io/badge/license-MIT-yellow)
![Platform](https://img.shields.io/badge/platform-Windows-blue)
![Language](https://img.shields.io/badge/C%23-100%25-4F4F4F.svg?logo=c-sharp)
![Stars](https://img.shields.io/github/stars/nelsogi/ColorPicker?style=social)
![Issues](https://img.shields.io/github/issues/nelsogi/ColorPicker)
![Last Release](https://img.shields.io/github/v/release/nelsogi/ColorPicker)

---

## Table des matières

- [Aperçu](#apercu)
- [Nouveautés de la 1.3](#nouveautés-de-la-13)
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

Outil desktop pour Windows permettant de sélectionner n’importe quelle couleur sur votre écran grâce à un outil pipette, et de récupérer son code en un clic ou avec un raccourci clavier.

---

## Nouveautés de la 1.3

- **Raccourci clavier global** pour lancer la pipette depuis n’importe quelle application (`Ctrl + Alt + P` par défaut)
- **Loupe de précision** : écran figé, zoom ×10 sur les pixels, déplacement au pixel près avec les flèches
- **Multi-écrans** et prise en charge de la mise à l’échelle Windows (125 %, 150 %…)
- **Fenêtre Options** : raccourci, format copié (HEX / RGB / HSL), taille de l’historique, vider l’historique
- **Historique** sans doublons et limité en taille, enregistré dans `%AppData%\ColorPicker`
- **Nouvel installateur** : installation sans droits administrateur, lancement au démarrage de Windows en option
- Nombreuses corrections de stabilité

---

## Fonctionnalités

| Fonctionnalité                           | Statut | Description                                                                 |
|------------------------------------------|--------|-----------------------------------------------------------------------------|
| Sélection de couleur pipette             | ✔️     | Prélève une couleur n’importe où sur l’écran                                |
| Raccourci clavier global                 | ✔️     | Lance la pipette depuis n’importe où (`Ctrl + Alt + P` par défaut, configurable) |
| Loupe de précision                       | ✔️     | Zoom sur les pixels autour du curseur avec aperçu de la couleur             |
| Multi-écrans                             | ✔️     | Sélection sur tous les écrans, y compris avec mise à l’échelle              |
| Formats HEX / RGB / HSL                  | ✔️     | Format copié au choix dans les options                                      |
| Copie automatique dans le presse-papiers | ✔️     | Copie dès la sélection pour une utilisation rapide                          |
| Historique                               | ✔️     | Sans doublons, taille configurable, un clic pour recopier une couleur       |
| Discret                                  | ✔️     | Tourne dans la barre système, léger et rapide                               |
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

1. Démarrez l’application (`ColorPicker.exe`)
2. L’icône s’affiche dans la barre système Windows
3. Appuyez sur `Ctrl + Alt + P` (ou cliquez sur l’icône puis sur **Pick**) et sélectionnez une couleur n’importe où sur l’écran
4. Le code couleur est affiché et copié dans le presse-papiers

### Raccourcis dans la pipette

| Action                          | Touche                                       |
|---------------------------------|----------------------------------------------|
| Ouvrir la pipette               | `Ctrl + Alt + P` (modifiable dans *Options*) |
| Prélever la couleur             | Clic gauche, `Entrée` ou `Espace`            |
| Déplacer le curseur d’un pixel  | Flèches (`Shift` + flèches = 10 pixels)      |
| Annuler                         | `Échap` ou clic droit                        |

### Options

- **Raccourci pipette** : cliquez sur le bouton puis tapez la combinaison (`Retour arrière` pour désactiver)
- **Format copié** : HEX (`#FF8800`), RGB (`rgb(255, 136, 0)`) ou HSL (`hsl(32, 100%, 50%)`)
- **Couleurs dans l’historique** : nombre maximum de couleurs conservées
- **Vider l’historique**

Les données (historique et options) sont enregistrées dans `%AppData%\ColorPicker`.

---

## Publier une nouvelle version

Les versions sont publiées automatiquement par [GitHub Actions](.github/workflows/release.yml). Il suffit de pousser un tag `vX.Y.Z` :

```bash
git tag v1.3.0
git push origin v1.3.0
```

Le workflow compile l’application en Release, inscrit le numéro de version dans l’exécutable, puis crée la release GitHub avec :

- `ColorPicker-Setup-X.Y.Z.exe` : l’installateur ([Inno Setup](https://jrsoftware.org/isinfo.php), script dans [`installer/ColorPicker.iss`](installer/ColorPicker.iss))
- `ColorPicker-X.Y.Z-portable.zip` : la version portable

Un tag avec un suffixe (par exemple `v1.4.0-beta.1`) crée une *pre-release*. Le workflow peut aussi être lancé à la main depuis l’onglet **Actions** pour tester la compilation : les fichiers sont alors disponibles en artefacts, sans créer de release.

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
