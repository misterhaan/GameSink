using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace au.Applications.GameSink {
  /// <summary>
  /// Group of known games on this machine.
  /// </summary>
  public class SinkGameGroup : iGameGroup, iNeedSettings {
    private List<iSinkable> _games;

    /// <summary>
    /// GameSink settings.
    /// </summary>
    public Settings Settings { get; set; }

    /// <summary>
    /// List of games and groups to back up.  Groups may contain games that do not need to be backed up.
    /// </summary>
    public List<iSinkable> Games {
      get {
        if(_games == null) {
          _games = new List<iSinkable>();
          foreach(string typeName in Settings.NonDiscoverableGames.Keys)
            if(File.Exists(Settings.NonDiscoverableGames[typeName])) {
              iNonDiscoverableGame game = (iNonDiscoverableGame)Activator.CreateInstance(Type.GetType(typeName));
              game.ExePath = Settings.NonDiscoverableGames[typeName];
              _games.Add(game);
            } else
              Trace.WriteLine("au.Applications.GameSink.SinkGameGroup.Games WARNING:  Not loading NonDiscoverableGame " + typeName + " -- file not found:  " + Settings.NonDiscoverableGames[typeName]);
          GetGameGroups();
        }
        return _games;
      }
    }

    /// <summary>
    /// Find and load game groups from other DLL files in the same directory as this one.
    /// </summary>
    private void GetGameGroups() {
      foreach(FileInfo dll in new FileInfo(Assembly.GetExecutingAssembly().Location).Directory.GetFiles("*.dll"))
        if(dll.FullName != Assembly.GetExecutingAssembly().Location) {  // don't need to look at this class' assembly
          foreach(Type type in Assembly.LoadFile(dll.FullName).GetTypes())
            if(typeof(iGameGroup).IsAssignableFrom(type) && typeof(iSinkable).IsAssignableFrom(type)) {
              iGameGroup game = (iGameGroup)Activator.CreateInstance(type);
              if(game is iNeedSettings)
                ((iNeedSettings)game).Settings = Settings;
              _games.Add((iSinkable)game);
            }
        }
    }
  }
}
