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
	/// IncomSquadronAIControllerEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomSquadronAIControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// RecoveryTime: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5.0 in Incom.<br/>
		/// </remarks>
		float RecoveryTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocomotionSettings: 'IncomSquadronAILocomotionSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { DrivenLocomotionSettings: null, KeyframedLocomotionSettings: null } in Incom.<br/>
		/// </remarks>
		IIncomSquadronAILocomotionSettings LocomotionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionAvoidanceOverride: 'IncomSquadronAICollisionAvoidanceManagerSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomSquadronAICollisionAvoidanceManagerSettings? CollisionAvoidanceOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HelperPathOverride: 'IncomSquadronAIHelperPathManagerSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomSquadronAIHelperPathManagerSettings? HelperPathOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingAbilityOverride: 'IncomAimingAbilityData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAimingAbilityData? AimingAbilityOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehaviourIndex: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1 in Incom.<br/>
		/// </remarks>
		int BehaviourIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartEnabled: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool StartEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoveryEnabled: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool RecoveryEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
