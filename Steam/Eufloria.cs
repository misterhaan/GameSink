using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Eufloria is a strategy game from Rudolf Kremers & Alex May.  GameSink
  /// backs up settings, progress and records.
  /// </summary>
  [Discoverable("eufloria")]
  public class Eufloria : iDiscoverableGame {
    public string Name { get { return "Eufloria"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddFile(Path.Combine(BasePath, "achievements.bin"));
          _sinkFileList.AddFile(Path.Combine(BasePath, "stats.bin"));
          _sinkFileList.AddFile(Path.Combine(BasePath, "user.settings"));
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Path.GetDirectoryName(ExePath), "Resources"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "eufloria", "Eufloria.exe"); }
    }
  }
}
