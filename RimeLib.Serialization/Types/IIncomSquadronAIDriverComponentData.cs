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
	/// IncomSquadronAIDriverComponentData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomSquadronAIDriverComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// ShipLocomotionSettings: 'IncomSquadronAILocomotionSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { DrivenLocomotionSettings: null, KeyframedLocomotionSettings: null } in Incom.<br/>
		/// </remarks>
		IIncomSquadronAILocomotionSettings ShipLocomotionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageGiverNameStringId: 'LocalizedStringId' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedStringId? DamageGiverNameStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShipCollisionAvoidance: 'IncomSquadronAICollisionAvoidanceManagerSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomSquadronAICollisionAvoidanceManagerSettings? ShipCollisionAvoidance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShipHelperPath: 'IncomSquadronAIHelperPathManagerSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomSquadronAIHelperPathManagerSettings? ShipHelperPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShipAimingAbility: 'IncomAimingAbilityData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAimingAbilityData? ShipAimingAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMap: 'IncomSquadronAIInputMap' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { PitchAction: -754024050, YawAction: -1921408025, RollAction: 1018573301, ThrottleAction: -442021152 } in Incom.<br/>
		/// </remarks>
		IIncomSquadronAIInputMap InputMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryIndex: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		int EntryIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllableLength: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 20.0 in Incom.<br/>
		/// </remarks>
		float ControllableLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGhost: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool IsGhost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnorePlayerCommands: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IgnorePlayerCommands
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
