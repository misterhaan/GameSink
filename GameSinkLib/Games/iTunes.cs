using System;
using System.IO;

namespace au.Applications.GameSink.Games {
  /// <summary>
  /// iTunes is not a game but backing it up and restoring it on a new computer
  /// can save a whole lot of time.  GameSink backs up the iTunes database
  /// including any media stored within iTunes.
  /// </summary>
  [NonDiscoverable("iTunes", "iTunes.exe")]
  public class iTunes : iNonDiscoverableGame {
    public string Name {
      get { return "iTunes"; }
    }

    public iGameGroup Group { get; set; }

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
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "iTunes"); }
    }

    public string ExePath { get; set; }
  }
}
