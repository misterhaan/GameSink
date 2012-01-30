using System;

namespace au.Applications.GameSink {
  /// <summary>
  /// Attribute for classes representing discoverable items, and which directory name they can be discovered in.
  /// </summary>
  public class Discoverable : Attribute {
    /// <summary>
    /// Relative directory name the item can be discovered in.
    /// </summary>
    public string Dir { get; set; }

    /// <summary>
    /// Marks a class as a discoverable item and specifies the directory in which it can be discovered.
    /// </summary>
    /// <param name="dir">Relative directory name the item can be discovered in.</param>
    public Discoverable(string dir) {
      Dir = dir;
    }
  }
}
