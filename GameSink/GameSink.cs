using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;

namespace au.Applications.GameSink.UI {
  /// <summary>
  /// Main user interface of GameSink.
  /// </summary>
  public partial class GameSink : Form, iNeedSettings {
    /// <summary>
    /// Application entry point.
    /// </summary>
    [STAThread]
    public static void Main() {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);
      Application.Run(new GameSink());
    }

    /// <summary>
    /// Creates a new GameSink user interface.
    /// </summary>
    public GameSink() {
      Settings = new Settings();
      InitializeComponent();
      if(UiSettings.Size.Width > -1 && UiSettings.Size.Height > -1)
        Size = UiSettings.Size;
      if(UiSettings.Location.X == -1 && UiSettings.Location.Y == -1) {
        Rectangle desktop = Screen.GetWorkingArea(Location);
        Left = (desktop.Width - Width) / 2;
        Top = (desktop.Height - Height) / 2;
      } else
        Location = UiSettings.Location;
      WindowState = UiSettings.WindowState;
      if(UiSettings.NameColWidth > -1)
        _colName.Width = UiSettings.NameColWidth;
      if(UiSettings.ActiveColWidth > -1)
        _colActive.Width = UiSettings.ActiveColWidth;
      if(UiSettings.BackupColWidth > -1)
        _colBackup.Width = UiSettings.BackupColWidth;
    }

    /// <summary>
    /// GameSink settings.
    /// </summary>
    public Settings Settings { get; set; }

    /// <summary>
    /// GameSink UI settings.
    /// </summary>
    private UiSettings UiSettings {
      get {
        if(_uiSettings == null)
          _uiSettings = (UiSettings)Settings.GetSubSettings(typeof(UiSettings), true);
        return _uiSettings;
      }
    }
    private UiSettings _uiSettings = null;

    /// <summary>
    /// Group of all games GameSink knows about.
    /// </summary>
    private SinkGameGroup GameGroup {
      get {
        if(_gameGroup == null) {
          _gameGroup = new SinkGameGroup();
          _gameGroup.Settings = Settings;
        }
        return _gameGroup;
      }
    }
    private SinkGameGroup _gameGroup;

    /// <summary>
    /// GameSink backup / restore engine.
    /// </summary>
    private SinkEngine SinkEngine {
      get {
        if(_sinkEngine == null)
          _sinkEngine = new SinkEngine(Settings);
        return _sinkEngine;
      }
    }
    private SinkEngine _sinkEngine;

    /// <summary>
    /// Update the ListView with the list of games.
    /// </summary>
    private void FillGameList() {
      _lvGames.Items.Clear();
      _lvGames.Groups.Clear();
      while(_ilGameIcons.Images.Count > 1)
        _ilGameIcons.Images.RemoveAt(1);
      ListViewGroup lvg = new ListViewGroup("");
      FillGameList(GameGroup, lvg);
      _btnBackupMarked.Enabled = _btnRestoreMarked.Enabled = _lvGames.CheckedItems.Count > 0;
    }

    /// <summary>
    /// Update the ListView with the list of games in the specified group.
    /// </summary>
    /// <param name="group">Group to add</param>
    /// <param name="lvGroup">ListViewGroup to put games from this group in (or null for no group)</param>
    private void FillGameList(iGameGroup group, ListViewGroup lvGroup) {
      foreach(iSinkable game in group.Games) {
        if(game is iGameGroup) {
          ListViewGroup lvg = new ListViewGroup(game.Name);
          FillGameList((iGameGroup)game, lvg);
        } else if(UiSettings.ShowCloudGames || !(game is CloudGame))  // skip cloud games unless setting says to show them
          AddGame(game, lvGroup);
      }
    }

    /// <summary>
    /// Add a game to the ListView.
    /// </summary>
    /// <param name="game">Game to add</param>
    /// <param name="group">ListViewGroup the game should appear under</param>
    private void AddGame(iSinkable game, ListViewGroup group) {
      string[] data = new string[_lvGames.Columns.Count];
      data[_colName.Index] = game.Name;
      if(game is iGame)
        if(game is CloudGame)
          data[_colBackup.Index] = "No sink needed";
        else {
          GameStatus stat = SinkEngine.GetGameStatus((iGame)game);
          data[_colActive.Index] = stat.Active.ToString();
          data[_colBackup.Index] = stat.Backup.ToString();
          // TODO:  catch error or something
          _ilGameIcons.Images.Add(IconExtractor.ExtractSmall(((iGame)game).ExePath));
        }
      if(!_lvGames.Groups.Contains(group))
        _lvGames.Groups.Add(group);
      ListViewItem item = new ListViewItem(data, group);
      item.Tag = game;
      if(data[_colBackup.Index] == "No sink needed")
        item.ForeColor = SystemColors.GrayText;
      else if(Settings.CheckedGames.Contains(game.GetType().FullName))
        item.Checked = true;
      item.ImageIndex = game is CloudGame ? 0 : _ilGameIcons.Images.Count - 1;
      _lvGames.Items.Add(item);
    }

    /// <summary>
    /// Gets a list of games that are currently selected.
    /// </summary>
    /// <returns>List of games that are currently selected</returns>
    private List<iGame> GetSelectedGames() {
      List<iGame> games = new List<iGame>();
      foreach(ListViewItem item in _lvGames.CheckedItems)
        games.Add((iGame)item.Tag);
      return games;
    }

    /// <summary>
    /// Back up whichever games are selected.
    /// </summary>
    private void Backup() {
      if(!Settings.SinkPathExists)
        EditSettings();
      SinkEngine.BackupGames(GetSelectedGames());
      UpdateGameStatuses();
    }

    /// <summary>
    /// Back up the currently selected game.
    /// </summary>
    private void BackupOne() {
      if(!Settings.SinkPathExists)
        EditSettings();
      else if(_lvGames.SelectedItems.Count > 0) {
        ListViewItem item = _lvGames.SelectedItems[0];
        SinkEngine.BackupGame((iGame)item.Tag);
        UpdateGameStatus(item);
      }
    }

    /// <summary>
    /// Restore whichever games are selected.
    /// </summary>
    private void Restore() {
      if(!Settings.SinkPathExists)
        EditSettings();
      SinkEngine.RestoreGames(GetSelectedGames());
      UpdateGameStatuses();
    }

    /// <summary>
    /// Restore the currently selected game.
    /// </summary>
    private void RestoreOne() {
      if(!Settings.SinkPathExists)
        EditSettings();
      else if(_lvGames.SelectedItems.Count > 0) {
        ListViewItem item = _lvGames.SelectedItems[0];
        SinkEngine.RestoreGame((iGame)item.Tag);
        UpdateGameStatus(item);
      }
    }

    /// <summary>
    /// Update statuses of all checked games after a backup or restore.
    /// </summary>
    private void UpdateGameStatuses() {
      foreach(ListViewItem item in _lvGames.CheckedItems)
        UpdateGameStatus(item);
    }

    /// <summary>
    /// Update the status of the specified game after a backup or restore.
    /// </summary>
    /// <param name="item">Game in the ListView to update.</param>
    private void UpdateGameStatus(ListViewItem item) {
      GameStatus stat = SinkEngine.GetGameStatus((iGame)item.Tag);
      item.SubItems[_colActive.Index].Text = stat.Active.ToString();
      item.SubItems[_colBackup.Index].Text = stat.Backup.ToString();
    }

    /// <summary>
    /// Show the settings dialog.
    /// </summary>
    private void EditSettings() {
      ConfigureGameSink sf = new ConfigureGameSink(Settings);
      if(DialogResult.OK == sf.ShowDialog(this)) {
        Settings = sf.Settings;
        _uiSettings = null;
        Settings.AddSubSettings(typeof(UiSettings), sf.UiSettings);
        if(sf.GameListChanged)
          _gameGroup = null;
        if(sf.GameListChanged || sf.ShowCloudGamesChanged)
          FillGameList();
      }
    }

    #region event handlers
    private void GameSink_Shown(object sender, EventArgs e) {
      FillGameList();
    }

    private void GameSink_Resize(object sender, EventArgs e) {
      if(WindowState == FormWindowState.Normal)
        UiSettings.Size = Size;
    }

    private void GameSink_Move(object sender, EventArgs e) {
      if(WindowState == FormWindowState.Normal)
        UiSettings.Location = Location;
    }

    private void GameSink_FormClosing(object sender, FormClosingEventArgs e) {
      Settings.CheckedGames = new List<string>();
      foreach(iGame game in GetSelectedGames())
        Settings.CheckedGames.Add(game.GetType().FullName);
      UiSettings.WindowState = WindowState;
      UiSettings.NameColWidth = _colName.Width;
      UiSettings.ActiveColWidth = _colActive.Width;
      UiSettings.BackupColWidth = _colBackup.Width;
    }

    private void GameSink_FormClosed(object sender, FormClosedEventArgs e) {
      Settings.Save();
    }

    private void _lvGames_ItemCheck(object sender, ItemCheckEventArgs e) {
      if(_lvGames.Items[e.Index].ForeColor == SystemColors.GrayText)
        e.NewValue = CheckState.Unchecked;
    }

    private void _lvGames_ItemChecked(object sender, ItemCheckedEventArgs e) {
      _btnBackupMarked.Enabled = _btnRestoreMarked.Enabled = _lvGames.CheckedItems.Count > 0;
    }

    private void _lvGames_SelectedIndexChanged(object sender, EventArgs e) {
      if(_lvGames.SelectedItems.Count > 0) {
        _cmnuGameMark.Enabled = _cmnuGameBackup.Enabled = _cmnuGameRestore.Enabled = _btnRestore.Enabled = _btnBackup.Enabled = !(_lvGames.SelectedItems[0].Tag is CloudGame);
        _cmnuGameMark.Checked = _lvGames.SelectedItems[0].Checked;
      } else
        _cmnuGameMark.Checked = _cmnuGameMark.Enabled = _cmnuGameBackup.Enabled = _cmnuGameRestore.Enabled = _btnRestore.Enabled = _btnBackup.Enabled = false;
    }

    private void _cmnuGameMark_Click(object sender, EventArgs e) {
      if(_lvGames.SelectedItems.Count > 0)
        _cmnuGameMark.Checked = _lvGames.SelectedItems[0].Checked = !_lvGames.SelectedItems[0].Checked;
    }

    private void _cmnuGameBackup_Click(object sender, EventArgs e) {
      BackupOne();
    }

    private void _cmnuGameRestore_Click(object sender, EventArgs e) {
      RestoreOne();
    }

    private void _btnBackup_Click(object sender, EventArgs e) {
      BackupOne();
    }

    private void _btnRestore_Click(object sender, EventArgs e) {
      RestoreOne();
    }

    private void _btnBackupMarked_Click(object sender, EventArgs e) {
      Backup();
    }

    private void _btnRestoreMarked_Click(object sender, EventArgs e) {
      Restore();
    }

    private void _btnConfigure_Click(object sender, EventArgs e) {
      EditSettings();
    }

    private void _btnAbout_Click(object sender, EventArgs e) {
      new AboutGameSink().ShowDialog(this);
    }

    private void _btnExit_Click(object sender, EventArgs e) {
      Close();
    }
    #endregion event handlers
  }
}
