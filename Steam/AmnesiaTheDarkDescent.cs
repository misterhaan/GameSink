using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Amnesia: The Dark Descent is an indie action adventure game from
  /// Frictional Games.  GameSink backs up its profiles (with saves) and
  /// configuration.
  /// </summary>
  [Discoverable("amnesia the dark descent")]
  public class AmnesiaTheDarkDescent : iDiscoverableGame {
    public string Name { get { return "Amnesia: The Dark Descent"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          if(Directory.Exists(BasePath)) {
            foreach(DirectoryInfo profile in new DirectoryInfo(BasePath).GetDirectories())
              _sinkFileList.AddFiles(profile.FullName);
            _sinkFileList.AddFiles(BasePath, "main_settings.cfg");
          }
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Amnesia", "Main"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "amnesia the dark descent", "Amnesia.exe"); }
    }
  }
}
