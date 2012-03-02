namespace au.Applications.GameSink.UI {
  partial class AboutGameSink {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutGameSink));
      this._pnlHeader = new System.Windows.Forms.Panel();
      this._lblVersion = new System.Windows.Forms.Label();
      this._lblTitle = new System.Windows.Forms.Label();
      this._picIcon = new System.Windows.Forms.PictureBox();
      this._txtDescription = new System.Windows.Forms.TextBox();
      this._txtCopyright = new System.Windows.Forms.TextBox();
      this._lnkURL = new System.Windows.Forms.LinkLabel();
      this._btnOK = new System.Windows.Forms.Button();
      this._pnlHeader.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this._picIcon)).BeginInit();
      this.SuspendLayout();
      // 
      // _pnlHeader
      // 
      this._pnlHeader.BackColor = System.Drawing.SystemColors.Window;
      this._pnlHeader.Controls.Add(this._lblVersion);
      this._pnlHeader.Controls.Add(this._lblTitle);
      this._pnlHeader.Controls.Add(this._picIcon);
      resources.ApplyResources(this._pnlHeader, "_pnlHeader");
      this._pnlHeader.Name = "_pnlHeader";
      // 
      // _lblVersion
      // 
      resources.ApplyResources(this._lblVersion, "_lblVersion");
      this._lblVersion.Name = "_lblVersion";
      // 
      // _lblTitle
      // 
      resources.ApplyResources(this._lblTitle, "_lblTitle");
      this._lblTitle.Name = "_lblTitle";
      // 
      // _picIcon
      // 
      resources.ApplyResources(this._picIcon, "_picIcon");
      this._picIcon.Name = "_picIcon";
      this._picIcon.TabStop = false;
      // 
      // _txtDescription
      // 
      resources.ApplyResources(this._txtDescription, "_txtDescription");
      this._txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this._txtDescription.Name = "_txtDescription";
      this._txtDescription.ReadOnly = true;
      this._txtDescription.TabStop = false;
      // 
      // _txtCopyright
      // 
      this._txtCopyright.BorderStyle = System.Windows.Forms.BorderStyle.None;
      resources.ApplyResources(this._txtCopyright, "_txtCopyright");
      this._txtCopyright.Name = "_txtCopyright";
      this._txtCopyright.ReadOnly = true;
      this._txtCopyright.TabStop = false;
      // 
      // _lnkURL
      // 
      resources.ApplyResources(this._lnkURL, "_lnkURL");
      this._lnkURL.Name = "_lnkURL";
      this._lnkURL.TabStop = true;
      this._lnkURL.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this._lnkURL_LinkClicked);
      // 
      // _btnOK
      // 
      this._btnOK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      resources.ApplyResources(this._btnOK, "_btnOK");
      this._btnOK.Name = "_btnOK";
      this._btnOK.UseVisualStyleBackColor = true;
      // 
      // AboutGameSink
      // 
      resources.ApplyResources(this, "$this");
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this._btnOK);
      this.Controls.Add(this._lnkURL);
      this.Controls.Add(this._txtCopyright);
      this.Controls.Add(this._txtDescription);
      this.Controls.Add(this._pnlHeader);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "AboutGameSink";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Load += new System.EventHandler(this.AboutGameSink_Load);
      this._pnlHeader.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this._picIcon)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Panel _pnlHeader;
    private System.Windows.Forms.Label _lblVersion;
    private System.Windows.Forms.Label _lblTitle;
    private System.Windows.Forms.PictureBox _picIcon;
    private System.Windows.Forms.TextBox _txtDescription;
    private System.Windows.Forms.TextBox _txtCopyright;
    private System.Windows.Forms.LinkLabel _lnkURL;
    private System.Windows.Forms.Button _btnOK;

  }
}
