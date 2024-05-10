# ShadDev.Core FOR .NET Core
Contient la librairie WPF pour la création rapide d'applications sous WPF avec MahApps et la gestion commune de toutes les apps ShadCanard

A ajouter à un projet .NET (Framework ou Core)

## Getting Started
Dans App.xaml.cs ajouter

```cs
protected override void OnStartup(StartupEventArgs e)
{
    Instance.GetInstance().SetSettings<CustomSettings>();
    Instance.GetInstance().SetSourceHelper(new SourceHelperBase());
    Instance.GetInstance().CreateRepository<CustomObject>();
    Instance.GetInstance().Init(this);
    base.OnStartup(e);
}
```

```CustomSettings``` doit être Sérializable et hériter de AppSettings

```CustomObject``` est un objet Sérializable implémentant l'attribut ```FilePath```. 
L'attribut ```FilePathAttribute``` permet de définir l'emplacement de stockage du répertoire de données :
- Le joker ```{DATA}\``` permet de stocker les données le dossier ```/Data``` de l'application
- Le joker ```{ROOT}\``` permet de cibler le dossier racine de l'application (soit ```\```).

Dans App.xaml, ajouter :
```xml
<ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
        <!-- MahApps.Metro resource dictionaries. Make sure that all file names are Case Sensitive! -->
        <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Controls.xaml" />
        <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Fonts.xaml" />
        <!-- Theme setting -->
        <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Themes/Light.Blue.xaml" />
    </ResourceDictionary.MergedDictionaries>
</ResourceDictionary>
```

Dans MainWindow.xaml, changer 
```xml
<Window>
    ...
</Window>
```
en
```xml
<mah:MetroWindow
    xmlns:mah="http://metro.mahapps.com/winfx/xaml/controls"
    ...
    >
</mah:MetroWindow>
```

Dans MainWindow.xaml.cs, changer 
```cs
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
```
en
```cs
    public partial class MainWindow : MetroWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            Instance.GetInstance().SetMainWindow(this);
            this.Content = Instance.GetInstance().GetFragment<MainFragment>();
        }
    }
```

``` MainFragment ``` est un UserControl contenant l'affichage de base de la fenêtre.



# ShadDev.Core

<table>
<tbody>
<tr>
<td><a href="#filepathattribute">FilePathAttribute</a></td>
<td><a href="#consolefragment">ConsoleFragment</a></td>
</tr>
<tr>
<td><a href="#settingsfragment">SettingsFragment</a></td>
<td><a href="#appsettings">AppSettings</a></td>
</tr>
<tr>
<td><a href="#disposablewindowattribute">DisposableWindowAttribute</a></td>
<td><a href="#disposewindowattribute">DisposeWindowAttribute</a></td>
</tr>
<tr>
<td><a href="#fatalexceptionattribute">FatalExceptionAttribute</a></td>
<td><a href="#repositoryattribute">RepositoryAttribute</a></td>
</tr>
<tr>
<td><a href="#settingsattribute">SettingsAttribute</a></td>
<td><a href="#bindablebase">BindableBase</a></td>
</tr>
<tr>
<td><a href="#categorysettings">CategorySettings</a></td>
<td><a href="#alreadyinitializedexception">AlreadyInitializedException</a></td>
</tr>
<tr>
<td><a href="#alreadyinitializedexception\`1">AlreadyInitializedException\`1</a></td>
<td><a href="#notinitializedexception\`1">NotInitializedException\`1</a></td>
</tr>
<tr>
<td><a href="#filedialoghelper">FileDialogHelper</a></td>
<td><a href="#irepository">IRepository</a></td>
</tr>
<tr>
<td><a href="#isearchable">ISearchable</a></td>
<td><a href="#repository\`1">Repository\`1</a></td>
</tr>
<tr>
<td><a href="#repositoryeventargs">RepositoryEventArgs</a></td>
<td><a href="#repositoryeventtype">RepositoryEventType</a></td>
</tr>
<tr>
<td><a href="#serializerhelper">SerializerHelper</a></td>
<td><a href="#resources">Resources</a></td>
</tr>
<tr>
<td><a href="#searchbox">SearchBox</a></td>
<td><a href="#extensions">Extensions</a></td>
</tr>
<tr>
<td><a href="#instance">Instance</a></td>
<td><a href="#sourcehelperbase">SourceHelperBase</a></td>
</tr>
</tbody>
</table>


## FilePathAttribute

Use this to register a serialized file the path of the file to generate. Is dynamic. Use {ROOT}\ to set to exe BaseDirectory. Use {DATA}\ to set to the Root's Data directory


## ConsoleFragment

Logique d'interaction pour ConsoleFragment.xaml

ConsoleFragment

### InitializeComponent

InitializeComponent


## SettingsFragment

Logique d'interaction pour MainSettingsFragment.xaml

SettingsFragment

### _settings

Application Settings

### InitializeComponent

InitializeComponent

### LoadEventElements

Will load events for editing

### LoadLogicalElements

Will load every logical element in registered <a href="#shaddev.core.infrastructure.appsettings">ShadDev.Core.Infrastructure.AppSettings</a>

### LoadVisualElements(controlDictionnary)

Will load the grid with generated controls

| Name | Description |
| ---- | ----------- |
| controlDictionnary | *System.Collections.Generic.Dictionary{System.String*<br> |

### SaveAndReloadParameters(sender, e)

Will save and reload the parameters

| Name | Description |
| ---- | ----------- |
| sender | *System.Object*<br> |
| e | *System.Windows.RoutedEventArgs*<br> |

### SettingsUpdatedEvent

Events that occurs when a setting is updated


## AppSettings

Application's default settings. Only contains App Theme's value, Start Minimized and a method to open logs. Will generate a <a href="#shaddev.core.flyouts.settingsfragment">ShadDev.Core.Flyouts.SettingsFragment</a> fragment to load in app according to attributes

### AppColor

App's current Accent color

### DarkMode

Is the app in DarkMode ?

### DebugMode

Is the app starting minimized ?

### OpenLogs

Opens Logs folder

### Save

Saves the Settings

### StartAsMinimized

Is the app starting minimized ?


## DisposableWindowAttribute

Defines the width and the height of a Generic Window

### Height

Desired Height

### StartupLocation

Window Startup Location

### Title

Window Title

### Width

Desired Width


## DisposeWindowAttribute

Use this attribute when a window must not be stored (and therefore be destroyed when closed)


## FatalExceptionAttribute

Sets the attribute to shutdown the app


## RepositoryAttribute

Sets a class as a repository


## SettingsAttribute

Sets a setting in AppSettings.

### Constructor(controlType, category, ControlName, sourceHelperGetter)

Registers a parameter to generate a control

| Name | Description |
| ---- | ----------- |
| controlType | *System.Type*<br>Type of control to generate |
| category | *System.String*<br>Category to sort the control |
| ControlName | *System.String*<br>Overrides a Control name. Will use Property Name if not set. |
| sourceHelperGetter | *System.String*<br><a href="#system.componentmodel.descriptionattribute">System.ComponentModel.DescriptionAttribute</a> of a SourceHelper (links a loaded list as a source). |

### Category

Category to register the Control. "General" by default.

### Control

Generated Control


## BindableBase

Implementation of <a href="#system.componentmodel.inotifypropertychanged">System.ComponentModel.INotifyPropertyChanged</a> to simplify models.

### OnPropertyChanged(propertyName)

Notifies listeners that a property value has changed.

| Name | Description |
| ---- | ----------- |
| propertyName | *System.String*<br>Name of the property used to notify listeners. This value is optional and can be provided automatically when invoked from compilers that support <a href="#system.runtime.compilerservices.callermembernameattribute">System.Runtime.CompilerServices.CallerMemberNameAttribute</a>. |

### PropertyChanged

Multicast event for property change notifications.

### SetProperty\`\`1(storage, value, propertyName)

Checks if a property already matches a desired value. Sets the property and notifies listeners only when necessary.

#### Type Parameters

- T - Type of the property.

| Name | Description |
| ---- | ----------- |
| storage | *\`\`0@*<br>Reference to a property with both getter and setter. |
| value | *\`\`0*<br>Desired value for the property. |
| propertyName | *System.String*<br>Name of the property used to notify listeners. This value is optional and can be provided automatically when invoked from compilers that support CallerMemberName. |

#### Returns

True if the value was changed, false if the existing value matched the desired value.


## CategorySettings

Stores a setting value to initialize <a href="#shaddev.core.flyouts.settingsfragment">ShadDev.Core.Flyouts.SettingsFragment</a>

### controlDescription

Label of the setting to load

### controlValue

Default or loaded value of the setting

### userControl

UserControl to load for the setting


## AlreadyInitializedException

Throws an Already Initialized Exception


## AlreadyInitializedException\`1

Throws an already initialized error of type. [FATAL] Will shutdown the app.

#### Type Parameters

- T - Type already initialized


## NotInitializedException\`1

Throws a not initialized error of type. [FATAL] Will shutdown the app.

#### Type Parameters

- T - Type already initialized


## FileDialogHelper

Helper for FileDialogs

### GetImageFilter

Get a Filter for FileDialog for Images based on Codecs.

#### Returns

String with Codec formatted in OFD/SFD Filter


## IRepository

Interface for repositories.

### RepositoryEditedEvent

Event that triggers when there is a modification in the event list

### SaveEdit

Save Method


## ISearchable

Interface for searchable objects in repository

### ByID(ID)

Does the object have this ID ?

| Name | Description |
| ---- | ----------- |
| ID | *System.Object*<br> |

#### Returns



### Search(wordToSearch)

Is the object containing searched values ?

| Name | Description |
| ---- | ----------- |
| wordToSearch | *System.String*<br> |

#### Returns




## Repository\`1

Generic repository

#### Type Parameters

- T - Type of class to be used in the repository

### _list

List of T

### Add(toAdd)

Adds an object to the Repository. Triggers RepositoryEditedEvent

| Name | Description |
| ---- | ----------- |
| toAdd | *\`0*<br>Object to add |

### Add(toAdd)

Adds a collection of objects to the Repository. Triggers RepositoryEditedEvent

| Name | Description |
| ---- | ----------- |
| toAdd | *System.Collections.Generic.ICollection{\`0}*<br>List of objects to Add |

### AddRange(listToAdd)

Adds a range of elements. Triggers RepositoryEditedEvent

| Name | Description |
| ---- | ----------- |
| listToAdd | *System.Collections.Generic.List{\`0}*<br>Elements to add |

### ByID(ID)

Searches an object by its ID

| Name | Description |
| ---- | ----------- |
| ID | *System.Object*<br> |

#### Returns



### List

Returns a list of <a href="#t">T</a>

#### Returns



### Load

Loads the repository

#### Returns



### Remove(toRemove)

Removes an object from the Repository. Triggers RepositoryEditedEvent

| Name | Description |
| ---- | ----------- |
| toRemove | *\`0*<br>Object to remove |

### Remove(toRemove)

Removes a collection of items from the Repository. Triggers RepositoryEditedEvent

| Name | Description |
| ---- | ----------- |
| toRemove | *System.Collections.Generic.ICollection{\`0}*<br>List of objects to remove |

### RepositoryEditedEvent

Event that occurs when the Repository is Updated (Edit, Remove, Add)

### Save

Saves the repository

### SaveEdit

Saves the Repository when there's an edition. Triggers RepositoryEditedEvent

### Search(SearchString, Separator)

Searches within the objects

| Name | Description |
| ---- | ----------- |
| SearchString | *System.String*<br> |
| Separator | *System.Char*<br> |

#### Returns




## RepositoryEventArgs

Args of a Repository Event

### Constructor(repository, eventType)

Raising constructor

| Name | Description |
| ---- | ----------- |
| repository | *ShadDev.Core.Infrastructure.IRepository*<br>Repository Raising |
| eventType | *ShadDev.Core.Infrastructure.RepositoryEventType*<br>Event Raising |

### EventType

Type of event that raised

### Repository

Repository raising the event


## RepositoryEventType

Type of event raised from Repository

### ADD

Something has been added to the Repository

### EDIT

Something has been edited on the Repository

### REMOVE

Something has been removed from the Repository


## SerializerHelper

Serialization Helper. Used in saving Files and repositories

### Load\`\`1(path)

Loads an object of type <a href="#t">T</a>. Will return null if nothing to load.

#### Type Parameters

- T - Type of object to load

| Name | Description |
| ---- | ----------- |
| path | *System.String*<br>Path to load. Can be null if object's class is provided with <a href="#filepathattribute">FilePathAttribute</a> |

#### Returns



### LoadBinary\`\`1(path)

Loads an object of type <a href="#t">T</a>. Will return null if nothing to load.

#### Type Parameters

- T - Type of object to load

| Name | Description |
| ---- | ----------- |
| path | *System.String*<br>Path to load. Can be null if object's class is provided with <a href="#filepathattribute">FilePathAttribute</a> |

#### Returns



### LoadFromString\`\`1(XmlString)

Loads object from a XML String

#### Type Parameters

- T - 

| Name | Description |
| ---- | ----------- |
| XmlString | *System.String*<br> |

#### Returns



### Save(toSave, path)

Saves an object. Will search for a <a href="#filepathattribute">FilePathAttribute</a> if no path provided

| Name | Description |
| ---- | ----------- |
| toSave | *System.Object*<br>Object to save |
| path | *System.String*<br>File to create. Can be null if object's class is provided with <a href="#filepathattribute">FilePathAttribute</a> |

### SaveToString(toSave)

Saves object to a XML String

| Name | Description |
| ---- | ----------- |
| toSave | *System.Object*<br> |

#### Returns



### ShadDev.Core.Infrastructure.StoredData.IsImage

Returns true if the StoredData is an Image (for later conversion)

#### Returns

True : The Stored Data is an Image

### ShadDev.Core.Infrastructure.StoredData.LoadFile

Creates a file in the Temp Folder and returns the object Path

#### Returns



### ShadDev.Core.Infrastructure.StoredData.SaveFile(FileName)

Serialize a file into byte array of this object

| Name | Description |
| ---- | ----------- |
| FileName | *System.String*<br> |


## Resources

Une classe de ressource fortement typée destinée, entre autres, à la consultation des chaînes localisées.

### AbandonModificationContent

Recherche une chaîne localisée semblable à You are about to abandon modifications. Are you sure ?.

### AbandonModificationTitle

Recherche une chaîne localisée semblable à Abandon Modifications.

### Add

Recherche une chaîne localisée semblable à Add.

### AllFiles

Recherche une chaîne localisée semblable à All files.

### AppColor

Recherche une chaîne localisée semblable à Current Color.

### Archive

Recherche une chaîne localisée semblable à Archive.

### Browse

Recherche une chaîne localisée semblable à Browse.

### Cancel

Recherche une chaîne localisée semblable à Cancel.

### Console

Recherche une chaîne localisée semblable à Console.

### Create

Recherche une chaîne localisée semblable à Create.

### Culture

Remplace la propriété CurrentUICulture du thread actuel pour toutes les recherches de ressources à l'aide de cette classe de ressource fortement typée.

### DarkMode

Recherche une chaîne localisée semblable à Dark Mode.

### DebugMode

Recherche une chaîne localisée semblable à Debug Mode.

### Delete

Recherche une chaîne localisée semblable à Delete.

### DeleteMessage

Recherche une chaîne localisée semblable à You are about to delete {0}. Are you sure ?.

### Edit

Recherche une chaîne localisée semblable à Edit.

### FileFilter

Recherche une chaîne localisée semblable à {0} File.

### LogLevel

Recherche une chaîne localisée semblable à Log Level.

### MultipleDeleteTitle

Recherche une chaîne localisée semblable à Delete multiple.

### New

Recherche une chaîne localisée semblable à New.

### No

Recherche une chaîne localisée semblable à No.

### NoData

Recherche une chaîne localisée semblable à No Data.

### OK

Recherche une chaîne localisée semblable à OK.

### OpenLogs

Recherche une chaîne localisée semblable à Open Logs.

### Parameters

Recherche une chaîne localisée semblable à Parameters.

### Quit

Recherche une chaîne localisée semblable à Quit.

### ResourceManager

Retourne l'instance ResourceManager mise en cache utilisée par cette classe.

### Retry

Recherche une chaîne localisée semblable à Retry.

### Save

Recherche une chaîne localisée semblable à Save.

### Search

Recherche une chaîne localisée semblable à Search.

### Send_Anonymous_Log

Recherche une chaîne localisée semblable à Send anonymous log.

### SingleDeleteTitle

Recherche une chaîne localisée semblable à Delete item.

### StartAsMinimized

Recherche une chaîne localisée semblable à Start minimized.

### View

Recherche une chaîne localisée semblable à View.

### Yes

Recherche une chaîne localisée semblable à Yes.


## SearchBox

Logique d'interaction pour SearchBox.xaml

SearchBox

### InitializeComponent

InitializeComponent


## Extensions

Generic method extension for the Core project

### As\`\`1(obj)

Casts the object as T

#### Type Parameters

- T - Type to cast in

| Name | Description |
| ---- | ----------- |
| obj | *System.Object*<br> |

#### Returns



### AsBitmapImage(Data)

Deserialize a byte array into a Bitmap Image

| Name | Description |
| ---- | ----------- |
| Data | *System.Byte[]*<br> |

#### Returns



### CheckError(obj)

Check Error and return message if raised

| Name | Description |
| ---- | ----------- |
| obj | *System.Object*<br> |

#### Returns



### ContainsAttribute\`\`1(type)

Does the Type contains the Attribute T

#### Type Parameters

- T - 

| Name | Description |
| ---- | ----------- |
| type | *System.Type*<br> |

#### Returns



### CropString(inString, length)

Crops a string if given length is overpassed

| Name | Description |
| ---- | ----------- |
| inString | *System.String*<br>Given String |
| length | *System.Int32*<br>Length needed |

#### Returns



### Description(obj)

Returns description

| Name | Description |
| ---- | ----------- |
| obj | *System.Object*<br> |

#### Returns



### DeserializeFile(Data, filePath)

Deserialize a file from a Byte Array

| Name | Description |
| ---- | ----------- |
| Data | *System.Byte[]*<br>Byte Array to unserialize |
| filePath | *System.String*<br>Destination's FilePath |

### DiscardChanges(inUC)

Generic popup to Discard changes

| Name | Description |
| ---- | ----------- |
| inUC | *System.Windows.FrameworkElement*<br>UserControl to call from |

#### Returns



### FindFirstParent\`\`1(depObj)

Recursively returns the first parent of the given type. Returns null if not found

#### Type Parameters

- T - Type to search

| Name | Description |
| ---- | ----------- |
| depObj | *System.Windows.DependencyObject*<br>Object to search from |

#### Returns



### FindLogicalChild\`\`1(depObj)

Returns the first child of a <a href="#windows.dependencyobject">Windows.DependencyObject</a>

#### Type Parameters

- T - Type of <a href="#windows.dependencyobject">Windows.DependencyObject</a> to return

| Name | Description |
| ---- | ----------- |
| depObj | *System.Windows.DependencyObject*<br><a href="#windows.dependencyobject">Windows.DependencyObject</a> to search in |

#### Returns



### FindLogicalChildren\`\`1(depObj)

Returns every logical children of a <a href="#windows.dependencyobject">Windows.DependencyObject</a>.

#### Type Parameters

- T - Type of <a href="#windows.dependencyobject">Windows.DependencyObject</a> to load

| Name | Description |
| ---- | ----------- |
| depObj | *System.Windows.DependencyObject*<br><a href="#windows.dependencyobject">Windows.DependencyObject</a> to search in |

#### Returns



### GetAsXml(inType)

Returns the <a href="#filepathattribute">FilePathAttribute</a>'s Path attribute of a type if one.

| Name | Description |
| ---- | ----------- |
| inType | *System.Type*<br>Type to load |

#### Returns



### GetFilePath(inType)

Returns the <a href="#filepathattribute">FilePathAttribute</a>'s Path attribute of a type if one.

| Name | Description |
| ---- | ----------- |
| inType | *System.Type*<br>Type to load |

#### Returns



### GetFirstDayOfMonth(date)

Returns the first day of the month from the given date

| Name | Description |
| ---- | ----------- |
| date | *System.DateTime*<br> |

#### Returns



### GetFirstDayOfWeek(date)

Returns the first day in week for a given DateTime based on current culture

| Name | Description |
| ---- | ----------- |
| date | *System.DateTime*<br>Date to get first day of week from |

#### Returns



### GetFirstDayOfYear(date)

Returns the first day of the year from the given date

| Name | Description |
| ---- | ----------- |
| date | *System.DateTime*<br> |

#### Returns



### GetLastDayOfMonth(date)

Returns the last day of the month from the given date

| Name | Description |
| ---- | ----------- |
| date | *System.DateTime*<br> |

#### Returns



### GetLastDayOfWeek(date)

Returns the last day of week from a given DateTime based on current culture

| Name | Description |
| ---- | ----------- |
| date | *System.DateTime*<br>Date to get last day of week from |

#### Returns



### GetLastDayOfYear(date)

Returns the last day of the year from the given date

| Name | Description |
| ---- | ----------- |
| date | *System.DateTime*<br> |

#### Returns



### GetWeekOfYear(date)

Returns the Week number based on current culture

| Name | Description |
| ---- | ----------- |
| date | *System.DateTime*<br>Date to get the Week number from |

#### Returns



### GetWindow(inUc)

Returns the MetroWindow containing the UserControl

| Name | Description |
| ---- | ----------- |
| inUc | *System.Windows.FrameworkElement*<br>UserControl to search window from |

#### Returns



### InitValue(inSettings)

Inits a <a href="#shaddev.core.infrastructure.categorysettings">ShadDev.Core.Infrastructure.CategorySettings</a> control

| Name | Description |
| ---- | ----------- |
| inSettings | *ShadDev.Core.Infrastructure.CategorySettings*<br><a href="#shaddev.core.infrastructure.categorysettings">ShadDev.Core.Infrastructure.CategorySettings</a> to initialize |

### Is(targetType, obj)

Recursive type to check Base Type

| Name | Description |
| ---- | ----------- |
| targetType | *System.Object*<br>Type to investigate |
| obj | *System.Type*<br>Object to check |

#### Returns



### Is(type, targetType)

Recursive type to check Base Type

| Name | Description |
| ---- | ----------- |
| type | *System.Type*<br>Type to investigate |
| targetType | *System.Type*<br>Type to check |

#### Returns



### Is\`\`1(obj)

Recursive type to check Base Type

| Name | Description |
| ---- | ----------- |
| obj | *System.Object*<br>Object to check |

#### Returns



### Is\`\`1(type)

Recursive type to check Base Type

| Name | Description |
| ---- | ----------- |
| type | *System.Type*<br>Type to Check |

#### Returns



### IsAfter(inDateTime, toCompare)

Returns true if a DateTime is after this DateTime

| Name | Description |
| ---- | ----------- |
| inDateTime | *System.DateTime*<br>This DateTime |
| toCompare | *System.DateTime*<br>DateTime to compare |

#### Returns



### IsBefore(inDateTime, toCompare)

Returns true if a DateTime is before this DateTime

| Name | Description |
| ---- | ----------- |
| inDateTime | *System.DateTime*<br>This DateTime |
| toCompare | *System.DateTime*<br>DateTime to compare |

#### Returns



### LocalizedDescription(obj)

Returns the Localized Description

| Name | Description |
| ---- | ----------- |
| obj | *System.Enum*<br> |

#### Returns



### NextOccurence(startDate, nextDayOccurence)

Gets next day occurence of

| Name | Description |
| ---- | ----------- |
| startDate | *System.DateTime*<br> |
| nextDayOccurence | *System.DayOfWeek*<br> |

#### Returns



### ParseEnum\`\`1(Type)

Parse enum from Enum Value in string

#### Type Parameters

- T - 

| Name | Description |
| ---- | ----------- |
| Type | *System.String*<br> |

#### Returns



### ParseEnumFromDescription\`\`1(value)

Returns Enumeration from its description

#### Type Parameters

- T - 

| Name | Description |
| ---- | ----------- |
| value | *System.String*<br> |

#### Returns



### Serialize(bi)

Serialize a bitmap image as an byte array

| Name | Description |
| ---- | ----------- |
| bi | *System.Windows.Media.Imaging.BitmapImage*<br>Bitmap Image to Serialize |

#### Returns



### SerializeFile(filePath)

Serialize a file into Byte Array

| Name | Description |
| ---- | ----------- |
| filePath | *System.String*<br>Origin File's path |

#### Returns



### SetContent\`\`1(depObj, args)

Sets T in

#### Type Parameters

- T - 

| Name | Description |
| ---- | ----------- |
| depObj | *System.Windows.Controls.UserControl*<br> |
| args | *System.Object[]*<br> |

### ShowInput(inUc, Title, Message)

Shows an input message in the containing window

| Name | Description |
| ---- | ----------- |
| inUc | *System.Windows.FrameworkElement*<br> |
| Title | *System.String*<br> |
| Message | *System.String*<br> |

#### Returns



### ShowMessage(inUc, Title, Message, Buttons)

Shows a message asynchronously in the containing Window

| Name | Description |
| ---- | ----------- |
| inUc | *System.Windows.FrameworkElement*<br> |
| Title | *System.String*<br> |
| Message | *System.String*<br> |
| Buttons | *System.Windows.MessageBoxButton*<br> |

#### Returns



### ShowPassword(inUc, Title, Message)

Shows an input message in the containing window

| Name | Description |
| ---- | ----------- |
| inUc | *System.Windows.FrameworkElement*<br> |
| Title | *System.String*<br> |
| Message | *System.String*<br> |

#### Returns




## Instance

Singleton instance of the application

### CreateRepository(inTypes)

Creates reposotories of given types

| Name | Description |
| ---- | ----------- |
| inTypes | *System.Type[]*<br>Types to create |

### CreateRepository\`\`1

Creates a repository of type T.

#### Type Parameters

- T - The type. Must implement <a href="#filepathattribute">FilePathAttribute</a> and <a href="#serializableattribute">SerializableAttribute</a> Attribute

### CurrentTheme

Returns current theme accotrding to <a href="#shaddev.core.infrastructure.appsettings">ShadDev.Core.Infrastructure.AppSettings</a> values (<a href="#shaddev.core.infrastructure.appsettings.appcolor">ShadDev.Core.Infrastructure.AppSettings.AppColor</a> and <a href="#shaddev.core.infrastructure.appsettings.darkmode">ShadDev.Core.Infrastructure.AppSettings.DarkMode</a>)

### GetApp

Returns current implemented and initialized <a href="#windows.application">Windows.Application</a> class.

#### Returns



### GetFlyoutControl

Returns the <a href="#mahapps.metro.controls.flyoutscontrol">MahApps.Metro.Controls.FlyoutsControl</a>. Throws an <a href="#shaddev.core.infrastructure.exceptions.notinitializedexception\`1">ShadDev.Core.Infrastructure.Exceptions.NotInitializedException\`1</a> if not initialized first with <a href="#instance.setflyoutcontrol(mahapps.metro.controls.flyoutscontrol)">Instance.SetFlyoutControl(MahApps.Metro.Controls.FlyoutsControl)</a> method.

#### Returns



### GetFragment\`\`1(args)

Returns a fragment from Generic. Creates it if not already initialized in.

#### Type Parameters

- T - Fragment Type. Must inherit <a href="#windows.controls.usercontrol">Windows.Controls.UserControl</a>

| Name | Description |
| ---- | ----------- |
| args | *System.Object[]*<br>Fragment Arguments. Will always regenerate fragment if not null |

#### Returns



### GetInstance

Returns Singleton

#### Returns



### GetLocalizedStringFromKey(resourceKey)

Returns a localized value from Resources

| Name | Description |
| ---- | ----------- |
| resourceKey | *System.String*<br> |

#### Returns



### GetRepository\`\`1

Returns a registered repository. Returns null if none or not initialized.

#### Type Parameters

- T - Repository Type.

#### Returns



### GetSettings

Tries to load settings. Will load default settings if <a href="#instance.setsettings\`\`1">Instance.SetSettings\`\`1</a> hasn't been called yet.

#### Returns



### GetSourceHelper

Returns SourceHelper registered File. Must implement <a href="#sourcehelperbase">SourceHelperBase</a>.

#### Returns



### GetWindow\`\`1(args)

Returns a window from Generic. Creates it if not already initialized in.

#### Type Parameters

- T - Window Type. Must inherit <a href="#windows.window">Windows.Window</a>

| Name | Description |
| ---- | ----------- |
| args | *System.Object[]*<br>Window Arguments. Will always regenerate window if not null |

#### Returns



### GetWindow\`\`2(args)

Loads a Window from Generic, replaces its content by a Fragment with arguments from Generic

#### Type Parameters

- TWin - Window type
- TFrag - Fragment type to load in Window

| Name | Description |
| ---- | ----------- |
| args | *System.Boolean*<br>Fragment Args |

#### Returns



### Init(app)

Inits the Singleton Core.

| Name | Description |
| ---- | ----------- |
| app | *System.Windows.Application*<br>Current app. Must inherit <a href="#windows.application">Windows.Application</a> |

### Log(level, toLog, e)

Registers a log

| Name | Description |
| ---- | ----------- |
| level | *NLog.LogLevel*<br><a href="#nlog.loglevel">NLog.LogLevel</a> of the log |
| toLog | *System.Object*<br>Object to log. Will be serialized to string using <a href="#object.tostring">Object.ToString</a> method |
| e | *System.Exception*<br>(Facultative) <a href="#exception">Exception</a> to log |

### Log(Level, ToLog, Exception)

Registers a log

| Name | Description |
| ---- | ----------- |
| Level | *System.String*<br>Level of log |
| ToLog | *System.Object*<br>Object to log |
| Exception | *System.Exception*<br>Exception if any |

### OpenFlyout\`\`1(pos, Header, args)

Will load a <a href="#mahapps.metro.controls.flyout">MahApps.Metro.Controls.Flyout</a> with given Fragment type using <a href="#instance.getfragment\`\`1(system.object[])">Instance.GetFragment\`\`1(System.Object[])</a>. Opens or closes (if already opened) it afterwards.

#### Type Parameters

- T - Fragment type to load in the flyout

| Name | Description |
| ---- | ----------- |
| pos | *MahApps.Metro.Controls.Position*<br>Flyout position |
| Header | *System.String*<br>Flyout Header |
| args | *System.Boolean*<br>Fragment Arguments. Will always regenerate fragment if not null |

### RefreshTheme

Refreshes current app's theme according to what's in settings.

### SetFlyoutControl(flyctrl)

Sets the <a href="#mahapps.metro.controls.flyoutscontrol">MahApps.Metro.Controls.FlyoutsControl</a> of the current Application

| Name | Description |
| ---- | ----------- |
| flyctrl | *MahApps.Metro.Controls.FlyoutsControl*<br> |

### SetMainWindow(window)

Sets Main Window.

| Name | Description |
| ---- | ----------- |
| window | *System.Windows.Window*<br>App's Main Window |

### SetSettings\`\`1

Sets app's settings

#### Type Parameters

- T - AppSettings class. Must inherits <a href="#shaddev.core.infrastructure.appsettings">ShadDev.Core.Infrastructure.AppSettings</a>

### ShutdownApp

Will unload windows and fragments to allow shutting down the application


## SourceHelperBase

SourceHelper Base class. Contains object for list to load with <a href="#shaddev.core.infrastructure.attributes.settingsattribute">ShadDev.Core.Infrastructure.Attributes.SettingsAttribute</a> as a source.

### LogLevel

List of colors from Theme

### ThemeColorList

List of colors from Theme
