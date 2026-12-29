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
	/// AIMoveSettingsEntry, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IAIMoveSettingsEntry
	{
		/// <remarks>
		/// Outputs: 'AIMoveSettingsOutputs' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AllowedPOIs: null, TeleportData: { TeleportDistance: 2.0, _field_0x57395121: 0 }, MoveSpeed: { _field_0x4f34238a: 1.0, SoldierDesiredMoveSpeed: 4 }, Stance: 1, MoveSpeedMultiplier: 1.0, StanceEnabled: false, TeleportEnabled: false, MoveSpeedEnabled: true, MoveSpeedMultiplierEnabled: false } in Glacier.<br/>
		/// </remarks>
		IAIMoveSettingsOutputs Outputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x143cba58: '_type_0x85b71024' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x85b71024? _field_0x143cba58
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BoolProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToDestination: 'AIMoveSettingsConditionRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 1000.0, Min: 0.0 } in Glacier.<br/>
		/// </remarks>
		IAIMoveSettingsConditionRange DistanceToDestination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HumanPlayerToDestinationDistance: 'AIMoveSettingsConditionRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 1000.0, Min: 0.0 } in Glacier.<br/>
		/// </remarks>
		IAIMoveSettingsConditionRange HumanPlayerToDestinationDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAlignment: 'AIMoveSettingsConditionRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 1000.0, Min: 0.0 } in Glacier.<br/>
		/// </remarks>
		IAIMoveSettingsConditionRange TargetAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathDistance: 'AIMoveSettingsConditionRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 1000.0, Min: 0.0 } in Glacier.<br/>
		/// </remarks>
		IAIMoveSettingsConditionRange PathDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HumanPlayerDistance: 'AIMoveSettingsConditionRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 1000.0, Min: 0.0 } in Glacier.<br/>
		/// </remarks>
		IAIMoveSettingsConditionRange HumanPlayerDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Health: 'AIMoveSettingsConditionRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 1000.0, Min: 0.0 } in Glacier.<br/>
		/// </remarks>
		IAIMoveSettingsConditionRange Health
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToTarget: 'AIMoveSettingsConditionRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 1000.0, Min: 0.0 } in Glacier.<br/>
		/// </remarks>
		IAIMoveSettingsConditionRange DistanceToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSuppressed: 'AIMoveSettingsCondition' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2 in Glacier.<br/>
		/// </remarks>
		AIMoveSettingsCondition IsSuppressed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinExecutionTime: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float MinExecutionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weapon: 'AIMoveSettingsWeaponCondition' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		AIMoveSettingsWeaponCondition Weapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FormationIdle: 'AIMoveSettingsCondition' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2 in Glacier.<br/>
		/// </remarks>
		AIMoveSettingsCondition FormationIdle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanSeeTarget: 'AIMoveSettingsCondition' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2 in Glacier.<br/>
		/// </remarks>
		AIMoveSettingsCondition CanSeeTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireTarget: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool RequireTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfHumanPlayerSight: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool OutOfHumanPlayerSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseProvider: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequirePathFollowing: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool RequirePathFollowing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
