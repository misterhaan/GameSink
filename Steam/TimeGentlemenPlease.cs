using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Time Gentlemen, Please! is an indie adventure game from Size Five Games.
  /// GameSink backs up its saves.
  /// </summary>
  [Discoverable("time gentlemen, please!")]
  public class TimeGentlemenPlease : iDiscoverableGame {
    public string Name { get { return "Time Gentlemen, Please!"; } }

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
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Saved Games", "Time Gentlemen, Please"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "time gentlemen, please!", "TGP.exe"); }
    }
  }
}
