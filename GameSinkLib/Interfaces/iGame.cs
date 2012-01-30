namespace au.Applications.GameSink {
  /// <summary>
  /// A game that GameSink can back up (if it’s not already being backed up).
  /// </summary>
  public interface iGame : iSinkable {
    /// <summary>
    /// List of files to back up.  Create a SinkFileList object (cache it as it
    /// will be accessed multiple times) and add files to it.
    /// </summary>
    SinkFileList SinkFileList { get; }

    /// <summary>
    /// Common path that contains save files.
    /// </summary>
    string BasePath { get; }

    /// <summary>
    /// Game program executable.
    /// </summary>
    string ExePath { get; }
  }
}
