namespace au.Applications.GameSink {
  /// <summary>
  /// Something that can be backed up by GameSink.  This includes games as well
  /// as groups of games such as Steam games.
  /// </summary>
  public interface iSinkable {
    /// <summary>
    /// Human-readable name of the sinkable object.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Group this item belongs to.
    /// </summary>
    iGameGroup Group { set; }
  }
}
