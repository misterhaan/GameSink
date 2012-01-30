using System;

namespace au.Applications.GameSink {
  /// <summary>
  /// Attribute for classes representing non-discoverable games, providing the name of the game as well as the main executable file.
  /// </summary>
  public class NonDiscoverable : Attribute {
    /// <summary>
    /// Display name of the game.  Should match the class' Name property.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Filename of the game's main executable file, without path.
    /// </summary>
    public string ExeFile { get;set;}

    /// <summary>
    /// Specifies the display name and exe filename of a nondiscoverable game.
    /// </summary>
    /// <param name="name">Display name of the game.  Should match the class' Name property.</param>
    /// <param name="exeFile">Filename of the game's main executable file, without path.</param>
    public NonDiscoverable(string name, string exeFile) {
      Name = name;
      ExeFile = exeFile;
    }
  }
}
