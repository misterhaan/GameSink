// List all games that sync using the Steam cloud here, in alphabetical order.
// Extending CloudGame means all that needs to be done is specify the
// Discoverable attribute with the directory name and override the abstract
// Name property with the display name for the game.
//
// Move a game into the Verified Cloud Games region (alphabetical order) once
// you have created save data and then installed the game on a fresh system and
// verified your save data came with it.

namespace au.Applications.GameSink.Steam.Cloud {
  #region Verified Cloud Games
  /// <summary> 
  /// Deus Ex: Human Revolution is an action roleplaying game from Eidos
  /// Montreal.  It is a Steamworks title that syncs with Steam Cloud.
  /// </summary>
  [Discoverable("deus ex - human revolution")]
  public class DeusExHumanRevolution : CloudGame { public override string Name { get { return "Deus Ex: Human Revolution"; } } }

  /// <summary>
  /// From Dust is a simulation / adventure game from Ubisoft Montpellier.
  /// It is a Uplay game that syncs its own saves.
  /// </summary>
  [Discoverable("from dust")]
  public class FromDust : CloudGame { public override string Name { get { return "From Dust"; } } }

  /// <summary>
  /// Plants vs. Zombies: Game of the Year is a startegy game from PopCap
  /// Games, Inc.  It is a Steamworks title that syncs with Steam Cloud.
  /// </summary>
  [Discoverable("plants vs zombies")]
  public class PlantsVsZombiesGOTY : CloudGame { public override string Name { get { return "Plants vs. Zombies: Game of the Year"; } } }

  /// <summary>
  /// Revenge of the Titans is an indie action / strategy game from Puppygames.
  /// It is a Steamworks title that syncs with Steam Cloud.
  /// </summary>
  [Discoverable("revenge of the titans")]
  public class RevengeOfTheTitans : CloudGame { public override string Name { get { return "Revenge of the Titans"; } } }

  /// <summary>
  /// Sid Meier's Civilization V is a strategy game from Firaxis Games.  It is
  /// a Steamworks title that supports saving games to the Steam Cloud.
  /// Players should use the Steam Cloud save support if they want their games
  /// backed up.
  /// </summary>
  [Discoverable("sid meier's civilization v")]
  public class CivilizationV : CloudGame { public override string Name { get { return "Sid Meier's Civilization V"; } } }

  /// <summary>
  /// Toki Tori is an indie casual game from Two Tribes.  The Steam version
  /// already syncs with Steam Cloud.
  /// </summary>
  [Discoverable("toki tori")]
  public class TokiTori : CloudGame { public override string Name { get { return "Toki Tori"; } } }

  /// <summary>
  /// Trine is an indie action game from Frozenbyte.  The Steam version already
  /// syncs with Steam Cloud.
  /// </summary>
  [Discoverable("trine")]
  class Trine : CloudGame { public override string Name { get { return "Trine"; } } }
  #endregion verified cloud games

  /// <summary>
  /// Alien Swarm is an action game from Valve.  It is a Steamworks title that
  /// syncs with Steam Cloud.
  /// </summary>
  [Discoverable("alien swarm")]
  public class AlienSwarm : CloudGame { public override string Name { get { return "Alien Swarm"; } } }

  /// <summary>
  /// Dungeon Defenders is an indie action / strategy / rpg from Trendy
  /// Entertainment.  It is a Steamworks title that syncs with Steam Cloud.
  /// </summary>
  [Discoverable("dungeon defenders")]
  public class DungeonDefenders : CloudGame { public override string Name { get { return "Dungeon Defenders"; } } }

  /// <summary>
  /// Greed Corp is a strategy game from W!Games.  It is a Steamworks title
  /// that syncs with Steam Cloud.
  /// </summary>
  [Discoverable("greed corp")]
  public class GreedCorp : CloudGame { public override string Name { get { return "Greed Corp"; } } }

  /// <summary>
  /// Left 4 Dead is an action game from Valve.  It is a Steamworks title that
  /// syncs with Steam Cloud.
  /// </summary>
  [Discoverable("left 4 dead")]
  public class Left4Dead : CloudGame { public override string Name { get { return "Left 4 Dead"; } } }

  /// <summary>
  /// Nuclear Dawn is an action / strategy game from InterWave Studios.  It is
  /// a Steamworks title that syncs with Steam Cloud.
  /// </summary>
  [Discoverable("nuclear dawn")]
  public class NuclearDawn : CloudGame { public override string Name { get { return "Nuclear Dawn"; } } }

  /// <summary>
  /// Sanctum is an indie action / casual / strategy game from Coffee Stain
  /// Studios.  It is a Steamworks title that syncs with Steam Cloud.
  /// </summary>
  [Discoverable("sanctum")]
  public class Sanctum : CloudGame { public override string Name { get { return "Sanctum"; } } }

  /// <summary>
  /// Serious Sam HD: The First Encounter is an action game from Croteam.  It
  /// is a Steamworks title that syncs with Steam Cloud.
  /// </summary>
  [Discoverable("serious sam hd the first encounter")]
  public class SeriousSamHdFirstEncounter : CloudGame { public override string Name { get { return "Serious Sam HD: The First Encounter"; } } }

  /// <summary>
  /// Serious Sam HD: The Second Encounter is an action game from Croteam.  It
  /// is a Steamworks title that syncs with Steam Cloud.
  /// </summary>
  [Discoverable("serious sam hd the second encounter")]
  public class SeriousSamHdSecondEncounter : CloudGame { public override string Name { get { return "Serious Sam HD: The Second Encounter"; } } }

  /// <summary>
  /// Trine 2 is an indie action game from Frozenbyte.  The Steam version already
  /// syncs with Steam Cloud.
  /// </summary>
  [Discoverable("trine 2")]
  class Trine2 : CloudGame { public override string Name { get { return "Trine 2"; } } }
}
