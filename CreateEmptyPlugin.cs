using CreateEmptyPlugin.Windows;
using Frosty.Core;
using Frosty.Core.Controls;
using Frosty.Core.Windows;
using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.IO;
using FrostySdk.Managers.Entries;
using System;
using System.Windows.Media;

namespace CreateEmptyPlugin
{
    public class CreateEmptyPluginExtension : DataExplorerContextMenuExtension
    {
        public override string ContextItemName => "Create Blank";

        public override ImageSource Icon =>
            new ImageSourceConverter().ConvertFromString("pack://application:,,,/CreateEmptyPlugin;component/Images/CreateBlank.png") as ImageSource;

        public override RelayCommand ContextItemClicked => new RelayCommand((o) =>
        {
            CreateEmptyAssetWindow win = new CreateEmptyAssetWindow();
            if (win.ShowDialog() == false)
                return;

            string newName = (win.SelectedPath + "/" + win.SelectedName).Trim('/');
            Type selectedType = win.SelectedType;

            FrostyTaskWindow.Show("Creating new asset", "", (task) =>
            {
                CreateEmptyAsset(newName, selectedType);
            });

            App.EditorWindow.DataExplorer.RefreshAll();
        });

        private void CreateEmptyAsset(string newName, Type newType)
        {
            EbxAsset newAsset = new EbxAsset(TypeLibrary.CreateObject(newType.Name));
            newAsset.SetFileGuid(Guid.NewGuid());

            dynamic obj = newAsset.RootObject;
            obj.Name = newName;

            AssetClassGuid guid = new AssetClassGuid(
                Utils.GenerateDeterministicGuid(newAsset.Objects, (Type)obj.GetType(), newAsset.FileGuid), -1);
            obj.SetInstanceGuid(guid);

            EbxAssetEntry newEntry = App.AssetManager.AddEbx(newName, newAsset);
            newEntry.ModifiedEntry.DependentAssets.AddRange(newAsset.Dependencies);
        }
    }
}