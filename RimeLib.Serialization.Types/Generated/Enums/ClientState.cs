///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

namespace RimeLib.Serialization.Types;

/// <summary>ClientState, in Venice, Warsaw: every game's members, numbered by Rime, never written to a file.</summary>
public enum ClientState
{
	ClientState_WaitingForStaticBundleLoad,
	ClientState_LoadProfileOptions,
	ClientState_LostConnection,
	ClientState_Startup,
	ClientState_StartServer,
	ClientState_WaitingForLevel,
	ClientState_StartLoadingLevel,
	ClientState_WaitingForLevelLoaded,
	ClientState_WaitingForLevelLink,
	ClientState_LevelLinked,
	ClientState_WaitingUIIngame,
	ClientState_Ingame,
	ClientState_ConnectToServer,
	ClientState_WaitingUILoading,
	ClientState_WaitingUIUnload,
	ClientState_None,
	ClientState_WaitingForUnload,
	ClientState_WaitingForGhosts,
	ClientState_LeaveIngame,
	ClientState_ShuttingDown,
	ClientState_Shutdown,
}
