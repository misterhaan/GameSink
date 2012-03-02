using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// And Yet It Moves is an indie casual game from Broken Rules.  GameSink
  /// backs up its ghost and stats data.
  /// </summary>
  [Discoverable("and yet it moves")]
  public class AndYetItMoves : iDiscoverableGame {
    public string Name { get { return "And Yet It Moves"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddEverything(Path.Combine(BasePath, "ghosts"));
          _sinkFileList.AddFiles(Path.Combine(BasePath, "stats"), "*.aym");
          // common\ skipped
          // settings\ skipped
          // console.log skipped
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Broken Rules", "And Yet It Moves Steam"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "and yet it moves", "And Yet It Moves.exe"); }
    }
  }
}
