using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// World of Goo is an indie family game from 2D Boy.  GameSink
  /// backs up its profiles which include level progress.
  /// </summary>
  [Discoverable("world of goo")]
  public class WorldOfGoo : iDiscoverableGame {
    public string Name {
      get { return "World of Goo"; }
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
    private SinkFileList _sinkFileList;

    public string BasePath {
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "2DBoy", "WorldOfGoo"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "world of goo", "WorldOfGoo.exe"); }
    }
  }
}
