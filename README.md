# ![icone](/ColorPicker/Resources/colorPickerIcon.ico) ColorPicker

**Application rapide et intuitive pour extraire/capturer les couleurs sur Windows.**

![Logo](ColorPicker/Resources/ColorPickerLogo.png)

![Build](https://img.shields.io/badge/build-passing-brightgreen) 
![Version](https://img.shields.io/badge/version-1.2-blue) 
![License](https://img.shields.io/badge/license-MIT-yellow) 
![Platform](https://img.shields.io/badge/platform-Windows-blue) 
![Language](https://img.shields.io/badge/C%23-100%25-4F4F4F.svg?logo=c-sharp)
![Stars](https://img.shields.io/github/stars/nelsogi/ColorPicker?style=social)
![Issues](https://img.shields.io/github/issues/nelsogi/ColorPicker)
![Last Release](https://img.shields.io/github/v/release/nelsogi/ColorPicker)

---

## Table des matières

- [Aperçu](#Apercu)
    
- [Fonctionnalités](#Fonctionnalités)
    
- [Installation](#Installation)
        
- [Utilisation](#Utilisation)
    
- [Bugs et suggestions](#Bugs)
    
- [Communauté](#Communauté)
    
- [Créateur](#Créateur)
    
- [Licence](#Licence)
    

---

## Apercu

Outil desktop pour Windows permettant de sélectionner n’importe quelle couleur sur votre écran grâce à un outil pipette, et de récupérer son code en un clic.

---

## Fonctionnalités

| Fonctionnalité                        | Statut      | Description                                              |
|---------------------------------------|-------------|----------------------------------------------------------|
| Sélection de couleur pipette          | ✔️          | Permet de prélever une couleur n'importe où sur l'écran  |
| Affichage HEX & RGB                   | ✔️          | Montre le code couleur immédiatement et le copie         |
| Copie automatique dans le presse-papiers | ✔️       | Copie dès la sélection pour utilisation rapide           |
| Interface ergonomique                 | ✔️          | Simple et adaptée à Windows                              |
| Compatible Windows 7/10/11            | ✔️          | Fonctionne sur toutes les versions majeures              |
| Léger et rapide                       | ✔️          | Exécutable optimisé                                      |
| Raccourci clavier global              | ✔️          | Lance la pipette depuis n'importe où (Ctrl + Alt + P par défaut, configurable) |
| Loupe de précision                    | ✔️          | Zoom sur les pixels autour du curseur avec aperçu de la couleur |
| Multi-écrans                          | ✔️          | Sélection possible sur tous les écrans, y compris avec mise à l'échelle (125 %, 150 %…) |
| Formats HEX / RGB / HSL               | ✔️          | Format copié au choix dans les options                   |
| Historique sans doublons              | ✔️          | Taille configurable, peut être vidé depuis les options   |


---

## Installation

## Par Installateur

- [Télécharger la dernière version](https://github.com/nelsogi/ColorPicker/releases/latest)
    
- Lancez l’assistant puis suivez les étapes à l’écran
    

## Par Git

bash

`git clone https://github.com/nelsogi/ColorPicker.git`

- Ouvrez le dossier `ColorPicker` dans Visual Studio
    
- Compilez en mode Release
    
- Lancez l’exécutable depuis `bin/Release/`
    

---

## Utilisation

1. Démarrez l’application (ColorPicker.exe)
    
2. L’icône s’affiche dans la barre système Windows
    
3. Cliquez pour ouvrir la pipette et sélectionnez une couleur n’importe où sur l’écran
    
4. Le code couleur (HEX/RGB) est affiché et copié dans le presse-papiers

### Raccourcis dans la pipette

| Action | Touche |
|---|---|
| Ouvrir la pipette | `Ctrl + Alt + P` (modifiable dans *Options*) |
| Prélever la couleur | Clic gauche, `Entrée` ou `Espace` |
| Déplacer le curseur d'un pixel | Flèches (`Shift` + flèches = 10 pixels) |
| Annuler | `Échap` ou clic droit |

### Options

- **Raccourci pipette** : cliquez sur le bouton puis tapez la combinaison (`Retour arrière` pour désactiver)
- **Format copié** : HEX (`#FF8800`), RGB (`rgb(255, 136, 0)`) ou HSL (`hsl(32, 100%, 50%)`)
- **Couleurs dans l'historique** : nombre maximum de couleurs conservées
- **Vider l'historique**

Les données (historique et options) sont enregistrées dans `%AppData%\ColorPicker`.
    

---

## Bugs

Avant d’ouvrir une issue, merci de vérifier qu’elle n’existe pas déjà !  
Donnez autant de détails/étapes de reproduction que possible.

---

## Communauté

- Discussions et suggestions : [GitHub Discussions](https://github.com/nelsogi/ColorPicker/discussions)
    
- Envoyez vos questions ou parcours d’utilisation !
    

---

## Créateur

Développé par [Nelsogi](https://github.com/nelsogi).

---

## Licence

Ce projet est sous licence MIT — voir le fichier [LICENSE](LICENSE).
