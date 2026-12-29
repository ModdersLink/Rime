///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BFServerSettings, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// Default of SystemSettings.Name: "BFServer" in DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IBFServerSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of BFServerSettings.RoundRestartCountdown, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// float: 'Float32' from MOHW.<br/>
		/// </remarks>
		public union RoundRestartCountdownUnion(int, float);

		/// <remarks>
		/// GatewayReauthenticationTime: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 60.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float GatewayReauthenticationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GatewayReauthenticationTries: 'Int32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 5 in Casablanca, Kingston.<br/>
		/// </remarks>
		int GatewayReauthenticationTries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableTeamSwitchRoundProgressThreshold: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: -1 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int DisableTeamSwitchRoundProgressThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTeamForPlayerTag: 'CString' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string ForceTeamForPlayerTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTeamForPlayerTagTeam: 'Int32' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int ForceTeamForPlayerTagTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSquadForPlayerTag: 'CString' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string ForceSquadForPlayerTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSquadForPlayerTagSquad: 'Int32' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int ForceSquadForPlayerTagSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTeamAndSquadForPlayers: 'CString' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string ForceTeamAndSquadForPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceNametagForPlayers: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string ForceNametagForPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoInteractivityTimeoutTime: 'Float32' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 300.0 in Casablanca, DAI, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float NoInteractivityTimeoutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoInteractivityThresholdLimit: 'Float32' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, DAI, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float NoInteractivityThresholdLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoInteractivityMaxKeyHeldDownTime: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 4.5 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float NoInteractivityMaxKeyHeldDownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoInteractivityBanRoundCount: 'UInt32' in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in Casablanca, DAI, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		uint NoInteractivityBanRoundCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamKillCountForKick: 'UInt32' in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 6 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, 5 in Venice.<br/>
		/// </remarks>
		uint TeamKillCountForKick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamKillValueForKick: 'Float32' in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 5.1 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, 4.1 in Venice.<br/>
		/// </remarks>
		float TeamKillValueForKick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamKillValueIncrease: 'Float32' in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float TeamKillValueIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamKillValueDecreasePerSecond: 'Float32' in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.05 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float TeamKillValueDecreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamKillKickForBan: 'UInt32' in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 3 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, 0 in Venice.<br/>
		/// </remarks>
		uint TeamKillKickForBan
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundMaxPlayerCount: 'Int32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: -1 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int RoundMaxPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundMinPlayerCount: 'Int32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: -1 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int RoundMinPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundLockdownCountdown: 'Int32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: -1 in Casablanca, Kingston, Tunguska, 10 in Havana, PVZGW1, 15 in Venice, Warsaw.<br/>
		/// </remarks>
		int RoundLockdownCountdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundRestartCountdown: 'Int32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw, 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: -1 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		RoundRestartCountdownUnion RoundRestartCountdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundWarmupTimeout: 'Int32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 600 in Casablanca, Kingston, PVZGW1, Tunguska, Venice, Warsaw, 45 in Havana.<br/>
		/// </remarks>
		int RoundWarmupTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerPreset: 'CString' in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "NORMAL" in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw, "" in MOHW.<br/>
		/// </remarks>
		string ServerPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerType: 'CString' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, none in Glacier.<br/>
		/// Default: "RANKED" in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string ServerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerMode: 'CString' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: "MP" in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		string ServerMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerExperience: 'CString' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string ServerExperience
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerDescription: 'CString' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string ServerDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerMessage: 'CString' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string ServerMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAdministrationSettings: 'CString' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string ServerAdministrationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAdministrationMapRotation: 'CString' in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string ServerAdministrationMapRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAdministrationMapRotationInformation: 'CString' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string ServerAdministrationMapRotationInformation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spectators: 'CString' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string Spectators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamSwitchImbalanceLimit: 'UInt32' in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 2 in Casablanca, DAI, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		uint TeamSwitchImbalanceLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameSize: 'UInt32' in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		uint GameSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameMod: 'CString' in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string GameMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultVoiceChannel: 'VoiceChannel' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier, none in MOHW, Venice.<br/>
		/// Default: 1 in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		VoiceChannel DefaultVoiceChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathmatchFriendZoneFallbackCount: 'Int32' in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: -1 in Casablanca, DAI, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int DeathmatchFriendZoneFallbackCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternateEORTimeout: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: -1.0 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float AlternateEORTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumSoldierCorpses: 'Int32' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 10 in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int MaxNumSoldierCorpses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommanderRankThreshold: 'Int32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 10 in Casablanca, Kingston, PVZGW1, Tunguska, Warsaw, 0 in Havana.<br/>
		/// </remarks>
		int CommanderRankThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowRankLimit: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 10 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int LowRankLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketBleedRateModifier: 'Float32' in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		float TicketBleedRateModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackendConnectDelay: 'Float32' in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		float BackendConnectDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModeObjectiveShuffle: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: -1 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int ModeObjectiveShuffle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventWelcomeTimer: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int EventWelcomeTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PasswordVerificationWindow: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 20.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float PasswordVerificationWindow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictTimeDeathKillTradeDistance: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float RestrictTimeDeathKillTradeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictTimeDeathKillTradeTime: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0.01 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float RestrictTimeDeathKillTradeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurveyId: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string SurveyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSpawnEnableEnemyProximityChecks: 'Int32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: -1 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		int SquadSpawnEnableEnemyProximityChecks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSpawnNearbyEnemyDistance: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float SquadSpawnNearbyEnemyDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSpawnEnemyVisibleRecheckTime: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float SquadSpawnEnemyVisibleRecheckTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSpawnMaxCloseEnemyLimit: 'Int32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: -1 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		int SquadSpawnMaxCloseEnemyLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSpawnNewSpawnDelay: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float SquadSpawnNewSpawnDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSpawnResetToDeployOnDeathTooLateTime: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float SquadSpawnResetToDeployOnDeathTooLateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SchematicsSpawnProtectionTime: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float SchematicsSpawnProtectionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointSystemPointsMultiplier: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float PointSystemPointsMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FCL: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int FCL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FCLDSMin: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.4 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float FCLDSMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FCLDSMaxMoves: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 20 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int FCLDSMaxMoves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TFCL: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int TFCL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FCLMinFreqFactor: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.2 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float FCLMinFreqFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FCLMinFreqDistFactor: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.4 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float FCLMinFreqDistFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAuthoritativeBulletDamageThreshold: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 3.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float ServerAuthoritativeBulletDamageThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAuthoritativeBulletDamageReportThreshold: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 20.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float ServerAuthoritativeBulletDamageReportThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSpottingNoTestDistance: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 10.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float ServerSpottingNoTestDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSpottingTestThresholdDegree: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 20.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float ServerSpottingTestThresholdDegree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TiebreakerRoundLimit: 'Int32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1 in Casablanca, Kingston.<br/>
		/// </remarks>
		int TiebreakerRoundLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyInfoBrowserListSubscriptionRetryTimeSeconds: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 60.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float PartyInfoBrowserListSubscriptionRetryTimeSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyInfoBrowserListSubscriptionMaxRetryAttempts: 'UInt32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 5 in Casablanca, Kingston.<br/>
		/// </remarks>
		uint PartyInfoBrowserListSubscriptionMaxRetryAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadLeaderMutinyTimer: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 120.0 in Casablanca.<br/>
		/// </remarks>
		float SquadLeaderMutinyTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BadFrameBucketType: 'BadFrameBucketType' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 3 in Casablanca, Kingston.<br/>
		/// </remarks>
		BadFrameBucketType BadFrameBucketType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoBalance: 'Boolean' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool AutoBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAutoBalance: 'Boolean' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool OverrideAutoBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableBattlePickups: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool DisableBattlePickups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseGameModeSpecificSkillForBalancing: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool UseGameModeSpecificSkillForBalancing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Balanced: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool Balanced
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsManDownRotationEnabled: 'Boolean' in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, DAI, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool IsManDownRotationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableKillCam: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool EnableKillCam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackKillerInKillCam: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool TrackKillerInKillCam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAlwaysFog: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool EnableAlwaysFog
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapSequencerEnabled: 'Boolean' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool MapSequencerEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EliteKitEnabled: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool EliteKitEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehemothsEnabled: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool BehemothsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketAutoBleed: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool TicketAutoBleed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KickAPlayerOnVIPJoin: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool KickAPlayerOnVIPJoin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysAllowedToSpectate: 'Boolean' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool AlwaysAllowedToSpectate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreakPreRound: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool BreakPreRound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerMapSequencerDebugOutput: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska, true in Kingston.<br/>
		/// </remarks>
		bool ServerMapSequencerDebugOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerMapSequencerResetWithMapList: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool ServerMapSequencerResetWithMapList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAuthoritativeBulletDamage: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool ServerAuthoritativeBulletDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAuthoritativeBulletDamageMismatchReportOnly: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool ServerAuthoritativeBulletDamageMismatchReportOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSpottingTestOcclusion: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool ServerSpottingTestOcclusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSpottingVerification: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool ServerSpottingVerification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockDamageForForcedServerSideHitDetection: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool BlockDamageForForcedServerSideHitDetection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Glicko2SystemDebugOutput: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool Glicko2SystemDebugOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Glicko2SystemForceOpposingTeam: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool Glicko2SystemForceOpposingTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankXPEventsEnabled: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool RankXPEventsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreKitValidation: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool IgnoreKitValidation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerMapSequencerGenerateSingleMapRotations: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool ServerMapSequencerGenerateSingleMapRotations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReinforcementPurchaseResetsMutinyTimer: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool ReinforcementPurchaseResetsMutinyTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreConvertsToRequisitionPoints: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool ScoreConvertsToRequisitionPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadManagerDebugOutput: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool SquadManagerDebugOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MPTournamentDebugOutput: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool MPTournamentDebugOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BannerUrl: 'CString' in DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string BannerUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAdministrationRoundsPerMap: 'UInt32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 2 in DAI, Venice.<br/>
		/// </remarks>
		uint ServerAdministrationRoundsPerMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingSite: 'CString' in DAI, MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: "" in DAI, MOHW, Venice.<br/>
		/// </remarks>
		string PingSite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsKillerCameraEnabled: 'Boolean' in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: true in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool IsKillerCameraEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientVersions: 'BFClientVersionConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AdditionalCodeCls: null, AdditionalDataCls: null, AllowMismatchingCode: false, AllowMismatchingData: false } in Glacier.<br/>
		/// </remarks>
		IBFClientVersionConfig ClientVersions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoInteractivityWarningRatio: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.9 in Glacier.<br/>
		/// </remarks>
		float NoInteractivityWarningRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoInteractivityMouseThresholdLimit: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.01 in Glacier.<br/>
		/// </remarks>
		float NoInteractivityMouseThresholdLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BadFrameBucket: 'BadFrameBucket' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4 in Glacier.<br/>
		/// </remarks>
		BadFrameBucket BadFrameBucket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAllowedCorrectionPayloadSize: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint MaxAllowedCorrectionPayloadSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReusePrimaryControllable: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ReusePrimaryControllable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OversizedCorrectionPayloadIsFatal: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool OversizedCorrectionPayloadIsFatal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FastExit: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool FastExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBOMapSequencer: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseBOMapSequencer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAuthoritativeBulletDamageUseBulletMaterial: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool ServerAuthoritativeBulletDamageUseBulletMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAuthoritativeBulletDamageValidateMaterial: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool ServerAuthoritativeBulletDamageValidateMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundStartReadyPlayersPercentPatch: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 35 in Havana.<br/>
		/// </remarks>
		int RoundStartReadyPlayersPercentPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundStartReadyPlayersPercentRoundBased: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 70 in Havana.<br/>
		/// </remarks>
		int RoundStartReadyPlayersPercentRoundBased
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundsToWin: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 3 in Havana.<br/>
		/// </remarks>
		int RoundsToWin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PunkBusterVersion: 'CString' in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		string PunkBusterVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamSwitchCooldownTime: 'Float32' in Havana, PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1.<br/>
		/// Default: 20.0 in Havana, PVZGW1.<br/>
		/// </remarks>
		float TeamSwitchCooldownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerConfigurationRefreshInterval: 'Int32' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: -1 in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int ServerConfigurationRefreshInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideServerConfigurationStartTime: 'CString' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string OverrideServerConfigurationStartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CTFRoundTimeModifier: 'Float32' in Havana, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Venice.<br/>
		/// Default: 1.0 in Havana, Venice.<br/>
		/// </remarks>
		float CTFRoundTimeModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerGameConfigurationOverride: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string ServerGameConfigurationOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSanityCheckEnabled: 'Boolean' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: false in Havana, Warsaw.<br/>
		/// </remarks>
		bool DataSanityCheckEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceConsolePlayerLimits: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool ForceConsolePlayerLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommanderKillswitchEnabled: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool CommanderKillswitchEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonVirtualAuthoritative: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool NonVirtualAuthoritative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggressiveAutoBalance: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool AggressiveAutoBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InventoryTemplateUpdateKillswitchEnabled: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool InventoryTemplateUpdateKillswitchEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableProviderIdCheck: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool EnableProviderIdCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundStartPlayerCount: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int RoundStartPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundRestartPlayerCount: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int RoundRestartPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundStartCountdown: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float RoundStartCountdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayList: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string PlayList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubMatchOnly: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool ClubMatchOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapVotingEnabled: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool MapVotingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueOnBlue: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool BlueOnBlue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EaOfficial: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool EaOfficial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InActivityTimeOut: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 180.0 in PVZGW1.<br/>
		/// </remarks>
		float InActivityTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InActivityThreshold: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.1 in PVZGW1.<br/>
		/// </remarks>
		float InActivityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZBlazePlaylist: 'CString' in PVZGW1.<br/>
		/// Flags: LayoutImmutable in PVZGW1.<br/>
		/// Default: "" in PVZGW1.<br/>
		/// </remarks>
		string PVZBlazePlaylist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommanderSize: 'UInt32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 4294967295 in PVZGW1.<br/>
		/// </remarks>
		uint CommanderSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZBlazePlaylistEnabled: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: true in PVZGW1.<br/>
		/// </remarks>
		bool PVZBlazePlaylistEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameBalancerMode: 'GameBalancer' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0 in Tunguska.<br/>
		/// </remarks>
		GameBalancer GameBalancerMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoInteractivityPreroundTimeoutTime: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 900.0 in Tunguska.<br/>
		/// </remarks>
		float NoInteractivityPreroundTimeoutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaytestMateUrl: 'CString' in Tunguska.<br/>
		/// Flags: LayoutImmutable in Tunguska.<br/>
		/// Default: "http://playtest.dice.se/api/rcon/" in Tunguska.<br/>
		/// </remarks>
		string PlaytestMateUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaytestMateId: 'CString' in Tunguska.<br/>
		/// Flags: LayoutImmutable in Tunguska.<br/>
		/// Default: "" in Tunguska.<br/>
		/// </remarks>
		string PlaytestMateId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MementoDebugReportEnabled: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool MementoDebugReportEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunMasterWeaponsPresetIndex: 'UInt32' in Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice, Warsaw.<br/>
		/// Default: 0 in Venice, Warsaw.<br/>
		/// </remarks>
		uint GunMasterWeaponsPresetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PremiumStatus: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool PremiumStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoInteractivityTimeoutPlayerCountPerc: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 22 in Warsaw.<br/>
		/// </remarks>
		int NoInteractivityTimeoutPlayerCountPerc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundPlayersReadyPercent: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 33 in Warsaw.<br/>
		/// </remarks>
		int RoundPlayersReadyPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundPlayersReadyMinCount: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 1 in Warsaw.<br/>
		/// </remarks>
		int RoundPlayersReadyMinCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundPlayersReadyBypassTimer: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 180 in Warsaw.<br/>
		/// </remarks>
		int RoundPlayersReadyBypassTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledLevels: 'CString[]' in Warsaw.<br/>
		/// Flags: none in Warsaw.<br/>
		/// </remarks>
		IList<string> DisabledLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSkillBasedBalancing: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: false in Warsaw.<br/>
		/// </remarks>
		bool UseSkillBasedBalancing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HostEjectionOnMapRotationChangeEnabled: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: false in Warsaw.<br/>
		/// </remarks>
		bool HostEjectionOnMapRotationChangeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
