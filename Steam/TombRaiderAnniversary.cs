using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Tomb Raider: Anniversary is an action / adventure game from Eidos
  /// Interactive.  GameSink backs up saved games for the default profile.
  /// </summary>
  [Discoverable("tomb raider anniversary")]
  class TombRaiderAnniversary : iDiscoverableGame {
    public string Name {
      get { return "Tomb Raider: Anniversary"; }
    }

    public iGameGroup Group { get; set; }

    public bool NeedSink {
      get { return true; }
    }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddFiles(BasePath);
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Eidos", "Tomb Raider - Anniversary", "Default Profile"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "tomb raider anniversary", "tra.exe"); }  // unsure of this since I uninstalled it first
    }
  }
}
