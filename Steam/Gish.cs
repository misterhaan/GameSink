using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Gish is an indie game from Cryptic Sea.  GameSink backs up the player
  /// info, configuration, and collection times.
  /// </summary>
  [Discoverable("gish")]
  public class Gish : iDiscoverableGame {
    public string Name { get { return "Gish"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddFile(Path.Combine(BasePath, "config.txt"));
          _sinkFileList.AddFile(Path.Combine(BasePath, "gish.his"));
          _sinkFileList.AddFile(Path.Combine(BasePath, "gish.pla"));
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "gish"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "gish", "gish.exe"); }
    }
  }
}
