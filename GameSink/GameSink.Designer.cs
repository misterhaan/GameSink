namespace au.Applications.GameSink.UI {
  partial class GameSink {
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
      this.components = new System.ComponentModel.Container();
      System.Windows.Forms.ToolStripSeparator _cmnuGameLine;
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameSink));
      this._lvGames = new System.Windows.Forms.ListView();
      this._colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this._colActive = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this._colBackup = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this._cmnuGame = new System.Windows.Forms.ContextMenuStrip(this.components);
      this._cmnuGameMark = new System.Windows.Forms.ToolStripMenuItem();
      this._cmnuGameBackup = new System.Windows.Forms.ToolStripMenuItem();
      this._cmnuGameRestore = new System.Windows.Forms.ToolStripMenuItem();
      this._ilGameIcons = new System.Windows.Forms.ImageList(this.components);
      this._btnBackupMarked = new System.Windows.Forms.Button();
      this._btnRestoreMarked = new System.Windows.Forms.Button();
      this._btnExit = new System.Windows.Forms.Button();
      this._btnConfigure = new System.Windows.Forms.Button();
      this._btnAbout = new System.Windows.Forms.Button();
      this._tip = new System.Windows.Forms.ToolTip(this.components);
      this._btnBackup = new System.Windows.Forms.Button();
      this._btnRestore = new System.Windows.Forms.Button();
      this._lblMarked = new System.Windows.Forms.Label();
      _cmnuGameLine = new System.Windows.Forms.ToolStripSeparator();
      this._cmnuGame.SuspendLayout();
      this.SuspendLayout();
      // 
      // _cmnuGameLine
      // 
      _cmnuGameLine.Name = "_cmnuGameLine";
      resources.ApplyResources(_cmnuGameLine, "_cmnuGameLine");
      // 
      // _lvGames
      // 
      resources.ApplyResources(this._lvGames, "_lvGames");
      this._lvGames.CheckBoxes = true;
      this._lvGames.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this._colName,
            this._colActive,
            this._colBackup});
      this._lvGames.ContextMenuStrip = this._cmnuGame;
      this._lvGames.MultiSelect = false;
      this._lvGames.Name = "_lvGames";
      this._lvGames.SmallImageList = this._ilGameIcons;
      this._lvGames.UseCompatibleStateImageBehavior = false;
      this._lvGames.View = System.Windows.Forms.View.Details;
      this._lvGames.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this._lvGames_ItemCheck);
      this._lvGames.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this._lvGames_ItemChecked);
      this._lvGames.SelectedIndexChanged += new System.EventHandler(this._lvGames_SelectedIndexChanged);
      // 
      // _colName
      // 
      resources.ApplyResources(this._colName, "_colName");
      // 
      // _colActive
      // 
      resources.ApplyResources(this._colActive, "_colActive");
      // 
      // _colBackup
      // 
      resources.ApplyResources(this._colBackup, "_colBackup");
      // 
      // _cmnuGame
      // 
      this._cmnuGame.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._cmnuGameMark,
            _cmnuGameLine,
            this._cmnuGameBackup,
            this._cmnuGameRestore});
      this._cmnuGame.Name = "_cmnuGame";
      resources.ApplyResources(this._cmnuGame, "_cmnuGame");
      // 
      // _cmnuGameMark
      // 
      this._cmnuGameMark.Name = "_cmnuGameMark";
      resources.ApplyResources(this._cmnuGameMark, "_cmnuGameMark");
      this._cmnuGameMark.Click += new System.EventHandler(this._cmnuGameMark_Click);
      // 
      // _cmnuGameBackup
      // 
      this._cmnuGameBackup.Name = "_cmnuGameBackup";
      resources.ApplyResources(this._cmnuGameBackup, "_cmnuGameBackup");
      this._cmnuGameBackup.Click += new System.EventHandler(this._cmnuGameBackup_Click);
      // 
      // _cmnuGameRestore
      // 
      this._cmnuGameRestore.Name = "_cmnuGameRestore";
      resources.ApplyResources(this._cmnuGameRestore, "_cmnuGameRestore");
      this._cmnuGameRestore.Click += new System.EventHandler(this._cmnuGameRestore_Click);
      // 
      // _ilGameIcons
      // 
      this._ilGameIcons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("_ilGameIcons.ImageStream")));
      this._ilGameIcons.TransparentColor = System.Drawing.Color.Transparent;
      this._ilGameIcons.Images.SetKeyName(0, "cloud.png");
      // 
      // _btnBackupMarked
      // 
      resources.ApplyResources(this._btnBackupMarked, "_btnBackupMarked");
      this._btnBackupMarked.Name = "_btnBackupMarked";
      this._tip.SetToolTip(this._btnBackupMarked, resources.GetString("_btnBackupMarked.ToolTip"));
      this._btnBackupMarked.UseVisualStyleBackColor = true;
      this._btnBackupMarked.Click += new System.EventHandler(this._btnBackupMarked_Click);
      // 
      // _btnRestoreMarked
      // 
      resources.ApplyResources(this._btnRestoreMarked, "_btnRestoreMarked");
      this._btnRestoreMarked.Name = "_btnRestoreMarked";
      this._tip.SetToolTip(this._btnRestoreMarked, resources.GetString("_btnRestoreMarked.ToolTip"));
      this._btnRestoreMarked.UseVisualStyleBackColor = true;
      this._btnRestoreMarked.Click += new System.EventHandler(this._btnRestoreMarked_Click);
      // 
      // _btnExit
      // 
      resources.ApplyResources(this._btnExit, "_btnExit");
      this._btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this._btnExit.Name = "_btnExit";
      this._tip.SetToolTip(this._btnExit, resources.GetString("_btnExit.ToolTip"));
      this._btnExit.UseVisualStyleBackColor = true;
      this._btnExit.Click += new System.EventHandler(this._btnExit_Click);
      // 
      // _btnConfigure
      // 
      resources.ApplyResources(this._btnConfigure, "_btnConfigure");
      this._btnConfigure.Name = "_btnConfigure";
      this._tip.SetToolTip(this._btnConfigure, resources.GetString("_btnConfigure.ToolTip"));
      this._btnConfigure.UseVisualStyleBackColor = true;
      this._btnConfigure.Click += new System.EventHandler(this._btnConfigure_Click);
      // 
      // _btnAbout
      // 
      resources.ApplyResources(this._btnAbout, "_btnAbout");
      this._btnAbout.Name = "_btnAbout";
      this._tip.SetToolTip(this._btnAbout, resources.GetString("_btnAbout.ToolTip"));
      this._btnAbout.UseVisualStyleBackColor = true;
      this._btnAbout.Click += new System.EventHandler(this._btnAbout_Click);
      // 
      // _btnBackup
      // 
      resources.ApplyResources(this._btnBackup, "_btnBackup");
      this._btnBackup.Name = "_btnBackup";
      this._btnBackup.UseVisualStyleBackColor = true;
      this._btnBackup.Click += new System.EventHandler(this._btnBackup_Click);
      // 
      // _btnRestore
      // 
      resources.ApplyResources(this._btnRestore, "_btnRestore");
      this._btnRestore.Name = "_btnRestore";
      this._btnRestore.UseVisualStyleBackColor = true;
      this._btnRestore.Click += new System.EventHandler(this._btnRestore_Click);
      // 
      // _lblMarked
      // 
      resources.ApplyResources(this._lblMarked, "_lblMarked");
      this._lblMarked.AutoEllipsis = true;
      this._lblMarked.Name = "_lblMarked";
      // 
      // GameSink
      // 
      resources.ApplyResources(this, "$this");
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this._btnExit;
      this.Controls.Add(this._lblMarked);
      this.Controls.Add(this._btnRestore);
      this.Controls.Add(this._btnBackup);
      this.Controls.Add(this._btnAbout);
      this.Controls.Add(this._btnConfigure);
      this.Controls.Add(this._btnExit);
      this.Controls.Add(this._btnRestoreMarked);
      this.Controls.Add(this._btnBackupMarked);
      this.Controls.Add(this._lvGames);
      this.Name = "GameSink";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GameSink_FormClosing);
      this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.GameSink_FormClosed);
      this.Shown += new System.EventHandler(this.GameSink_Shown);
      this.Move += new System.EventHandler(this.GameSink_Move);
      this.Resize += new System.EventHandler(this.GameSink_Resize);
      this._cmnuGame.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.ListView _lvGames;
    private System.Windows.Forms.ColumnHeader _colName;
    private System.Windows.Forms.Button _btnBackupMarked;
    private System.Windows.Forms.Button _btnRestoreMarked;
    private System.Windows.Forms.Button _btnExit;
    private System.Windows.Forms.Button _btnConfigure;
    private System.Windows.Forms.Button _btnAbout;
    private System.Windows.Forms.ColumnHeader _colActive;
    private System.Windows.Forms.ColumnHeader _colBackup;
    private System.Windows.Forms.ImageList _ilGameIcons;
    private System.Windows.Forms.ToolTip _tip;
    private System.Windows.Forms.ContextMenuStrip _cmnuGame;
    private System.Windows.Forms.ToolStripMenuItem _cmnuGameMark;
    private System.Windows.Forms.ToolStripMenuItem _cmnuGameBackup;
    private System.Windows.Forms.ToolStripMenuItem _cmnuGameRestore;
    private System.Windows.Forms.Button _btnBackup;
    private System.Windows.Forms.Button _btnRestore;
    private System.Windows.Forms.Label _lblMarked;
  }
}
