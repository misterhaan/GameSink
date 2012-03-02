using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Atom Zombie Smasher is an indie strategy game from Blendo Games.
  /// GameSink backs up its mods, profiles, and settings.
  /// </summary>
  [Discoverable("atomzombiesmasher")]
  public class AtomZombieSmasher : iDiscoverableGame {
    public string Name { get { return "Atom Zombie Smasher"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          foreach(DirectoryInfo mod in new DirectoryInfo(Path.Combine(BasePath, "mods")).GetDirectories())
            _sinkFileList.AddFiles(mod.FullName);
          foreach(DirectoryInfo profile in new DirectoryInfo(Path.Combine(BasePath, "profiles")).GetDirectories())
            _sinkFileList.AddFiles(profile.FullName);
          _sinkFileList.AddFile(Path.Combine(BasePath, "settings.dat"));
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AtomZombieData"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "atomzombiesmasher", "data", "game.ico"); }
    }
  }
}
