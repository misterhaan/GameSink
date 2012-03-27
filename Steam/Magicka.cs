using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Magicka is an action role playing game from Arrowhead Game Studios.
  /// GameSink backs up the profile and saves.
  /// </summary>
  [Discoverable("magicka")]
  public class Magicka : iDiscoverableGame {
    public string Name { get { return "Magicka"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddEverything(BasePath);
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "magicka", "SaveData"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "magicka", "Magicka.exe"); }
    }
  }
}
