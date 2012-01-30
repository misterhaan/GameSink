using System;
using System.IO;

namespace au.Applications.GameSink.Games {
  /// <summary>
  /// Spore is a simulation / family game from Maxis.  GameSink backs up
  /// downloaded and unshared creations as well as saved planets.  If the
  /// Galactic Adventures expansion is installed, saved captains are also
  /// backed up.
  /// </summary>
  [NonDiscoverable("Spore", "SporeApp.exe")]
  public class Spore : iNonDiscoverableGame {
    public string Name {
      get { return "Spore"; }
    }

    public iGameGroup Group { get; set; }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          DirectoryInfo sporeAppData = new DirectoryInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SPORE"));
          if(sporeAppData.Exists)
            foreach(DirectoryInfo subdir in sporeAppData.GetDirectories())
              _sinkFileList.AddFiles(subdir.FullName);
          _sinkFileList.AddFiles(sporeAppData.FullName, "*.package");
          DirectoryInfo sporeCreations = new DirectoryInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Spore Creations"));
          if(sporeCreations.Exists)
            foreach(DirectoryInfo subdir in sporeCreations.GetDirectories())
              _sinkFileList.AddFiles(subdir.FullName);
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile); }
    }

    public string ExePath { get; set; }
  }
}
