using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Ben There, Dan That! is an indie adventure game from Size Five Games.
  /// GameSink backs up its saves.
  /// </summary>
  [Discoverable("ben there, dan that!")]
  public class BenThereDanThat : iDiscoverableGame {
    public string Name { get { return "Ben There, Dan That!"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddFiles(BasePath, "agssave.*");
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "ben there, dan that!"); }
    }

    public string ExePath {
      get { return Path.Combine(BasePath, "BTDT.exe"); }
    }
  }
}
