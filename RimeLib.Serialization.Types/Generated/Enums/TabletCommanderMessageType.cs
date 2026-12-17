///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

namespace RimeLib.Serialization.Types;

/// <summary>TabletCommanderMessageType, in Warsaw: every game's members, numbered by Rime, never written to a file.</summary>
public enum TabletCommanderMessageType
{
	TabletCommanderMessageType_TryConnect,
	TabletCommanderMessageType_ConnectionApproved,
	TabletCommanderMessageType_ConnectionDenied,
	TabletCommanderMessageType_Ping,
	TabletCommanderMessageType_Pong,
	TabletCommanderMessageType_JoinServer,
	TabletCommanderMessageType_LeaveServer,
	TabletCommanderMessageType_LoadLevel,
	TabletCommanderMessageType_LoadLevelPlayerData,
	TabletCommanderMessageType_LoadLevelActionStates,
	TabletCommanderMessageType_LoadLevelLevolutionStates,
	TabletCommanderMessageType_LoadLevelSquadBarData,
	TabletCommanderMessageType_LoadLevelRushData,
	TabletCommanderMessageType_StartMatch,
	TabletCommanderMessageType_EndMatch,
	TabletCommanderMessageType_ActionEnteredState,
	TabletCommanderMessageType_TriggerAction,
	TabletCommanderMessageType_AbortAction,
	TabletCommanderMessageType_AcknowledgedAction,
	TabletCommanderMessageType_DeniedAction,
	TabletCommanderMessageType_PlayerKilled,
	TabletCommanderMessageType_LevolutionTriggered,
	TabletCommanderMessageType_PlayerJoined,
	TabletCommanderMessageType_PlayerLeft,
	TabletCommanderMessageType_ScoringEvent,
	TabletCommanderMessageType_RoundOver,
	TabletCommanderMessageType_ScoreBoard,
	TabletCommanderMessageType_GainAward,
	TabletCommanderMessageType_GainRank,
	TabletCommanderMessageType_MutinyCompleted,
	TabletCommanderMessageType_ChangedSelectedSquad,
	TabletCommanderMessageType_CombatAreaUpdated,
	TabletCommanderMessageType_EnemyCommanderChanged,
	TabletCommanderMessageType_ChatMessage,
	TabletCommanderMessageType_CommanderSwitchedTeam,
	TabletCommanderMessageType_ClientHasLoadedLevel,
	TabletCommanderMessageType_CarrierState,
	TabletCommanderMessageType_Assignment,
	TabletCommanderMessageType_Count,
}
