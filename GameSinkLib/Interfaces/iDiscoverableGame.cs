namespace au.Applications.GameSink {
  /// <summary>
  /// A game that can be discovered in a common install directory.  Any class
  /// implementing this interface should also define the Discoverable property
  /// to specify the directory name in the common install directory.
  /// </summary>
  public interface iDiscoverableGame : iGame {
    /// <summary>
    /// Whether the game should by synced by GameSink.  Games that already do
    /// their own syncing like with Steam Cloud will have false here.
    /// </summary>
    bool NeedSink { get; }
  }
}
