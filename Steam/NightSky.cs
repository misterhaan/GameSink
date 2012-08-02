using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// NightSky is an indie casual strategy platform game from Nicalis.
  /// GameSink backs up its settings and saves.
  /// </summary>
  [Discoverable("nightsky")]
  public class NightSky : iDiscoverableGame {
    public string Name { get { return "NightSky"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddFiles(BasePath, "*.ini");
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Nicalis", "NightSky"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "nightsky", "NightSky.exe"); }
    }
  }
}
