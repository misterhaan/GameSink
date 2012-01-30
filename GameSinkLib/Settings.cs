using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml;
using au.util.io;

namespace au.Applications.GameSink {
  /// <summary>
  /// All the settings for GameSink and its modules.
  /// </summary>
  public class Settings : iSettings {
    private const string FILENAME = "GameSink.settings.xml";

    private Dictionary<string, XmlNode> _subNodes = new Dictionary<string, XmlNode>();  // XML nodes from nonloaded sub settings
    private Dictionary<Type, iSettings> _subSettings = new Dictionary<Type, iSettings>();  // loaded subsettings

    private string _settingsFilePath = null;

    /// <summary>
    /// Full path to the settings file on disk.
    /// </summary>
    private string SettingsFilePath {
      get {
        if(string.IsNullOrEmpty(_settingsFilePath)) {
          _settingsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), FILENAME);
        }
        return _settingsFilePath;
      }
    }

    /// <summary>
    /// Create default settings, or load from disk if available.
    /// </summary>
    public Settings() {
      NonDiscoverableGames = new Dictionary<string, string>();
      CheckedGames = new List<string>();
      Load();
    }

    /// <summary>
    /// Create a copy of another Settings object in memory.
    /// </summary>
    /// <param name="copy">Settings to copy</param>
    public Settings(Settings copy) {
      NonDiscoverableGames = new Dictionary<string, string>();
      foreach(string typeName in copy.NonDiscoverableGames.Keys)
        NonDiscoverableGames.Add(typeName, copy.NonDiscoverableGames[typeName]);
      CheckedGames = copy.CheckedGames;  // checked games can be the same object since it can't be changed in the configuration window
      SinkPath = copy.SinkPath;
    }

    /// <summary>
    /// Get a subsettings object.
    /// </summary>
    /// <param name="type">Type of settings to get (must implement iSettings)</param>
    /// <param name="create">Whether to create settings if there aren't settings of that type</param>
    /// <returns>Settings of the requested type, or null if not found and not created</returns>
    public iSettings GetSubSettings(Type type, bool create) {
      if(_subSettings.ContainsKey(type))
        return _subSettings[type];
      if(_subNodes.ContainsKey(type.FullName)) {
        iSettings sub = (iSettings)Activator.CreateInstance(type);
        sub.FromXml(_subNodes[type.FullName]);
        _subSettings.Add(type, sub);
        _subNodes.Remove(type.FullName);
        return sub;
      }
      if(create) {
        iSettings sub = (iSettings)Activator.CreateInstance(type);
        _subSettings.Add(type, sub);
        return sub;
      }
      return null;
    }

    /// <summary>
    /// Add or replace a subsettings object.
    /// </summary>
    /// <param name="type">Type of settings to get (must implement iSettings)</param>
    /// <param name="subSettings">Subsettings to add (must implement the type specified)</param>
    public void AddSubSettings(Type type, iSettings subSettings) {
      if(_subSettings.ContainsKey(type))
        _subSettings[type] = subSettings;
      else
        _subSettings.Add(type, subSettings);
    }

    /// <summary>
    /// Full path to the directory where game files are backed up.  Usually a network location.
    /// </summary>
    public string SinkPath { get; set; }

    /// <summary>
    /// Whether the SinkPath exists (also false if undefined).
    /// </summary>
    public bool SinkPathExists {
      get { return Directory.Exists(SinkPath); }
    }

    /// <summary>
    /// List of games that have been manually added for tracking.
    /// </summary>
    public Dictionary<string, string> NonDiscoverableGames { get; set; }

    /// <summary>
    /// List of games that are checked and should be synced.
    /// </summary>
    public List<string> CheckedGames { get; set; }

    /// <summary>
    /// Save settings to file.
    /// </summary>
    public void Save() {
      XmlDocument xml = new XmlDocument();
      xml.AppendChild(xml.CreateXmlDeclaration("1.0", "UTF-8", null));
      XmlNode sink = xml.CreateElement("GameSink");
      xml.AppendChild(sink);
      ToXml(sink);
      using(FileStream stream = File.Open(SettingsFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
        xml.Save(stream);
    }

    /// <summary>
    /// Fill an XML node with the settings.
    /// </summary>
    /// <param name="owner">XML node that will contain these settings</param>
    public void ToXml(XmlNode parent) {
      // save basic settings
      parent.AddElement("SinkPath", SinkPath);
      if(NonDiscoverableGames != null && NonDiscoverableGames.Count > 0) {
        XmlElement nonDisc = parent.AddElement("NonDiscoverableGames");
        foreach(string typeName in NonDiscoverableGames.Keys){
          XmlElement game = nonDisc.AddElement("Game");
          game.AddAttribute("type", typeName);
          game.AddAttribute("exe", NonDiscoverableGames[typeName]);
        }
      }
      if(CheckedGames != null && CheckedGames.Count > 0) {
        XmlElement chk = parent.AddElement("CheckedGames");
        foreach(string type in CheckedGames)
          chk.AddElement("Type", type);
      }
      // save loaded subsettings
      foreach(Type type in _subSettings.Keys) {
        XmlNode sub = parent.AddElement("SubSettings");
        XmlAttribute attr = parent.OwnerDocument.CreateAttribute("type");
        attr.Value = type.FullName;
        sub.Attributes.Append(attr);
        _subSettings[type].ToXml(sub);
      }
      // save nonloaded subsettings
      foreach(XmlNode node in _subNodes.Values)
        parent.AppendChild(parent.OwnerDocument.ImportNode(node, true));
    }

    /// <summary>
    /// Load settings from file.
    /// </summary>
    public void Load() {
      CheckedGames = new List<string>();
      if(File.Exists(SettingsFilePath))
        using(FileStream stream = File.Open(SettingsFilePath, FileMode.Open, FileAccess.Read, FileShare.Read)) {
          XmlDocument xml = new XmlDocument();
          xml.Load(stream);
          FromXml(xml.LastChild);  // LastChild because the document's children are the xml declaration and then the root node
        }
    }

    /// <summary>
    /// Read settings from an XML node.
    /// </summary>
    /// <param name="root">XML node that contains these settings</param>
    public void FromXml(XmlNode root) {
      foreach(XmlNode node in root.ChildNodes) {
        try {
          switch(node.Name) {
            case "SubSettings":
              string typeName = node.Attributes["type"].Value;
              _subNodes.Add(typeName, node);
              break;
            case "SinkPath":
              SinkPath = node.InnerText;
              break;
            case "NonDiscoverableGames":
              LoadNonDiscoverableGames(node);
              break;
            case "CheckedGames":
              LoadCheckedGames(node);
              break;
          }
        } catch(Exception e) {
          Trace.WriteLine("Settings.FromXml() ERROR reading node " + GetXPath(node) + " so it was skipped.  Details:\n" + e);
        }
      }
    }

    private void LoadNonDiscoverableGames(XmlNode nonDiscGamesNode) {
      foreach(XmlNode node in nonDiscGamesNode.ChildNodes)
        if(node.Name == "Game" && node.Attributes["type"] != null && node.Attributes["exe"] != null)
          NonDiscoverableGames.Add(node.Attributes["type"].Value, node.Attributes["exe"].Value);
    }

    private void LoadCheckedGames(XmlNode checkedGamesNode) {
      foreach(XmlNode node in checkedGamesNode.ChildNodes)
        if(node.Name == "Type")
          CheckedGames.Add(node.InnerText);
    }

    /// <summary>
    /// Get the absolute XPath to a node (may match multiple nodes)
    /// </summary>
    /// <param name="node">Node to get XPath for</param>
    /// <returns>XPath for the node</returns>
    private string GetXPath(XmlNode node) {
      if(node.ParentNode == null || node.ParentNode == node.OwnerDocument)
        return "/" + node.Name;
      return GetXPath(node.ParentNode) + "/" + node.Name;
    }
  }
}
