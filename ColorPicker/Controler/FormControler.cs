using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColorPicker
{
    public enum ExportKind
    {
        Css,
        Json
    }

    /// <summary>
    /// Controler of the main window, the tray icon, the history and the favorites
    /// </summary>
    public class FormControler
    {
        private MainControler _mainControler;
        private MainForm _mainView;
        private TrayIcon _trayIcon;
        private OptionControler _optionControler;

        private ColorHistory _history;
        private FavoriteStore _favorites;

        private UpdateInfo _pendingUpdate;

        public FormControler(MainControler mainControler)
        {
            _mainControler = mainControler;

            _history = ColorHistory.Load();
            _history.Trim(Settings.MaxHistory);
            _favorites = FavoriteStore.Load();

            _mainView = new MainForm(this);
            _optionControler = new OptionControler(_mainControler, this);

            _trayIcon = new TrayIcon();
            _trayIcon.PickRequested += (s, e) => PickColor();
            _trayIcon.OpenRequested += (s, page) => _mainView.ShowWindow(page);
            _trayIcon.OptionsRequested += (s, e) => ShowOptions();
            _trayIcon.QuitRequested += (s, e) => _mainControler.Exit();
            _trayIcon.BalloonClicked += (s, e) =>
            {
                if (_pendingUpdate != null)
                {
                    OpenUrl(_pendingUpdate.Url);
                }
            };
        }

        public AppSettings Settings => _mainControler.Settings;

        #region Data for the views

        /// <summary>
        /// Current color = last color of the history (null if empty)
        /// </summary>
        public ColorPicked CurrentColor => _history.Last;

        public IReadOnlyList<ColorPicked> HistoryItems => _history.Items;

        public int HistoryRevision => _history.Revision;

        public IReadOnlyList<FavoriteColor> FavoriteItems => _favorites.Items;

        public int FavoritesRevision => _favorites.Revision;

        /// <summary>
        /// Text of the global shortcut, null if none
        /// </summary>
        public string HotkeyText => Settings.PickHotkey == Keys.None ? null : ColorPicker.HotkeyText.ToText(Settings.PickHotkey);

        public bool IsFavorite(ColorPicked color)
        {
            return color != null && _favorites.Contains(color.Hex);
        }

        #endregion

        #region Windows

        public void ShowOptions()
        {
            _mainView.Hide();
            _optionControler.ShowOptionForm();
        }

        public void ShowNotification(string title, string text, ToolTipIcon icon)
        {
            _trayIcon.ShowBalloon(title, text, icon);
        }

        public void UpdateHotkeyHint()
        {
            _trayIcon.SetHotkeyText(HotkeyText);
            _mainView.RefreshAll();
        }

        public void ShowUpdate(UpdateInfo update, bool notify)
        {
            _pendingUpdate = update;
            _mainView.ShowUpdate(update);

            if (notify)
            {
                ShowNotification(
                    "Mise à jour disponible",
                    $"ColorPicker {update.DisplayVersion} est disponible. Cliquez ici pour le télécharger.",
                    ToolTipIcon.Info);
            }
        }

        public void HideUpdate()
        {
            _pendingUpdate = null;
            _mainView.HideUpdate();
        }

        public void OpenUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is Win32Exception || ex is FileNotFoundException)
            {
                _mainView.ShowStatus("Impossible d'ouvrir le navigateur.", isError: true);
            }
        }

        public void Shutdown()
        {
            _trayIcon.Dispose();
        }

        #endregion

        #region Picking

        /// <summary>
        /// Ask the main controler to start picking a color
        /// </summary>
        public void PickColor()
        {
            _mainControler.StartPick();
        }

        /// <summary>
        /// Hide our windows before taking the screenshot
        /// </summary>
        public async Task PrepareForPick()
        {
            bool somethingVisible = _mainView.Visible || _optionControler.IsOptionFormVisible;

            _optionControler.HideOptionForm();
            _mainView.Hide();

            if (somethingVisible)
            {
                // Let Windows repaint the screen without our windows
                await Task.Delay(200);
            }
        }

        public void OnColorPicked(Color color)
        {
            ColorPicked picked = ColorPicked.FromColor(color);

            _history.Add(picked, Settings.MaxHistory);
            _history.Save();

            _mainView.ShowWindow(MainPage.Color);
            CopyColor(picked);
        }

        #endregion

        #region Copy

        /// <summary>
        /// Copy a color (in the format chosen in the options by default)
        /// </summary>
        public bool CopyColor(ColorPicked color, CopyFormat? format = null)
        {
            if (color == null || !color.IsValid())
            {
                return false;
            }

            CopyFormat f = format ?? Settings.CopyFormat;
            string text = ColorFormatter.Format(color, f);

            if (ClipboardHelper.TrySetText(text))
            {
                _mainView.ShowStatus(ColorFormatter.Name(f) + " copié : " + text);
                return true;
            }

            _mainView.ShowStatus("Impossible d'accéder au presse-papiers.", isError: true);
            return false;
        }

        #endregion

        #region History

        /// <summary>
        /// Make a color the current one (it moves to the top of the history)
        /// </summary>
        public void UseColor(ColorPicked color)
        {
            if (color == null || !color.IsValid())
            {
                return;
            }

            _history.Add(ColorPicked.FromColor(color.ToColor()), Settings.MaxHistory);
            _history.Save();
            _mainView.ShowPage(MainPage.Color);
            _mainView.RefreshAll();
            _mainView.ShowStatus("Couleur actuelle : " + color.Hex);
        }

        public void RemoveFromHistory(ColorPicked color)
        {
            if (color == null)
            {
                return;
            }

            _history.Remove(color.Hex);
            _history.Save();
            _mainView.RefreshAll();
        }

        public void ApplyHistoryLimit()
        {
            _history.Trim(Settings.MaxHistory);
            _history.Save();
            _mainView.RefreshAll();
        }

        /// <summary>
        /// Clear the history after confirmation
        /// </summary>
        public void ClearHistory(IWin32Window owner = null)
        {
            if (_history.Items.Count == 0)
            {
                return;
            }

            DialogResult answer;
            using (_mainView.KeepOpen())
            {
                answer = MessageBox.Show(
                    owner ?? _mainView,
                    "Supprimer les " + _history.Items.Count + " couleurs de l'historique ?\nLes favoris sont conservés.",
                    "Vider l'historique",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
            }

            if (answer == DialogResult.Yes)
            {
                _history.Clear();
                _history.Save();
                _mainView.RefreshAll();
                _mainView.ShowStatus("Historique vidé.");
            }
        }

        #endregion

        #region Favorites

        public void ToggleFavorite(ColorPicked color)
        {
            if (color == null || !color.IsValid())
            {
                return;
            }

            if (_favorites.Contains(color.Hex))
            {
                _favorites.Remove(color.Hex);
                _mainView.ShowStatus(color.Hex + " retiré des favoris.");
            }
            else
            {
                _favorites.Add(color.Hex);
                _mainView.ShowStatus(color.Hex + " ajouté aux favoris.");
            }

            _favorites.Save();
            _mainView.RefreshAll();
        }

        public void RemoveFavorite(FavoriteColor favorite)
        {
            if (favorite == null)
            {
                return;
            }

            _favorites.Remove(favorite.Hex);
            _favorites.Save();
            _mainView.RefreshAll();
            _mainView.ShowStatus(favorite.DisplayName + " retiré des favoris.");
        }

        public void RenameFavorite(FavoriteColor favorite)
        {
            if (favorite == null)
            {
                return;
            }

            string name;
            using (_mainView.KeepOpen())
            {
                name = InputDialog.Ask(_mainView, "Renommer", "Nom de la couleur " + favorite.Hex + " :", favorite.Name);
            }

            if (name != null)
            {
                _favorites.Rename(favorite.Hex, name);
                _favorites.Save();
                _mainView.RefreshAll();
            }

            _mainView.Activate();
        }

        /// <summary>
        /// Copy the palette to the clipboard or save it to a file
        /// </summary>
        public void ExportFavorites(ExportKind kind, bool toFile)
        {
            if (_favorites.Items.Count == 0)
            {
                return;
            }

            string content = kind == ExportKind.Css ? _favorites.ToCss() : _favorites.ToJson();

            if (!toFile)
            {
                if (ClipboardHelper.TrySetText(content))
                {
                    _mainView.ShowStatus(kind == ExportKind.Css ? "Variables CSS copiées." : "JSON copié.");
                }
                else
                {
                    _mainView.ShowStatus("Impossible d'accéder au presse-papiers.", isError: true);
                }
                return;
            }

            using (_mainView.KeepOpen())
            using (var dialog = new SaveFileDialog
            {
                Title = "Exporter la palette",
                FileName = kind == ExportKind.Css ? "palette.css" : "palette.json",
                Filter = kind == ExportKind.Css ? "Feuille de style (*.css)|*.css" : "JSON (*.json)|*.json",
                OverwritePrompt = true
            })
            {
                if (dialog.ShowDialog(_mainView) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    File.WriteAllText(dialog.FileName, content, new UTF8Encoding(false));
                    _mainView.ShowStatus("Palette enregistrée : " + Path.GetFileName(dialog.FileName));
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    _mainView.ShowStatus("Impossible d'enregistrer le fichier.", isError: true);
                }
            }

            _mainView.Activate();
        }

        #endregion
    }
}
