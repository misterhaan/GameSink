using System.Windows.Forms;
using System.Diagnostics;

namespace au.Applications.GameSink.UI {
  partial class AboutGameSink : Form {
    public AboutGameSink() {
      InitializeComponent();
    }

    private void AboutGameSink_Load(object sender, System.EventArgs e) {
      // TODO: set _picIcon.Image once there's an application icon
      _lblVersion.Text = "Version " + Application.ProductVersion;
    }

    private void _lnkURL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
      Process.Start(_lnkURL.Text);
    }
  }
}
