using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// VVVVVV is an indie action game from Terry Cavanagh.  GameSink backs up
  /// progress and save points.
  /// </summary>
  [Discoverable("vvvvvv")]
  public class VVVVVV : iDiscoverableGame {
    public string Name { get { return "VVVVVV"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddFiles(BasePath, "*.vvv");
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "VVVVVV", "Saves"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "vvvvvv", "VVVVVV.exe"); }
    }
  }
}
