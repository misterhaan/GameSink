using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.Win32;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Group of games installed through Steam.  Usually includes some games that
  /// use Steam Cloud and don't need to be managed by GameSink.
  /// </summary>
  public class SteamGameGroup : iGameGroup, iSinkable {
    private string _installPath;
    private List<iSinkable> _games;

    /// <summary>
    /// List of Steam games.
    /// </summary>
    public List<iSinkable> Games {
      get {
        if(_games == null)
          GetGames();
        return _games;
      }
    }

    /// <summary>
    /// Display name.
    /// </summary>
    public string Name {
      get { return "Steam"; }
    }

    public iGameGroup Group { get; set; }
    
    /// <summary>
    /// Path to where Steam games are installed.
    /// </summary>
    public string InstallPath {
      get {
        if(string.IsNullOrEmpty(_installPath))
          FindInstallPath();
        return _installPath;
      }
      set {
        _installPath = value;
      }
    }

    /// <summary>
    /// Look up the Steam InstallPath key in the registry.
    /// </summary>
    private void FindInstallPath() {
      try {
        RegistryKey key = Registry.LocalMachine.OpenSubKey("SOFTWARE");
        if(Environment.Is64BitProcess)
          key = key.OpenSubKey("Wow6432Node");
        key = key.OpenSubKey("Valve");
        key = key.OpenSubKey("Steam");
        _installPath = (string)key.GetValue("InstallPath");
        if(string.IsNullOrEmpty(_installPath)) {
          Trace.WriteLine("au.Applications.GameSink.Steam.FindInstallPathInRegistry() ERROR Steam install path is blank");
        } else
          _installPath = Path.Combine(_installPath, "steamapps", "common");
      } catch(Exception e) {
        Trace.WriteLine("au.Applications.GameSink.Steam.FindInstallPathInRegistry() ERROR Unable to read Steam install path from registry:\n" + e);
      }
    }

    /// <summary>
    /// Create a list of games based on what’s found in the Steam install path.
    /// </summary>
    private void GetGames() {
      _games = new List<iSinkable>();
      if(Directory.Exists(InstallPath)) {
        // load known game types
        Dictionary<string, Type> gameTypes = new Dictionary<string, Type>(StringComparer.InvariantCultureIgnoreCase);
        foreach(Type type in Assembly.GetExecutingAssembly().GetTypes())
          if(typeof(iDiscoverableGame).IsAssignableFrom(type)) {
            object[] attr = type.GetCustomAttributes(typeof(Discoverable), false);
            if(attr.Length > 0 && attr[0] is Discoverable)
              gameTypes.Add(((Discoverable)attr[0]).Dir, type);
          }
        // find installed games
        foreach(DirectoryInfo dir in new DirectoryInfo(InstallPath).GetDirectories()) {
          if(gameTypes.ContainsKey(dir.Name)) {
            iSinkable game = (iSinkable)Activator.CreateInstance(gameTypes[dir.Name]);
            game.Group = this;
            if(game is CloudGame || File.Exists(((iGame)game).ExePath))  // make sure the exe is there, otherwise it probably just didn't uninstall cleanly
              _games.Add(game);
          } else
            Trace.WriteLine("au.Applications.GameSink.Steam.SteamGameGroup.FindGames() Skipped " + dir + ":  No handler");
        }
      } else
        Trace.WriteLine("au.Applications.GameSink.Steam.SteamGameGroup.FindGames() Cannot find games since InstallPath does not exist");
    }
  }
}
