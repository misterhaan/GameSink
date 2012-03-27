using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Steel Storm: Burning Retribution is an indie action game from Kot in
  /// Action Creative Artel.  GameSink backs up configuration and saves.
  /// </summary>
  [Discoverable("steelstorm")]
  public class SteelStormBurningRetribution : iDiscoverableGame {
    public string Name { get { return "Steel Storm: Burning Retribution"; } }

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
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Saved Games", "steelstorm"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "steelstorm", "steelstorm.exe"); }
    }
  }
}
