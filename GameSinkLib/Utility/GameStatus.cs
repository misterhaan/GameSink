using System;

namespace au.Applications.GameSink {
  /// <summary>
  /// Modified times of the active save files and the backup.
  /// </summary>
  public struct GameStatus {
    /// <summary>
    /// Latest modified time for the save files the game is using.
    /// </summary>
    public DateTime? Active;
    /// <summary>
    /// Last modified time of the backup file.
    /// </summary>
    public DateTime? Backup;

    /// <summary>
    /// Modified times of the active save files and the backup.
    /// </summary>
    /// <param name="active">Latest modified time for the save files the game is using.</param>
    /// <param name="backup">Last modified time of the backup file.</param>
    public GameStatus(DateTime? active, DateTime? backup) {
      Active = active;
      Backup = backup;
    }
  }
}
