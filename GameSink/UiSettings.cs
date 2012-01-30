using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using au.util.io;

namespace au.Applications.GameSink.UI {
  /// <summary>
  /// Settings for the graphical user interface of GameSink.
  /// </summary>
  public class UiSettings : iSettings {
    /// <summary>
    /// State the main window should start in (default normal).
    /// </summary>
    public FormWindowState WindowState = FormWindowState.Normal;
    /// <summary>
    /// Main window startup size (default is to use form designer values).
    /// </summary>
    public Size Size;
    /// <summary>
    /// Main window startup location (default is center of the screen).
    /// </summary>
    public Point Location;
    /// <summary>
    /// Startup width of the Name column.
    /// </summary>
    public int NameColWidth = -1;
    /// <summary>
    /// Startup width of the Active column.
    /// </summary>
    public int ActiveColWidth = -1;
    /// <summary>
    /// Startup width of the Backup column.
    /// </summary>
    public int BackupColWidth = -1;
    /// <summary>
    /// Whether games that sync themselves should be shown.
    /// </summary>
    public bool ShowCloudGames = false;
    
    /// <summary>
    /// Initialize new UI settings.
    /// </summary>
    public UiSettings() {
      Size = new Size(-1, -1);
      Location = new Point(-1, -1);
    }

    /// <summary>
    /// Create a copy of another UiSettings object in memory.
    /// </summary>
    /// <param name="copy">UiSettings to copy.</param>
    public UiSettings(UiSettings copy) {
      WindowState = copy.WindowState;
      Size = copy.Size;
      Location = copy.Location;
      NameColWidth = copy.NameColWidth;
      ActiveColWidth = copy.ActiveColWidth;
      BackupColWidth = copy.BackupColWidth;
      ShowCloudGames = copy.ShowCloudGames;
    }

    /// <summary>
    /// Fill an XML node with the UI settings.
    /// </summary>
    /// <param name="owner">XML node that will contain UI settings</param>
    public void ToXml(XmlNode root) {
      root.AddElement("WindowState", WindowState);
      XmlNode size = root.AddElement("Size");
      size.AddElement("Width", Size.Width);
      size.AddElement("Height", Size.Height);
      XmlNode loc = root.AddElement("Location");
      loc.AddElement("X", Location.X);
      loc.AddElement("Y", Location.Y);
      XmlNode colWidths = root.AddElement("ColWidths");
      colWidths.AddElement("Name", NameColWidth);
      colWidths.AddElement("Active", ActiveColWidth);
      colWidths.AddElement("Backup", BackupColWidth);
      root.AddElement("ShowCloudGames", ShowCloudGames);
    }

    /// <summary>
    /// Read UI settings from an XML node.
    /// </summary>
    /// <param name="root">XML node that contains UI settings</param>
    public void FromXml(XmlNode root) {
      foreach(XmlNode node in root.ChildNodes)
        switch(node.Name) {
          case "WindowState":
            WindowState = (FormWindowState)Enum.Parse(typeof(FormWindowState), node.InnerText);
            break;
          case "Size":
            LoadSize(node);
            break;
          case "Location":
            LoadLocation(node);
            break;
          case "ColWidths":
            LoadColWidths(node);
            break;
          case "ShowCloudGames":
            ShowCloudGames = bool.Parse(node.InnerText);
            break;
        }
    }

    /// <summary>
    /// Read size setting from its XML node.
    /// </summary>
    /// <param name="sizeNode">XML node that contains the size setting</param>
    private void LoadSize(XmlNode sizeNode) {
      foreach(XmlNode node in sizeNode.ChildNodes)
        switch(node.Name) {
          case "Width":
            Size.Width = int.Parse(node.InnerText);
            break;
          case "Height":
            Size.Height = int.Parse(node.InnerText);
            break;
        }
    }

    /// <summary>
    /// Read location setting from its XML node.
    /// </summary>
    /// <param name="sizeNode">XML node that contains the location setting</param>
    private void LoadLocation(XmlNode locNode) {
      foreach(XmlNode node in locNode.ChildNodes)
        switch(node.Name) {
          case "X":
            Location.X = int.Parse(node.InnerText);
            break;
          case "Y":
            Location.Y = int.Parse(node.InnerText);
            break;
        }
    }

    /// <summary>
    /// Read column width settings from their XML node.
    /// </summary>
    /// <param name="sizeNode">XML node that contains the column width settings</param>
    private void LoadColWidths(XmlNode colWidthsNode) {
      foreach(XmlNode node in colWidthsNode.ChildNodes)
        switch(node.Name) {
          case "Name":
            NameColWidth = int.Parse(node.InnerText);
            break;
          case "Active":
            ActiveColWidth = int.Parse(node.InnerText);
            break;
          case "Backup":
            BackupColWidth = int.Parse(node.InnerText);
            break;
        }
    }
  }
}
