using System;
using System.IO;

namespace au.Applications.GameSink.Games {
  /// <summary>
  /// Jagged Alliance 2 v1.13 is a community modification for a strategy game
  /// from Sir-Tech.  GameSink backs up its saved games.
  /// </summary>
  [NonDiscoverable("Jagged Alliance 2 v1.13", "ja2.exe")]
  public class JaggedAlliance2v1_13 : iNonDiscoverableGame {
    public string Name { get { return "Jagged Alliance 2 v1.13"; } }

    public iGameGroup Group { get; set; }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.BasePath = BasePath;
          DirectoryInfo profiles = new DirectoryInfo(BasePath);
          if(profiles.Exists)
            foreach(DirectoryInfo profile in profiles.GetDirectories()) {
              string savedir = Path.Combine(profile.FullName, "SavedGames");
              if(Directory.Exists(savedir))
                _sinkFileList.AddEverything(savedir);
            }
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Path.GetDirectoryName(ExePath), "Profiles"); }
    }

    public string ExePath { get; set; }
  }
}
