namespace au.Applications.GameSink.UI {
  partial class ConfigureGameSink {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if(disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigureGameSink));
      this._lblSinkPath = new System.Windows.Forms.Label();
      this._fnbSinkPath = new au.util.comctl.FoldernameBox();
      this._btnOk = new System.Windows.Forms.Button();
      this._btnCancel = new System.Windows.Forms.Button();
      this._chkShowCloudGames = new System.Windows.Forms.CheckBox();
      this._grpGames = new System.Windows.Forms.GroupBox();
      this._lvGames = new System.Windows.Forms.ListView();
      this._colGame = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this._colInstall = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this._btnAdd = new System.Windows.Forms.Button();
      this._fnbExe = new au.util.comctl.FilenameBox();
      this._cmbGame = new System.Windows.Forms.ComboBox();
      this._grpGames.SuspendLayout();
      this.SuspendLayout();
      // 
      // _lblSinkPath
      // 
      resources.ApplyResources(this._lblSinkPath, "_lblSinkPath");
      this._lblSinkPath.Name = "_lblSinkPath";
      // 
      // _fnbSinkPath
      // 
      resources.ApplyResources(this._fnbSinkPath, "_fnbSinkPath");
      this._fnbSinkPath.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
      this._fnbSinkPath.BasePath = "";
      this._fnbSinkPath.Description = "Choose a location for game backups.  Ideally this location should be on a differe" +
          "nt disk than where the game files are stored.";
      this._fnbSinkPath.FlatButton = true;
      this._fnbSinkPath.FolderFullName = "";
      this._fnbSinkPath.FolderMustExist = true;
      this._fnbSinkPath.FolderName = "";
      this._fnbSinkPath.LimitBase = false;
      this._fnbSinkPath.Name = "_fnbSinkPath";
      this._fnbSinkPath.StripBase = false;
      this._fnbSinkPath.Changed += new au.util.comctl.FolderChangedHandler(this._fnbSinkPath_Changed);
      // 
      // _btnOk
      // 
      resources.ApplyResources(this._btnOk, "_btnOk");
      this._btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
      this._btnOk.Name = "_btnOk";
      this._btnOk.UseVisualStyleBackColor = true;
      // 
      // _btnCancel
      // 
      resources.ApplyResources(this._btnCancel, "_btnCancel");
      this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this._btnCancel.Name = "_btnCancel";
      this._btnCancel.UseVisualStyleBackColor = true;
      // 
      // _chkShowCloudGames
      // 
      resources.ApplyResources(this._chkShowCloudGames, "_chkShowCloudGames");
      this._chkShowCloudGames.Name = "_chkShowCloudGames";
      this._chkShowCloudGames.UseVisualStyleBackColor = true;
      this._chkShowCloudGames.CheckedChanged += new System.EventHandler(this._chkShowCloudGames_CheckedChanged);
      // 
      // _grpGames
      // 
      resources.ApplyResources(this._grpGames, "_grpGames");
      this._grpGames.Controls.Add(this._lvGames);
      this._grpGames.Controls.Add(this._btnAdd);
      this._grpGames.Controls.Add(this._fnbExe);
      this._grpGames.Controls.Add(this._cmbGame);
      this._grpGames.Name = "_grpGames";
      this._grpGames.TabStop = false;
      // 
      // _lvGames
      // 
      resources.ApplyResources(this._lvGames, "_lvGames");
      this._lvGames.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this._colGame,
            this._colInstall});
      this._lvGames.FullRowSelect = true;
      this._lvGames.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
      this._lvGames.Name = "_lvGames";
      this._lvGames.ShowGroups = false;
      this._lvGames.Sorting = System.Windows.Forms.SortOrder.Ascending;
      this._lvGames.UseCompatibleStateImageBehavior = false;
      this._lvGames.View = System.Windows.Forms.View.Details;
      this._lvGames.KeyUp += new System.Windows.Forms.KeyEventHandler(this._lvGames_KeyUp);
      // 
      // _colGame
      // 
      resources.ApplyResources(this._colGame, "_colGame");
      // 
      // _colInstall
      // 
      resources.ApplyResources(this._colInstall, "_colInstall");
      // 
      // _btnAdd
      // 
      resources.ApplyResources(this._btnAdd, "_btnAdd");
      this._btnAdd.FlatAppearance.BorderSize = 0;
      this._btnAdd.Name = "_btnAdd";
      this._btnAdd.UseVisualStyleBackColor = true;
      this._btnAdd.Click += new System.EventHandler(this._btnAdd_Click);
      // 
      // _fnbExe
      // 
      resources.ApplyResources(this._fnbExe, "_fnbExe");
      this._fnbExe.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
      this._fnbExe.BasePath = "";
      this._fnbExe.FileFullname = "";
      this._fnbExe.Filename = "";
      this._fnbExe.Filter = "";
      this._fnbExe.FlatButton = true;
      this._fnbExe.LimitBase = false;
      this._fnbExe.Name = "_fnbExe";
      this._fnbExe.StripBasePath = false;
      this._fnbExe.Title = "Select game executable file";
      this._fnbExe.Changed += new au.util.comctl.FileChangedHandler(this._fnbExe_Changed);
      // 
      // _cmbGame
      // 
      this._cmbGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      resources.ApplyResources(this._cmbGame, "_cmbGame");
      this._cmbGame.Name = "_cmbGame";
      this._cmbGame.Sorted = true;
      this._cmbGame.SelectedIndexChanged += new System.EventHandler(this._cmbGame_SelectedIndexChanged);
      // 
      // ConfigureGameSink
      // 
      this.AcceptButton = this._btnOk;
      resources.ApplyResources(this, "$this");
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this._btnCancel;
      this.Controls.Add(this._grpGames);
      this.Controls.Add(this._chkShowCloudGames);
      this.Controls.Add(this._btnCancel);
      this.Controls.Add(this._btnOk);
      this.Controls.Add(this._fnbSinkPath);
      this.Controls.Add(this._lblSinkPath);
      this.Name = "ConfigureGameSink";
      this._grpGames.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label _lblSinkPath;
    private util.comctl.FoldernameBox _fnbSinkPath;
    private System.Windows.Forms.Button _btnOk;
    private System.Windows.Forms.Button _btnCancel;
    private System.Windows.Forms.CheckBox _chkShowCloudGames;
    private System.Windows.Forms.GroupBox _grpGames;
    private System.Windows.Forms.ListView _lvGames;
    private System.Windows.Forms.Button _btnAdd;
    private util.comctl.FilenameBox _fnbExe;
    private System.Windows.Forms.ComboBox _cmbGame;
    private System.Windows.Forms.ColumnHeader _colGame;
    private System.Windows.Forms.ColumnHeader _colInstall;
  }
}