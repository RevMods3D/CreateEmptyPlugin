using CreateEmptyPlugin;
using Frosty.Core.Attributes;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

[assembly: ThemeInfo(
    ResourceDictionaryLocation.None, //where theme specific resource dictionaries are located
                                     //(used if a resource is not found in the page, 
                                     // or application resource dictionaries)
    ResourceDictionaryLocation.SourceAssembly //where the generic resource dictionary is located
                                              //(used if a resource is not found in the page, 
                                              // app, or any theme specific resource dictionaries)
)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("DA1A58C7-3CB3-49D4-8D80-F1C6174A703D")]

[assembly: PluginDisplayName("Create Empty file")]
[assembly: PluginAuthor("RevMods 3D")]
[assembly: PluginVersion("1.0.0.0")]

[assembly: RegisterDataExplorerContextMenu(typeof(CreateEmptyPluginExtension))]