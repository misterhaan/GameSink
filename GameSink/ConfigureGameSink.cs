using System;
using System.Reflection;
using System.Windows.Forms;

namespace au.Applications.GameSink.UI {
  /// <summary>
  /// GameSink configuration form.  Changes a copy of the GameSink settings, so
  /// to apply changes it is necessary to set the active settings to the
  /// Settings property and then set any *Settings properties as subsettings.
  /// </summary>
  public partial class ConfigureGameSink : Form, iNeedSettings {
    private Settings _settings;
    private UiSettings _uiSettings;
    private bool _originalShowCloudGames;

    /// <summary>
    /// GameSink settings.
    /// </summary>
    public Settings Settings {
      get { return _settings; }
      set {
        _settings = new Settings(value);
        if(_settings.SinkPathExists)
          _fnbSinkPath.FolderFullName = _settings.SinkPath;
        UiSettings = (UiSettings)value.GetSubSettings(typeof(UiSettings), true);
      }
    }

    /// <summary>
    /// GameSink UI settings.
    /// </summary>
    public UiSettings UiSettings {
      get { return _uiSettings; }
      private set {
        _uiSettings = new UiSettings(value);
        _chkShowCloudGames.Checked = _originalShowCloudGames = _uiSettings.ShowCloudGames;
      }
    }

    /// <summary>
    /// Whether the game list has been changed.
    /// </summary>
    public bool GameListChanged {
      get;
      private set;
    }

    /// <summary>
    /// Whether the setting for showing cloud games has been changed.
    /// </summary>
    public bool ShowCloudGamesChanged {
      get { return _originalShowCloudGames == _chkShowCloudGames.Checked; }
    }

    /// <summary>
    /// Create a new configuration form with a copy of the specified settings.
    /// </summary>
    /// <param name="settings">Settings to copy for editing.</param>
    public ConfigureGameSink(Settings settings) {
      InitializeComponent();
      Settings = settings;
      LoadGameList();
      _fnbExe.BasePath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
    }

    /// <summary>
    /// Load available games to the dropdown list and configured games to the ListView.
    /// </summary>
    private void LoadGameList() {
      _cmbGame.Items.Clear();
      _lvGames.Items.Clear();
      Assembly lib = Assembly.GetAssembly(typeof(Settings));
      foreach(Type type in lib.GetTypes()) {
        object[] attr = type.GetCustomAttributes(typeof(NonDiscoverable), false);
        if(attr.Length > 0) {
          _cmbGame.Items.Add(new GameItem(attr[0] as NonDiscoverable, type));
          if(Settings.NonDiscoverableGames.ContainsKey(type.FullName)) {
            _lvGames.Items.Add(new ListViewItem(new string[] { ((NonDiscoverable)attr[0]).Name, Settings.NonDiscoverableGames[type.FullName] })).Tag = type.FullName;
          }
        }
      }
      GameListChanged = false;
    }

    /// <summary>
    /// Add the entered game to the list and clear the fields.
    /// </summary>
    private void AddGame() {
      GameItem game = (GameItem)_cmbGame.SelectedItem;
      if(Settings.NonDiscoverableGames.ContainsKey(game.Type.FullName)) {
        Settings.NonDiscoverableGames.Remove(game.Type.FullName);
        for(int i = 0; i < _lvGames.Items.Count; i++)
          if(game.Type.FullName.Equals(_lvGames.Items[i].Tag)) {
            _lvGames.Items.RemoveAt(i);
            break;
          }
      }
      Settings.NonDiscoverableGames.Add(game.Type.FullName, _fnbExe.FileFullname);
      _lvGames.Items.Add(new ListViewItem(new string[] { game.Attr.Name, _fnbExe.FileFullname })).Tag = game.Type.FullName;
      GameListChanged = true;
      _fnbExe.FileFullname = "";
      _cmbGame.SelectedItem = null;
    }

    /// <summary>
    /// Remove all selected games from the ListView and the settings.
    /// Marks GameListChanged true.
    /// </summary>
    private void RemoveSelectedGames() {
      while(_lvGames.SelectedItems.Count > 0) {
        Settings.NonDiscoverableGames.Remove(_lvGames.SelectedItems[0].Tag.ToString());
        _lvGames.Items.Remove(_lvGames.SelectedItems[0]);
      }
      GameListChanged = true;
    }

    #region event handlers
    private void _fnbSinkPath_Changed(object sender) {
      _settings.SinkPath = _fnbSinkPath.FolderFullName;
    }

    // Enable exe field and bring in filename from list if selected game was already in the list.
    private void _cmbGame_SelectedIndexChanged(object sender, EventArgs e) {
      if(_fnbExe.Enabled = _cmbGame.SelectedItem != null) {
        _fnbExe.Filter = "|" + ((GameItem)_cmbGame.SelectedItem).Attr.ExeFile;
        GameItem game = (GameItem)_cmbGame.SelectedItem;
        if(Settings.NonDiscoverableGames.ContainsKey(game.Type.FullName))
          _fnbExe.FileFullname = Settings.NonDiscoverableGames[game.Type.FullName];
      }
    }

    private void _fnbExe_Changed(object sender) {
      _btnAdd.Enabled = _fnbExe.FileExists;
    }

    private void _btnAdd_Click(object sender, EventArgs e) {
      AddGame();
    }

    private void _lvGames_KeyUp(object sender, KeyEventArgs e) {
      if(e.KeyCode == Keys.Delete)
        RemoveSelectedGames();
    }

    private void _chkShowCloudGames_CheckedChanged(object sender, System.EventArgs e) {
      _uiSettings.ShowCloudGames = _chkShowCloudGames.Checked;
    }
    #endregion event handlers

    #region subtypes
    private struct GameItem : IComparable {
      public NonDiscoverable Attr;
      public Type Type;

      public GameItem(NonDiscoverable attr, Type type) {
        Attr = attr;
        Type = type;
      }

      public override string ToString() {
        return Attr == null ? "" : Attr.Name;
      }

      public int CompareTo(object obj) {
        if(obj is GameItem)
          return CompareTo((GameItem)obj);
        return 1;
      }

      public int CompareTo(GameItem gameItem) {
        if(Attr == null)
          return -1;
        if(gameItem.Attr == null)
          return 1;
        return Attr.Name.CompareTo(gameItem.Attr.Name);
      }
    }
    #endregion subtypes
  }
}
