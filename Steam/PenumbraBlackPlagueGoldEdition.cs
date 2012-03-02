using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// Penumbra: Black Plague is an adventure game from Frictional Games.  The
  /// Steam version also includes Penumbra: Requiem.  GameSink backs up the
  /// game saves for both, or whichever is present.
  /// </summary>
  [Discoverable("penumbra black plague")]
  public class PenumbraBlackPlagueGoldEdition : iDiscoverableGame {
    public string Name { get { return "Penumbra Black Plague Gold Edition"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.BasePath = BasePath;
          string bpBase = Path.Combine(BasePath, "Black Plague", "save");
          if(Directory.Exists(bpBase)) {
            _sinkFileList.AddFiles(Path.Combine(bpBase, "auto"), "*.sav");
            _sinkFileList.AddFiles(Path.Combine(bpBase, "favorite"), "*.sav");
            _sinkFileList.AddFiles(Path.Combine(bpBase, "spot"), "*.sav");
          }
          string rBase = Path.Combine(BasePath, "Requiem", "save");
          if(Directory.Exists(rBase)) {
            _sinkFileList.AddFiles(Path.Combine(rBase, "auto"), "*.sav");
            _sinkFileList.AddFiles(Path.Combine(rBase, "favorite"), "*.sav");
            _sinkFileList.AddFiles(Path.Combine(rBase, "spot"), "*.sav");
          }
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Penumbra"); }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "penumbra black plague", "redist", "Penumbra.exe"); }
    }
  }
}
