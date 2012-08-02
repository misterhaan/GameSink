using System;
using System.Collections.Generic;

namespace au.Applications.GameSink.CLI {
  /// <summary>
  /// Command-line utility for automatically backing up games that have been
  /// played since the last backup.  Intended to be scheduled through task
  /// scheduler or as a Windows startup shortcut.
  /// </summary>
  public class GameSinkBackup {
    static int Main(string[] args) {
      return (int)Run();
    }

    /// <summary>
    /// Find checked games that need to be backed up and back them up.
    /// </summary>
    /// <returns></returns>
    private static ExitCode Run() {
      Settings settings = new Settings();
      if(!settings.SinkPathExists) {
        Console.Error.WriteLine("Game backup location not configured or inaccessible.  Run GameSink to check configuration or switch from mapped drive letter to UNC path, or verify permissions.");
        return ExitCode.NotConfigured;
      }
      SinkGameGroup group = new SinkGameGroup();
      group.Settings = settings;
      List<iGame> games = GetCheckedGames(group, settings.CheckedGames);
      Console.WriteLine("Checking {0} games for backup:", games.Count);
      SinkEngine engine = new SinkEngine(settings);
      List<iGame> backup = new List<iGame>();
      foreach(iGame game in games) {
        GameStatus status = engine.GetGameStatus(game);
        if(!status.Active.HasValue)
          Console.WriteLine("{0} does not have any current save files, so will not be backed up.", game.Name);
        else
          if(status.Backup.HasValue && status.Backup.Value > status.Active.Value)
            Console.WriteLine("{0}’s save files have not changed since last backed up.", game.Name);
          else {
            backup.Add(game);
            Console.WriteLine("{0} does not have a current backup.", game.Name);
          }
      }
      if(backup.Count > 0) {
        Console.WriteLine();
        Console.WriteLine("{0} games need to be backed up:", backup.Count);
        foreach(iGame game in backup) {
          engine.BackupGame(game);
          Console.WriteLine("{0} backed up.", game.Name);
        }
      }
      return ExitCode.Success;
    }

    /// <summary>
    /// Filter the games in the group (and its subgroups, if any) to just the ones 
    /// </summary>
    /// <param name="group">Group of games to filter.</param>
    /// <param name="check">Full type names of checked games.</param>
    /// <returns>List of checked games.</returns>
    private static List<iGame> GetCheckedGames(iGameGroup group, List<string> check) {
      List<iGame> chkGames = new List<iGame>();
      foreach(iSinkable item in group.Games) {
        if(item is iGameGroup)
          chkGames.AddRange(GetCheckedGames(item as iGameGroup, check));
        else if(item is iGame && check.Contains(item.GetType().FullName))
          chkGames.Add(item as iGame);
      }
      return chkGames;
    }

    private enum ExitCode {
      Success = 0,
      NotConfigured = 14001,  // 1610 also could make sense here
    }
  }
}
