using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Frozen Synapse is an indie strategy game from Mode 7.  GameSink backs up
  /// single-player campaign saves.
  /// </summary>
  [Discoverable("frozen synapse")]
  public class FrozenSynapse : iDiscoverableGame {
    public string Name { get { return "Frozen Synapse"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddFiles(BasePath, "spSave*");
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "frozen synapse", "psychoff"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "frozen synapse", "FrozenSynapse.exe"); }
    }
  }
}
