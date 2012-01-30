namespace au.Applications.GameSink {
  /// <summary>
  /// A game that GameSink does not need to back up because it backs itself up.
  /// </summary>
  public abstract class CloudGame : iDiscoverableGame {
    public abstract string Name { get; }
    public bool NeedSink { get { return false; } }
    public SinkFileList SinkFileList { get { return null; } }
    public string BasePath { get { return null; } }
    public string ExePath { get { return null; } }
    public iGameGroup Group { set; get; }
  }
}
