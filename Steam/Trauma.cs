using System;
using System.IO;

namespace au.Applications.GameSink.Steam {
  /// <summary>
  /// TRAUMA is an indie adventure / casual game from Krystian Majewski.
  /// GameSink backs up its save file.
  /// </summary>
  [Discoverable("trauma")]
  public class Trauma : iDiscoverableGame {
    public string Name { get { return "TRAUMA"; } }

    public iGameGroup Group { get; set; }

    public bool NeedSink { get { return true; } }

    public SinkFileList SinkFileList {
      get {
        if(_sinkFileList == null) {
          _sinkFileList = new SinkFileList();
          _sinkFileList.AddFile(Path.Combine(BasePath, "trauma.sol"));
        }
        return _sinkFileList;
      }
    }
    private SinkFileList _sinkFileList = null;

    public string BasePath {
      get { 
        string shared = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Macromedia", "Flash Player", "#SharedObjects");
        string[] profiles = Directory.GetDirectories(shared);
        if(profiles.Length == 1)
          return Path.Combine(profiles[0], "localhost");
        foreach(string profile in profiles)
          if(File.Exists(Path.Combine(profile, "localhost", "trauma.sol")))
            return Path.Combine(profile, "localhost");
        throw new Exception("TRAUMA save location does not yet exist and is randomly determined.  Start the game first to create the save location before sinking.");
      }
    }

    public string ExePath {
      get { return Path.Combine(((SteamGameGroup)Group).InstallPath, "trauma", "trauma_data", "trauma.ico"); }
    }
  }
}
