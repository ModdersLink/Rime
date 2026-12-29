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
	/// AutoPlayerSettings, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface IAutoPlayerSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of AutoPlayerSettings.AirplaneExitInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Incom, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from PVZGW3.<br/>
		/// </remarks>
		public union AirplaneExitInputUnion(int, EntryInputAction);

		/// <remarks>
		/// MimicTelemetryFileFormat: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Beyond, Kingston, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "thor" in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		string MimicTelemetryFileFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryFile: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Beyond, Kingston, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		string MimicTelemetryFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunScript: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Beyond, Kingston, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		string RunScript
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDeployedVehicles: 'Int32' in Beyond, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston.<br/>
		/// Default: -1 in Beyond, Kingston.<br/>
		/// </remarks>
		int MaxDeployedVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CallInAssetUsageRatio: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float CallInAssetUsageRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionGadgetProbability: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.4 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ActionGadgetProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleFiringModeCooldown: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 90.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float CycleFiringModeCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerCallInCooldownVariation: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 150.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float TriggerCallInCooldownVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadMembers: 'Int32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int SquadMembers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerCallInCooldown: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 300.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float TriggerCallInCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerRoboDogCallInProbability: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.1 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float TriggerRoboDogCallInProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitVehicleWhenStuckTimeout: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 30.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ExitVehicleWhenStuckTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSpawnProbability: 'Float32' in Beyond, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.0 in Beyond, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float VehicleSpawnProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryCatchUpTolerance: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 10.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicTelemetryCatchUpTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundTimeout: 'Int32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int RoundTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryMinDistForTeleport: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicTelemetryMinDistForTeleport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceFillTeam1: 'Int32' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3.<br/>
		/// Default: 0 in Beyond, Casablanca, Kingston, Morrison, PVZGW3, -1 in Incom.<br/>
		/// </remarks>
		int ForceFillTeam1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryAdjustTimePadding: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 15.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicTelemetryAdjustTimePadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSpawnProbability: 'Float32' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.5 in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SquadSpawnProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondsWaitForRoboDogDrop: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 4.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float SecondsWaitForRoboDogDrop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryTeleportCooldown: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 5.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicTelemetryTeleportCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractActionCooldown: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 300.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float InteractActionCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeHoldOpenTMenu: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 3.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float TimeHoldOpenTMenu
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondsWaitForReinforcementDrop: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 11.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float SecondsWaitForReinforcementDrop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnSettingsMaxWaitTime: 'Float32' in Beyond, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston.<br/>
		/// Default: 20.0 in Beyond, Kingston.<br/>
		/// </remarks>
		float SpawnSettingsMaxWaitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseExplosiveGadgetCooldownSeconds: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 300.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float UseExplosiveGadgetCooldownSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawMimicTelemetryPlayerId: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		int DebugDrawMimicTelemetryPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryReviveSearchDistance: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 40.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SecondaryReviveSearchDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitChangeProbability: 'Float32' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.25 in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float KitChangeProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterVehicleCooldownSeconds: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 300.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston, 45.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float EnterVehicleCooldownSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnRate: 'Float32' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.1 in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SpawnRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnIntoExistingVehicleProbability: 'Float32' in Beyond, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston.<br/>
		/// Default: 0.5 in Beyond, Kingston.<br/>
		/// </remarks>
		float SpawnIntoExistingVehicleProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryDistanceToObjectiveTolerance: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 50.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicTelemetryDistanceToObjectiveTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceFillTeam2: 'Int32' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3.<br/>
		/// Default: 0 in Beyond, Casablanca, Kingston, Morrison, PVZGW3, -1 in Incom.<br/>
		/// </remarks>
		int ForceFillTeam2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FortificationProbability: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.2 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float FortificationProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceKit: 'Int32' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: -1 in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int ForceKit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoginRate: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.6 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float LoginRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterVehicleSearchRadius: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 50.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston, 15.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float EnterVehicleSearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultUnlocksProbability: 'Float32' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Beyond, Kingston, 0.2 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float UseDefaultUnlocksProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FortificationSearchRadius: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 10.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float FortificationSearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerCallInProbability: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.2 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float TriggerCallInProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedServerAutoPlayerCount: 'Int32' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: -1 in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int ForcedServerAutoPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerCallInAtMatchStartProbability: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.5 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float TriggerCallInAtMatchStartProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionGadgetInteractableSearchRadius: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 20.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ActionGadgetInteractableSearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetrySuicideCooldown: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 5.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicTelemetrySuicideCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryTickRate: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 2.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicTelemetryTickRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraSwitchTimeDelay: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 2.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float CameraSwitchTimeDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDistanceToCallInTarget: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 15.0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float DefaultDistanceToCallInTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickRandomVehicleOnSecondaryObjective: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool PickRandomVehicleOnSecondaryObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControlConnectionlessPlayers: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ControlConnectionlessPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowCallReinforcementsAsSecondaryObjective: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Kingston.<br/>
		/// </remarks>
		bool AllowCallReinforcementsAsSecondaryObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSpawnOutsideCombatArea: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowSpawnOutsideCombatArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowVehicleSpawn: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowVehicleSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferFPSCamera: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3, Walrus, true in Incom.<br/>
		/// </remarks>
		bool PreferFPSCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAddAutoFillPlayers: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowAddAutoFillPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientOwnsPathfinding: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Morrison, PVZGW3, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool ClientOwnsPathfinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableExistingPlayerCountCheckOnSpawn: 'Boolean' in Beyond, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston.<br/>
		/// Default: false in Beyond, Kingston.<br/>
		/// </remarks>
		bool DisableExistingPlayerCountCheckOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowRespawn: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowRespawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRandomVisualizationCustomizations: 'Boolean' in Beyond, Kingston, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Morrison, PVZGW3.<br/>
		/// Default: false in Beyond, Kingston, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool UseRandomVisualizationCustomizations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientOwnsObjectiveControl: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Kingston, Morrison, PVZGW3, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool ClientOwnsObjectiveControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryUseCatchup: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool MimicTelemetryUseCatchup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowFirstClientInitialVehicleSpawn: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowFirstClientInitialVehicleSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisableRenderSideInput: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool ForceDisableRenderSideInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowEnterVehicle: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowEnterVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowVehicleSpawnOnly: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowVehicleSpawnOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowFortifications: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowFortifications
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSpawnIntoEmptyVehicles: 'Boolean' in Beyond, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston.<br/>
		/// Default: false in Beyond, Kingston.<br/>
		/// </remarks>
		bool AllowSpawnIntoEmptyVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawAllMimicTelemetry: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool DebugDrawAllMimicTelemetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowActionGadget: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowActionGadget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisableVehicleSpawn: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ForceDisableVehicleSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowClientVehicleSpawn: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowClientVehicleSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowVehicleDriverSpawnOnly: 'Boolean' in Beyond, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston.<br/>
		/// Default: false in Beyond, Kingston.<br/>
		/// </remarks>
		bool AllowVehicleDriverSpawnOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryAdjustTime: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool MimicTelemetryAdjustTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSpawnOnHuman: 'Boolean' in Beyond, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston.<br/>
		/// Default: false in Beyond, Kingston.<br/>
		/// </remarks>
		bool ForceSpawnOnHuman
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAsyncUpdate: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool UseAsyncUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowVehicleSpawnOutsideCombatArea: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowVehicleSpawnOutsideCombatArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryAutoDetectPlayerCount: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool MimicTelemetryAutoDetectPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMimicTelemetry: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool EnableMimicTelemetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowClientTakeOver: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowClientTakeOver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferFPSCameraInGroundVehicle: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool PreferFPSCameraInGroundVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryAutoDetectRoundTime: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool MimicTelemetryAutoDetectRoundTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowMedicRevive: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowMedicRevive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowRemoveAutoFillPlayers: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowRemoveAutoFillPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AFKTakeover: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: -1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AFKTakeover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerCount: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int PlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RespawnDelay: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 6.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float RespawnDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialRespawnDelay: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float InitialRespawnDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientJoinDelay: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 7.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ClientJoinDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupItemsSecondaryObjectiveAttemptIntervalSeconds: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 10 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int PickupItemsSecondaryObjectiveAttemptIntervalSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlannerTerrainVerticalCutoff: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PlannerTerrainVerticalCutoff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlannerConnectionCutoff: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 100.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PlannerConnectionCutoff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlannerMaxNodesSearchRadius: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 15.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PlannerMaxNodesSearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlannerLinkEndArrivalRange: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PlannerLinkEndArrivalRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputScaleYaw: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float InputScaleYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputScalePitch: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float InputScalePitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputScaleClient: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float InputScaleClient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputOverrideYaw: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float InputOverrideYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputOverridePitch: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float InputOverridePitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAcceleration: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.25 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AimAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimLapTime: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.25 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AimLapTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LofTimeoutS: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float LofTimeoutS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LofReactionTimeS: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.1 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float LofReactionTimeS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSwapIntervalS: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 60.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float WeaponSwapIntervalS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSwapPrimaryProbability: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float WeaponSwapPrimaryProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleBailTime: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 20 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int VehicleBailTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpIfStuckTimeSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float JumpIfStuckTimeSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpCooldownSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float JumpCooldownSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatrolPositionCooldownSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.2 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PatrolPositionCooldownSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedFireTimeMaxS: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 60.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ForcedFireTimeMaxS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedFireTimeMinS: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ForcedFireTimeMinS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedFireVehicleTimeScale: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.2 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ForcedFireVehicleTimeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistanceForVehicleUTurn: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 20.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float MinDistanceForVehicleUTurn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinAirplaneBailOutTime: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 10 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int MinAirplaneBailOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAirplaneBailOutTime: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 50 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int MaxAirplaneBailOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpawnsPerUpdate: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1 in Casablanca, Incom, Morrison, PVZGW3, 100 in Walrus.<br/>
		/// </remarks>
		int MaxSpawnsPerUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variance: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float Variance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirplaneExitInput: 'Int32' in Casablanca, Incom, Walrus, 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: 1541187862 in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		AirplaneExitInputUnion AirplaneExitInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryObjectiveGenerationMinSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SecondaryObjectiveGenerationMinSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryObjectiveGenerationMaxSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 25.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SecondaryObjectiveGenerationMaxSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterVehicleProbability: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.2 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float EnterVehicleProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryObjectiveTimeoutSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 20.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SecondaryObjectiveTimeoutSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepathCooldownSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 2.5 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float RepathCooldownSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnStuckVehicleActionsTriggerTimeSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Morrison, PVZGW3, 5.0 in Walrus.<br/>
		/// </remarks>
		float UnStuckVehicleActionsTriggerTimeSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnstuckMinimalMoveDistance: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.5 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float UnstuckMinimalMoveDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnstuckMinimalMoveSuicideTimeout: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 95.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float UnstuckMinimalMoveSuicideTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallenBelowSuicideTimeout: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float FallenBelowSuicideTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationPositionToleranceMeters: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.25 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float NavigationPositionToleranceMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckEscapeProcedureSensorLength: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 6.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float StuckEscapeProcedureSensorLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckEscapeProcedurePIFraction: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 2000.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float StuckEscapeProcedurePIFraction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckEscapeProcedureEscapeDistance: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float StuckEscapeProcedureEscapeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckEscapeProcedureActivationSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 3.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float StuckEscapeProcedureActivationSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckEscapeProcedureUpdateInterval: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float StuckEscapeProcedureUpdateInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckEscapeProcedureTimeoutSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float StuckEscapeProcedureTimeoutSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnStuckActionsTriggerTimeSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float UnStuckActionsTriggerTimeSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnStuckActionsTriggerCooldown: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Walrus, 2.0 in Morrison, PVZGW3.<br/>
		/// </remarks>
		float UnStuckActionsTriggerCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckEscapeProcedureRetries: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int StuckEscapeProcedureRetries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryInteractionSearchRadius: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PrimaryInteractionSearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryInteractionsProbability: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.2 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SecondaryInteractionsProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryInteractionsSearchRadius: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SecondaryInteractionsSearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryObjectivePickupItemsSearchRadius: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 60.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SecondaryObjectivePickupItemsSearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryObjectivePickupItemsInteractOrActionRadius: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 3.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SecondaryObjectivePickupItemsInteractOrActionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpectedTravelTimeDistanceScale: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ExpectedTravelTimeDistanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpectedTravelTimeBase: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 20.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ExpectedTravelTimeBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractAreaTime: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 20.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float InteractAreaTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugHighlightObjectiveType: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int DebugHighlightObjectiveType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeekAndDestroyMinRadius: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 50.0 in Casablanca, Morrison, PVZGW3, 200.0 in Incom, Walrus.<br/>
		/// </remarks>
		float SeekAndDestroyMinRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeekAndDestroyMaxRadius: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 200.0 in Casablanca, Morrison, PVZGW3, 1500.0 in Incom, Walrus.<br/>
		/// </remarks>
		float SeekAndDestroyMaxRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceRepathIfTooFarFromWaypointMeters: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 20.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ForceRepathIfTooFarFromWaypointMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaypointMinimumProgressMeters: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.1 in Casablanca, Incom, Walrus, 0.05 in Morrison, PVZGW3.<br/>
		/// </remarks>
		float WaypointMinimumProgressMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimNoiseScale: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AimNoiseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleAimNoiseScale: 'Float32' in Casablanca, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.0 in Casablanca, 5.0 in Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float VehicleAimNoiseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetMinSwitchTimeS: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float TargetMinSwitchTimeS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetEngagingDistanceScale: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.75 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float MaxTargetEngagingDistanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomPathSpreadRadius: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 15.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float RandomPathSpreadRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomPathSpreadCenterDistance: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 50.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float RandomPathSpreadCenterDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateTargetCooldown: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.2 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float UpdateTargetCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedTargetTimeoutSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ForcedTargetTimeoutSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionObjectiveDefaultTime: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 8.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ActionObjectiveDefaultTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowTargetPositionCheckCooldown: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 2.25 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float FollowTargetPositionCheckCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotAliveAssertTime: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 120.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float NotAliveAssertTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeOnPathToleranceSeconds: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float TimeOnPathToleranceSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwimmingSuicideTimeout: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: -1.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SwimmingSuicideTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LofPredictionTime: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.15 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float LofPredictionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackerFieldOfViewDegrees: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 110.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float TargetTrackerFieldOfViewDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateTargetPerFrameCap: 'UInt32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 3 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		uint UpdateTargetPerFrameCap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplayTelemetryFile: 'CString' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string ReplayTelemetryFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplayTelemetryFileFormat: 'CString' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: "thor" in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string ReplayTelemetryFileFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplayTelemetryAdjustTimePadding: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 15.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ReplayTelemetryAdjustTimePadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimSmoothingTime: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: -1.0 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float AimSmoothingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimScaleGamePad: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 10.0 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float AimScaleGamePad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimScaleMouse: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 0.005 in Casablanca, 10.0 in Morrison, PVZGW3.<br/>
		/// </remarks>
		float AimScaleMouse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimScaleServer: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 2.0 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float AimScaleServer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimScaleAirplane: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 2.0 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float AimScaleAirplane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimScaleVehicle: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 0.01 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float AimScaleVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimScaleZoomClient: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 8.0 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float AimScaleZoomClient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimScaleZoomServer: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 2.0 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float AimScaleZoomServer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimScaleCombat: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 5.0 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float AimScaleCombat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugWindowPositionScaleOffsetX: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float DebugWindowPositionScaleOffsetX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugWindowPositionScaleOffsetY: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.2 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float DebugWindowPositionScaleOffsetY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugWindowWidth: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 450 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int DebugWindowWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugWindowHeight: 'Int32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 450 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int DebugWindowHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversJumpProbability: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.15 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversJumpProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversCrouchProbability: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.1 in Casablanca, Morrison, PVZGW3, 0.25 in Incom, Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversCrouchProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversCrouchDuration: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 4.0 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversCrouchDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversInvertStrafeDurationMax: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.1 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversInvertStrafeDurationMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversInvertStrafeDurationMin: 'Float32' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.25 in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversInvertStrafeDurationMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintCooldown: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 2.5 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float SprintCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShortestLofRange: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 0.5 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float ShortestLofRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetBlacklistTimeoutS: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 30.0 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float TargetBlacklistTimeoutS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetBlacklistClearTimerS: 'Float32' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: 120.0 in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		float TargetBlacklistClearTimerS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerEnabled: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: false in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool ServerEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientEnabled: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ClientEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceServerControl: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ForceServerControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawEnabled: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawWaypoints: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawWaypoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawClientDetails: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawClientDetails
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawCombatDetails: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawCombatDetails
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowVehicleTarget: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: true in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool AllowVehicleTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowOnlyVehiclesTargetVehicles: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: true in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool AllowOnlyVehiclesTargetVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTelemetryBasedPlanner: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UseTelemetryBasedPlanner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugTelemetryBasedPlanner: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugTelemetryBasedPlanner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFadeOverride: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UseFadeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputForceMouse: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool InputForceMouse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseInputOverrideYawPitch: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UseInputOverrideYawPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSeekAndDestroy: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UseSeekAndDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowTeleport: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowTeleport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAllowAllTeleports: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ForceAllowAllTeleports
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawTeleports: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawTeleports
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateAI: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UpdateAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawClientOnly: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawClientOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawClientRealmOnly: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawClientRealmOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowMoveOutsideCombatArea: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowMoveOutsideCombatArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawPrettyPath: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawPrettyPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawUseWaypointsAlpha: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawUseWaypointsAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawUseDetailedCorridor: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: false in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool DebugDrawUseDetailedCorridor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawInvalidMoveIntention: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawInvalidMoveIntention
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSpam: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugSpam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerPlayersIgnoreClientPlayers: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ServerPlayersIgnoreClientPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreHumanPlayers: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool IgnoreHumanPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpportunisticInteract: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool OpportunisticInteract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPickupItems: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowPickupItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawObjectives: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Morrison, PVZGW3, false in Incom, Walrus.<br/>
		/// </remarks>
		bool DebugDrawObjectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawObjectiveAlways: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawObjectiveAlways
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wallhack: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool Wallhack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatUseGrenades: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool CombatUseGrenades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatUseProne: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Morrison, PVZGW3, false in Incom, Walrus.<br/>
		/// </remarks>
		bool CombatUseProne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatUseMelee: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool CombatUseMelee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCrouch: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UseCrouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatUseZoom: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: true in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool CombatUseZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPrimaryWeaponForcedFire: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowPrimaryWeaponForcedFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowVehicleForcedFire: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowVehicleForcedFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrintClientInput: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool PrintClientInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPrimaryObjective: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowPrimaryObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSecondaryObjectivesWhilePassive: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowSecondaryObjectivesWhilePassive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSecondaryObjectivesWhileDefensive: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowSecondaryObjectivesWhileDefensive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPathfinding: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowPathfinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcePassiveMode: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ForcePassiveMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcePrimaryObjectiveDefensiveMode: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ForcePrimaryObjectiveDefensiveMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcePrimaryObjectiveAggressiveMode: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ForcePrimaryObjectiveAggressiveMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSecondaryObjectiveDefensiveMode: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ForceSecondaryObjectiveDefensiveMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSecondaryObjectiveAggressiveMode: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ForceSecondaryObjectiveAggressiveMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientJesusMode: 'Boolean' in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ClientJesusMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientUnlimitedMags: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: false in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool ClientUnlimitedMags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUXRPlayerNames: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: true in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool UseUXRPlayerNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowStuckEscapeProcedure: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowStuckEscapeProcedure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitStuckEscapeProcedureOnVisualCheck: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ExitStuckEscapeProcedureOnVisualCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawUnstuck: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawUnstuck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSuicide: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowSuicide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowRandomBehavior: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowRandomBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSecondaryInteractions: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowSecondaryInteractions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryObjectiveJesusMode: 'Boolean' in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool SecondaryObjectiveJesusMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawNavigationDetails: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawNavigationDetails
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawNavigationProgressDetails: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawNavigationProgressDetails
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawCustomInput: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawCustomInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawInputDetails: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Walrus, true in Morrison, PVZGW3.<br/>
		/// </remarks>
		bool DebugDrawInputDetails
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawAimNoise: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawAimNoise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowRandomPathSpread: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool AllowRandomPathSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceUseRandomPathSpread: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Morrison, PVZGW3, Walrus, true in Incom.<br/>
		/// </remarks>
		bool ForceUseRandomPathSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawPlayersNamesAndIds: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawPlayersNamesAndIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawHighlightClients: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: false in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool DebugDrawHighlightClients
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerboseLogging: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool VerboseLogging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckWaterDepthForIntermediatePositions: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool CheckWaterDepthForIntermediatePositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawCombatRaycastHitPoints: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawCombatRaycastHitPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawAimTransforms: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DebugDrawAimTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetLock: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: false in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool TargetLock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeverExitVehicleAfterEntering: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool NeverExitVehicleAfterEntering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbandonVehicleWhenOutOfFuel: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: true in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool AbandonVehicleWhenOutOfFuel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplayTelemetryAdjustTime: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ReplayTelemetryAdjustTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawWeaponDetails: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawWeaponDetails
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawExtensiveClientDetails: 'Boolean' in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawExtensiveClientDetails
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSecondaryObjectivesOutsideObjectiveRestrictedArea: 'Boolean' in Casablanca, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison, PVZGW3.<br/>
		/// Default: false in Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool AllowSecondaryObjectivesOutsideObjectiveRestrictedArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCommoRoseCooldown: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 30.0 in Dingo, Dingo_1.0.32.5, Kingston, 240.0 in Glacier.<br/>
		/// </remarks>
		float UseCommoRoseCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryCatchUpDistance: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 20.0 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicTelemetryCatchUpDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LongPathOptimThreshold: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 250.0 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float LongPathOptimThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicClientPlayerId: 'Int32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		int MimicClientPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BRCircleOfDeathSafePadding: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 30.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float BRCircleOfDeathSafePadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicExpectedTeleportsPerMinutePerAP: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicExpectedTeleportsPerMinutePerAP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleAbilityCooldown: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 15.0 in Dingo, Dingo_1.0.32.5, Kingston, 120.0 in Glacier.<br/>
		/// </remarks>
		float VehicleAbilityCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCosmeticSprayCooldown: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 15.0 in Dingo, Dingo_1.0.32.5, 300.0 in Glacier.<br/>
		/// </remarks>
		float UseCosmeticSprayCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestructionCooldown: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 30.0 in Dingo, Dingo_1.0.32.5, 90.0 in Glacier.<br/>
		/// </remarks>
		float DestructionCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BRTimeBeforeTeleportingIntoCircle: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 5.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float BRTimeBeforeTeleportingIntoCircle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicGoToDownedDamageAmount: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 100.0 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicGoToDownedDamageAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicProgressTraceTimeInterval: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float MimicProgressTraceTimeInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BRLootReservationTime: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 60.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float BRLootReservationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysSwitchToDriverWhenVehicleEmpty: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool AlwaysSwitchToDriverWhenVehicleEmpty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawLootEntityResults: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool DebugDrawLootEntityResults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicTelemetryDebugDrawPlayerProgress: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool MimicTelemetryDebugDrawPlayerProgress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterVehicleHelicoptersOnly: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool EnterVehicleHelicoptersOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BRManagerCircleOfDeathActionEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool BRManagerCircleOfDeathActionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTraceTelemetry: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool UseTraceTelemetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulateDisconnects: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool SimulateDisconnects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MimicEnablePerPlayerProgressTrace: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		bool MimicEnablePerPlayerProgressTrace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowQVBrokerMessage: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool AllowQVBrokerMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SPEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool SPEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowActionGadget1: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool AllowActionGadget1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowActionGadget2: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool AllowActionGadget2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdeptMLTelemetryEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool AdeptMLTelemetryEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorPlayerCycleInterval: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 5.0 in Glacier.<br/>
		/// </remarks>
		float SpectatorPlayerCycleInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquipArmorCooldown: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 30.0 in Glacier.<br/>
		/// </remarks>
		float EquipArmorCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JetStrafeWeaponAimToleranceMeters: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10.0 in Glacier.<br/>
		/// </remarks>
		float JetStrafeWeaponAimToleranceMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JetHomingWeaponAimToleranceMeters: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 200.0 in Glacier.<br/>
		/// </remarks>
		float JetHomingWeaponAimToleranceMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorSoldierCamDuration: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SpectatorSoldierCamDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BROverrideLootUpdateCooldown: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1.0 in Glacier.<br/>
		/// </remarks>
		float BROverrideLootUpdateCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorFreeCamDuration: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3600.0 in Glacier.<br/>
		/// </remarks>
		float SpectatorFreeCamDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialMaskCooldown: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 60.0 in Glacier.<br/>
		/// </remarks>
		float SpecialMaskCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorLooseFollowerCameraDuration: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SpectatorLooseFollowerCameraDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorThirdPersonFollowDuration: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SpectatorThirdPersonFollowDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSignalsPerFrame: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 16 in Glacier.<br/>
		/// </remarks>
		int MaxSignalsPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WanderPlatformCooldown: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 5.0 in Glacier.<br/>
		/// </remarks>
		float WanderPlatformCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadFollowVehicleCoordination: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool SquadFollowVehicleCoordination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceVehicleInteractions: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool ForceVehicleInteractions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawSpectatorWaypoints: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool DebugDrawSpectatorWaypoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeutralTargetsAreFriendly: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool NeutralTargetsAreFriendly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoatUseSoldierNavMesh: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool BoatUseSoldierNavMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationPositionToleranceMeters3D: 'Float32' in Incom, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3.<br/>
		/// Default: 5.0 in Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		float NavigationPositionToleranceMeters3D
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeroSpawnProbability: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float HeroSpawnProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeroVehicleSpawnProbability: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float HeroVehicleSpawnProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversDodgeRollProbability: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.3 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversDodgeRollProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegHeadAimRatioOverride: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: -1.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float LegHeadAimRatioOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackingAbilityLeftProbability: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.4 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AttackingAbilityLeftProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackingAbilityLeftDurationSeconds: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 6.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AttackingAbilityLeftDurationSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackingAbilityMiddleProbability: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.4 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AttackingAbilityMiddleProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackingAbilityMiddleDurationSeconds: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 6.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AttackingAbilityMiddleDurationSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackingAbilityRightProbability: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.4 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AttackingAbilityRightProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackingAbilityRightDurationSeconds: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 6.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AttackingAbilityRightDurationSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlasterLegHeadAimRatio: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.6 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float BlasterLegHeadAimRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlasterAimNoise: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float BlasterAimNoise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SniperRifleLegHeadAimRatio: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.8 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SniperRifleLegHeadAimRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SniperRifleAimNoise: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 1.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SniperRifleAimNoise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LmgLegHeadAimRatio: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.4 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float LmgLegHeadAimRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LmgAimNoise: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float LmgAimNoise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotgunLegHeadAimRatio: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.4 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ShotgunLegHeadAimRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotgunAimNoise: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float ShotgunAimNoise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LauncherLegHeadAimRatio: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.6 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float LauncherLegHeadAimRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LauncherAimNoise: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float LauncherAimNoise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSwordAttackingAbilitiesFromMeters: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 10.0 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float UseSwordAttackingAbilitiesFromMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathLookAheadMeters: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.0 in Incom, 20.0 in Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PathLookAheadMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathLookRightMeters: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus, 0.8 in Morrison, PVZGW3.<br/>
		/// </remarks>
		float PathLookRightMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaypointToleranceMeters: 'Float32' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0.5 in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float WaypointToleranceMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleAvoidanceSensorLength: 'Float32' in Incom, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3.<br/>
		/// Default: 500.0 in Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		float ObstacleAvoidanceSensorLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleAvoidanceCooldown: 'Float32' in Incom, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3.<br/>
		/// Default: 0.5 in Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		float ObstacleAvoidanceCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeriodicInputTimeMaxS: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float PeriodicInputTimeMaxS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeriodicInputTimeMinS: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float PeriodicInputTimeMinS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceServerObjectiveControl: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool ForceServerObjectiveControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceClientObjectiveControl: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool ForceClientObjectiveControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceClientNavigation: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool ForceClientNavigation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowRandomLoadout: 'Boolean' in Incom, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3.<br/>
		/// Default: false in Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool AllowRandomLoadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseNameGenerator: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool UseNameGenerator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawTransforms: 'Boolean' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawAimAtPositions: 'Boolean' in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DebugDrawAimAtPositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDefaultSeekAndDestroy3D: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool IsDefaultSeekAndDestroy3D
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawObstacleAvoidance: 'Boolean' in Incom, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison, PVZGW3.<br/>
		/// Default: false in Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool DebugDrawObstacleAvoidance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnWithVisuals: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "" in Kingston.<br/>
		/// </remarks>
		string SpawnWithVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnWithVehicle: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "" in Kingston.<br/>
		/// </remarks>
		string SpawnWithVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnWithAbilities: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "" in Kingston.<br/>
		/// </remarks>
		string SpawnWithAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFrameCache: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool UseFrameCache
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceFillIgnoreGameLimits: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool ForceFillIgnoreGameLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSoldierGadget: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool AllowSoldierGadget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceKitListTeam1: 'CString' in Morrison, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: "" in Morrison, PVZGW3.<br/>
		/// </remarks>
		string ForceKitListTeam1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceKitListTeam2: 'CString' in Morrison, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: "" in Morrison, PVZGW3.<br/>
		/// </remarks>
		string ForceKitListTeam2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceFillGameplayBotsTeam1: 'Int32' in Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3, Walrus.<br/>
		/// Default: -1 in Morrison, PVZGW3, 0 in Walrus.<br/>
		/// </remarks>
		int ForceFillGameplayBotsTeam1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmoteProbabilityAfterPlayersDeath: 'Float32' in Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Walrus.<br/>
		/// Default: 0.3 in Morrison, Walrus.<br/>
		/// </remarks>
		float EmoteProbabilityAfterPlayersDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversVehicleScale: 'Float32' in Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3, Walrus.<br/>
		/// Default: 3.0 in Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversVehicleScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwordAttackDistanceMetersMax: 'Float32' in Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SwordAttackDistanceMetersMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceFillGameplayBotsTeam2: 'Int32' in Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3, Walrus.<br/>
		/// Default: -1 in Morrison, PVZGW3, 0 in Walrus.<br/>
		/// </remarks>
		int ForceFillGameplayBotsTeam2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultWeaponWeight: 'Int32' in Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: 70 in Morrison, PVZGW3.<br/>
		/// </remarks>
		int DefaultWeaponWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimNoiseScaleTeam1: 'Float32' in Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Walrus.<br/>
		/// Default: 1.0 in Morrison, Walrus.<br/>
		/// </remarks>
		float AimNoiseScaleTeam1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeroStrafeProbabilityPerFrame: 'Float32' in Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Walrus.<br/>
		/// Default: 0.005 in Morrison, Walrus.<br/>
		/// </remarks>
		float HeroStrafeProbabilityPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponWeightSlot1: 'Int32' in Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: 10 in Morrison, PVZGW3.<br/>
		/// </remarks>
		int WeaponWeightSlot1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponWeightSlot2: 'Int32' in Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: 10 in Morrison, PVZGW3.<br/>
		/// </remarks>
		int WeaponWeightSlot2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmoteDuration: 'Float32' in Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Walrus.<br/>
		/// Default: 4.0 in Morrison, Walrus.<br/>
		/// </remarks>
		float EmoteDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponWeightSlot3: 'Int32' in Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: 10 in Morrison, PVZGW3.<br/>
		/// </remarks>
		int WeaponWeightSlot3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwordGuardDurationTimeMinS: 'Float32' in Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Walrus.<br/>
		/// Default: 5.0 in Morrison, Walrus.<br/>
		/// </remarks>
		float SwordGuardDurationTimeMinS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimNoiseScaleTeam2: 'Float32' in Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Walrus.<br/>
		/// Default: 1.0 in Morrison, Walrus.<br/>
		/// </remarks>
		float AimNoiseScaleTeam2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseSwordAttackDurationTimeMinS: 'Float32' in Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3, Walrus.<br/>
		/// Default: 2.0 in Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PauseSwordAttackDurationTimeMinS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwordAttackDurationTimeMaxS: 'Float32' in Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3, Walrus.<br/>
		/// Default: 5.0 in Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SwordAttackDurationTimeMaxS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwordAttackDistanceMetersMin: 'Float32' in Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3, Walrus.<br/>
		/// Default: 2.0 in Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SwordAttackDistanceMetersMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwordGuardDurationTimeMaxS: 'Float32' in Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Walrus.<br/>
		/// Default: 8.0 in Morrison, Walrus.<br/>
		/// </remarks>
		float SwordGuardDurationTimeMaxS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwordAttackDurationTimeMinS: 'Float32' in Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3, Walrus.<br/>
		/// Default: 3.0 in Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float SwordAttackDurationTimeMinS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseSwordAttackDurationTimeMaxS: 'Float32' in Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3, Walrus.<br/>
		/// Default: 3.0 in Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PauseSwordAttackDurationTimeMaxS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSprint: 'Boolean' in Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: true in Morrison, PVZGW3.<br/>
		/// </remarks>
		bool UseSprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWeaponWeights: 'Boolean' in Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: true in Morrison, PVZGW3.<br/>
		/// </remarks>
		bool UseWeaponWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDefaultSeekAndDestroySnappingToGround: 'Boolean' in Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: true in Morrison, PVZGW3.<br/>
		/// </remarks>
		bool IsDefaultSeekAndDestroySnappingToGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientOneHealthMode: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ClientOneHealthMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCombatEvasiveManeuvers: 'Boolean' in Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, PVZGW3.<br/>
		/// Default: true in Morrison, PVZGW3.<br/>
		/// </remarks>
		bool EnableCombatEvasiveManeuvers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMovementControlsOverride: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool UseMovementControlsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryObjectiveOneHealthMode: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool SecondaryObjectiveOneHealthMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrouchInput: 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1341426433 in PVZGW3.<br/>
		/// </remarks>
		EntryInputAction CrouchInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrowGrenadeInput: 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1341426433 in PVZGW3.<br/>
		/// </remarks>
		EntryInputAction ThrowGrenadeInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneInput: 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1341426433 in PVZGW3.<br/>
		/// </remarks>
		EntryInputAction ProneInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultInput: 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1341426433 in PVZGW3.<br/>
		/// </remarks>
		EntryInputAction VaultInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeroSpawnProbability_Gameplay: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float HeroSpawnProbability_Gameplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialSpawnProbability_Gameplay: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float SpecialSpawnProbability_Gameplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeroVehicleSpawnProbability_Gameplay: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float HeroVehicleSpawnProbability_Gameplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSpawnProbability_Gameplay: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float VehicleSpawnProbability_Gameplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialSpawnProbability: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float SpecialSpawnProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeIntervalS: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.5 in Walrus.<br/>
		/// </remarks>
		float MeleeIntervalS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeDistanceM: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 3.0 in Walrus.<br/>
		/// </remarks>
		float MeleeDistanceM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversGroundCheckDistanceM: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 2.5 in Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversGroundCheckDistanceM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversGroundCheckHeightDistanceM: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 3.5 in Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversGroundCheckHeightDistanceM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversGroundCheckHeightOffsetM: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1.5 in Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversGroundCheckHeightOffsetM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversGroundCheckCooldownS: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 3.0 in Walrus.<br/>
		/// </remarks>
		float EvasiveManeuversGroundCheckCooldownS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleMinimumForwardThrottle: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.31 in Walrus.<br/>
		/// </remarks>
		float VehicleMinimumForwardThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceApplyGameplayBotsCount: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool ForceApplyGameplayBotsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowGameplayBotsToJoinPlayerSquads: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool AllowGameplayBotsToJoinPlayerSquads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowGameplayBotsToFormOwnSquads: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool AllowGameplayBotsToFormOwnSquads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetSettingsOnLevelUnload: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool ResetSettingsOnLevelUnload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowEvasiveManouversOOB: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool AllowEvasiveManouversOOB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversGroundCheckEnabled: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool EvasiveManeuversGroundCheckEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveManeuversVehiclesEnabled: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool EvasiveManeuversVehiclesEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleUseCharacterThrottle: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool VehicleUseCharacterThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
