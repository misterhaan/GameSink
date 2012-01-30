namespace au.Applications.GameSink {
  /// <summary>
  /// A class that has settings.
  /// </summary>
  public interface iNeedSettings {
    /// <summary>
    /// GameSink settings object.  Some classes may keep a reference only to a subset of settings.
    /// </summary>
    Settings Settings { set; }
  }
}
