using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Terraria is an indie action / adventure / RPG from Re-Logic.  GameSink
  /// backs up players, worlds, configuration, and server history.
  /// </summary>
  [Discoverable("terraria")]
  public class Terraria : iDiscoverableGame {
    public string Name {
      get { return "Terraria"; }
    }

    public iGameGroup Group { get; set; }

    public bool NeedSink {
      get { return true; }
    }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddFiles(Path.Combine(BasePath, "Players"), "*.plr");
          _sinkFileList.AddFiles(Path.Combine(BasePath, "Worlds"), "*.wld");
          _sinkFileList.AddFiles(BasePath, "*.dat");  // configuration and server history
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Games", "Terraria"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "terraria", "Terraria.exe"); }
    }
  }
}
