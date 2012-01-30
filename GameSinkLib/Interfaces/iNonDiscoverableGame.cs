namespace au.Applications.GameSink {
  /// <summary>
  /// A game GameSink can back up but cannot automatically discover.
  /// </summary>
  public interface iNonDiscoverableGame : iGame {
    /// <summary>
    /// Game program executable.
    /// </summary>
    new string ExePath { get; set; }
  }
}
