
using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ScreenGrab.Overlay;
using ScreenGrab.Services;
using ScreenGrab.SettingsPage;
using System.Windows.Forms;

using Microsoft.Win32;
using System.Configuration;

namespace ScreenGrab.SettingsPage
{
    public partial class SettingsWindow : Window
    {
        private AppSettings _settings;
        private ModifierKeys _capturedModifiers = ModifierKeys.None;
        private Key _capturedKey = Key.None;
        private bool _isCapturingHotkey = false;


        public SettingsWindow()
        {
            InitializeComponent();

            _settings = SettingsService.Load();
            LoadIntoUI();

            HotkeyTextbox.PreviewKeyDown += HotkeyTextbox_PreviewKeyDown;
            HotkeyTextbox.PreviewMouseDown += HotkeyTextbox_PreviewMouseDown;
            HotkeyTextbox.LostKeyboardFocus += HotkeyTextbox_LostKeyboardFocus;
            HotkeyTextbox.IsReadOnly = true;
            HotkeyTextbox.Cursor = System.Windows.Input.Cursors.Hand;

            BrowseButton.Click += BrowseButton_Click;
            SaveHotkeyButton.Click += Save_Click;
            SaveButton.Click += Save_Click;
            CancelButton.Click += Cancel_Click;
        }

        private void LoadIntoUI()
        {
            HotkeyTextbox.Text = _settings.Hotkey;
            SaveLocationTextbox.Text = _settings.SaveLocation;
            AutoStartCheckbox.IsChecked = _settings.AutoStart;
        }

        private void HotkeyTextbox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (!_isCapturingHotkey)
            {
                // ignore key presses unless user explicitly started capture by clicking the textbox
                return;
            }

            e.Handled = true;
            _capturedModifiers = Keyboard.Modifiers;

            // When Alt is involved WPF reports Key.System for some combinations - use SystemKey then
            var key = e.Key == Key.System ? e.SystemKey : e.Key;

            // If user only pressed a modifier (Alt/Ctrl/Shift/Win) don't finalize yet
            if (key == Key.LeftAlt || key == Key.RightAlt || key == Key.LeftCtrl || key == Key.RightCtrl || key == Key.LeftShift || key == Key.RightShift || key == Key.LWin || key == Key.RWin)
            {
                _capturedKey = Key.None;
                HotkeyTextbox.Text = FormatHotkey(_capturedModifiers, _capturedKey);
                return;
            }

            if (key == Key.Escape)
            {
                // cancel capture, restore existing setting
                LoadIntoUI();
                _isCapturingHotkey = false;
                return;
            }

            _capturedKey = key;
            HotkeyTextbox.Text = FormatHotkey(_capturedModifiers, _capturedKey);

            // finalize capture on Enter or any non-modifier key
            if (key == Key.Enter)
            {
                _isCapturingHotkey = false;
                // remove Enter from display
                HotkeyTextbox.Text = FormatHotkey(_capturedModifiers, _capturedKey == Key.Enter ? Key.None : _capturedKey);
            }
        }

        private void HotkeyTextbox_PreviewMouseDown(object? sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // start capturing when user clicks the textbox
            _isCapturingHotkey = true;
            HotkeyTextbox.Text = "Press shortcut...";
            HotkeyTextbox.Focus();
            e.Handled = true;
        }

        private void HotkeyTextbox_LostKeyboardFocus(object? sender, System.Windows.RoutedEventArgs e)
        {
            // stop capturing when textbox loses focus
            _isCapturingHotkey = false;
            // if no key was captured, restore current setting
            if (_capturedKey == Key.None)
            {
                LoadIntoUI();
            }
        }

        private string FormatHotkey(ModifierKeys modifiers, Key key)
        {
            var parts = new System.Collections.Generic.List<string>();
            if (modifiers.HasFlag(ModifierKeys.Shift))
            {
                parts.Add("Shift");
            }
            if (modifiers.HasFlag(ModifierKeys.Control))
            {
                parts.Add("Ctrl");
            }
            if (modifiers.HasFlag(ModifierKeys.Windows))
            {
                parts.Add("Win");
            }
            if (modifiers.HasFlag(ModifierKeys.Alt))
            {
                parts.Add("Alt");
            }

            parts.Add(key.ToString());
            return string.Join("+", parts);
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            using var browseFile = new FolderBrowserDialog();

            browseFile.SelectedPath = SaveLocationTextbox.Text;

            if (browseFile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                SaveLocationTextbox.Text = browseFile.SelectedPath;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveSettingsAndClose();
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            // Close without saving
            Close();
        }

        private void SaveSettingsAndClose()
        {
            _settings.Hotkey = HotkeyTextbox.Text;
            _settings.SaveLocation = SaveLocationTextbox.Text;
            _settings.AutoStart = AutoStartCheckbox.IsChecked ?? false;

            SettingsService.Save(_settings);

            StartupManager.SetAutoStart(_settings.AutoStart);

            HotkeySettingsChanged?.Invoke(_capturedModifiers, _capturedKey);

            Close();
        }

        public event Action<ModifierKeys, Key>? HotkeySettingsChanged;
    }
}