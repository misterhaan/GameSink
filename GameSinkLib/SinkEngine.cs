using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Text.RegularExpressions;

namespace au.Applications.GameSink {
  /// <summary>
  /// The backup / restore engine of GameSink.
  /// </summary>
  public class SinkEngine : iNeedSettings {
    /// <summary>
    /// How much data to read at a time when backing up or restoring a file.
    /// </summary>
    private const int CHUNK = 16384;

    /// <summary>
    /// GameSink settings object.
    /// </summary>
    public Settings Settings { get; set; }

    /// <summary>
    /// Initialize a new backup / restore engine with the given settings.
    /// </summary>
    /// <param name="settings"></param>
    public SinkEngine(Settings settings) {
      Settings = settings;
    }

    /// <summary>
    /// Back up the specified games.
    /// </summary>
    /// <param name="games">List of games to back up</param>
    /// <returns>Whether the games were backed up</returns>
    public bool BackupGames(List<iGame> games) {
      if(!Settings.SinkPathExists)
        return false;
      foreach(iGame game in games) {
        if(!(game is iDiscoverableGame) || ((iDiscoverableGame)game).NeedSink)
          BackupGame(game);
      }
      return true;
    }

    /// <summary>
    /// Back up the specified game.
    /// </summary>
    /// <param name="game">Game to back up</param>
    public void BackupGame(iGame game) {
      using(Package zip = ZipPackage.Open(GetBackupFilename(game), FileMode.Create, FileAccess.ReadWrite, FileShare.None)) {
        foreach(string file in game.SinkFileList.RelFilenames) {
          PackagePart part = zip.CreatePart(MakePartUri(file), "", CompressionOption.Maximum);
          using(FileStream stream = File.Open(Path.Combine(game.SinkFileList.BasePath, file), FileMode.Open, FileAccess.Read, FileShare.Read)) {
            CopyStream(stream, part.GetStream());
          }
        }
      }
    }

    /// <summary>
    /// Restore the specified games from backup.
    /// </summary>
    /// <param name="games">List of games to restore</param>
    /// <returns>Whether the games were restored</returns>
    public bool RestoreGames(List<iGame> games) {
      if(!Settings.SinkPathExists)
        return false;
      foreach(iGame game in games) {
        if(!(game is iDiscoverableGame) || ((iDiscoverableGame)game).NeedSink)
          RestoreGame(game);
      }
      return true;
    }

    /// <summary>
    /// Restore the specified game from backup.
    /// </summary>
    /// <param name="game">Game to restore</param>
    public void RestoreGame(iGame game) {
      using(Package zip = ZipPackage.Open(GetBackupFilename(game), FileMode.Open, FileAccess.Read, FileShare.Read)) {
        foreach(PackagePart part in zip.GetParts()) {
          FileInfo saveFile = new FileInfo(Path.Combine(game.BasePath, GetRelFilename(part.Uri)));
          if(!saveFile.Directory.Exists)
            saveFile.Directory.Create();
          using(FileStream stream = saveFile.Open(FileMode.Create, FileAccess.Write, FileShare.None)) {
            CopyStream(part.GetStream(), stream);
          }
        }
      }
    }

    /// <summary>
    /// Looks up the dates for the game's save files and backup files.
    /// </summary>
    /// <param name="game">Game to look up status</param>
    /// <returns>Dates for the game's save files and backup files</returns>
    public GameStatus GetGameStatus(iGame game) {
      DateTime? active = null;
      DateTime? backup = null;
      foreach(string file in game.SinkFileList.AbsFilenames)
        active = Latest(active, File.GetLastWriteTime(file));
      if(Settings.SinkPathExists) {
        string backupName = GetBackupFilename(game);
        if(File.Exists(backupName))
          backup = File.GetLastWriteTime(backupName);
      }
      return new GameStatus(active, backup);
    }

    /// <summary>
    /// Get the full path to the backup file for the specified game.
    /// </summary>
    /// <param name="game">Game to find the backup file for</param>
    /// <returns>Backup file path</returns>
    private string GetBackupFilename(iGame game) {
      return Path.Combine(Settings.SinkPath, Regex.Replace(game.Name, "[^A-Za-z0-9 _-]", "") + ".gamesink");
    }

    /// <summary>
    /// Translate a relative filename into the form of URI acceptable for a PackagePart.
    /// </summary>
    /// <param name="relFilename">Relative filename in the form SubDirectory1\SubDirectory2\filename.ext</param>
    /// <returns>PackagePart-compatible URI</returns>
    private Uri MakePartUri(string relFilename) {
      return new Uri("/" + relFilename.Replace(Path.DirectorySeparatorChar, '/').Replace("%", "%25").Replace(" ", "%20"), UriKind.Relative);
    }

    /// <summary>
    /// Translate a PackagePart URI into a relative filename.
    /// </summary>
    /// <param name="uri">PackagePart URI</param>
    /// <returns>Relative filename</returns>
    private string GetRelFilename(Uri uri) {
      return uri.ToString().TrimStart('/').Replace('/', Path.DirectorySeparatorChar).Replace("%20", " ").Replace("%25", "%");
    }

    /// <summary>
    /// Copy an entire stream to another stream.
    /// </summary>
    /// <param name="source">Stream to copy from</param>
    /// <param name="dest">Stream to copy to</param>
    private void CopyStream(Stream source, Stream dest) {
      byte[] buffer = new byte[CHUNK];
      int len = 0;
      while((len = source.Read(buffer, 0, CHUNK)) > 0)
        dest.Write(buffer, 0, len);
    }

    /// <summary>
    /// Compare two dates to find the latest one.
    /// </summary>
    /// <param name="a">DateTime to compare, or null to choose b</param>
    /// <param name="b">DateTime to compare</param>
    /// <returns></returns>
    private DateTime Latest(DateTime? a, DateTime b) {
      if(!a.HasValue || b.CompareTo(a.Value) > 0)
        return b;
      return a.Value;
    }
  }
}
