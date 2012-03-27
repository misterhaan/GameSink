using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Serious Sam HD: The First Encounter is an action game from Croteam.  It
  /// is a Steamworks title that syncs progress and configuration with Steam
  /// Cloud but leaves out actual saves.  GameSink backs up the saves.
  /// </summary>
  [Discoverable("serious sam hd the first encounter")]
  public class SeriousSamHdFirstEncounter : iDiscoverableGame {
    public string Name { get { return "Serious Sam HD: The First Encounter"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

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
      get {
        string bp = Path.Combine(Directory.GetParent(((SteamGameGroup)Group).InstallPath).Parent.FullName, "userdata");
        if(Directory.Exists(bp)) {
          foreach(DirectoryInfo userid in new DirectoryInfo(bp).GetDirectories()) {
            if(Directory.Exists(Path.Combine(userid.FullName, "41000")))
              return Path.Combine(userid.FullName, "41000", "local", "SeriousSamHD", "SavedGames");
          }
        }
        return bp;
      }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "serious sam hd the first encounter", "bin", "SamHD.exe"); }
    }
  }
}
