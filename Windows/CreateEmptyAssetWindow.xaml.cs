using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Windows;
using FrostySdk;
using FrostySdk.Managers;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CreateEmptyPlugin.Windows
{
    public partial class CreateEmptyAssetWindow : FrostyDockableWindow
    {
        public string SelectedPath { get; private set; } = "";
        public string SelectedName { get; private set; } = "";
        public Type SelectedType { get; private set; } = null;

        public CreateEmptyAssetWindow()
        {
            InitializeComponent();
            pathSelector.ItemsSource = App.AssetManager.EnumerateEbx();
        }

        private void AssetNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string tmp = assetNameTextBox.Text.Replace('\\', '/').Trim('/');

            if (string.IsNullOrEmpty(tmp))
            {
                FrostyMessageBox.Show("Asset name cannot be empty", "Frosty Editor");
                return;
            }
            if (SelectedType == null)
            {
                FrostyMessageBox.Show("Please select a type", "Frosty Editor");
                return;
            }
            if (tmp.Contains("//"))
            {
                FrostyMessageBox.Show("Name of asset is invalid", "Frosty Editor");
                return;
            }

            SelectedName = tmp;
            SelectedPath = pathSelector.SelectedPath;
            DialogResult = true;
            Close();
        }

        private void FrostyDockableWindow_FrostyLoaded(object sender, EventArgs e)
        {
        }

        private void ClassSelector_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
        }

        private void TypeButton_Click(object sender, RoutedEventArgs e)
        {
            ClassSelector win = new ClassSelector(TypeLibrary.GetTypes("Asset"), allowAssets: true);
            if (win.ShowDialog() == true)
            {
                Type selectedType = win.SelectedClass;
                if (selectedType != null)
                {
                    SelectedType = selectedType;
                    assetTypeTextBox.Text = selectedType.Name;
                }
            }
        }
    }
}