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
	/// FormationData, declared in Glacier, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Class in Venice.<br/>
	/// </remarks>
	public interface IFormationData :
		IGameDataContainer
	{
		/// <remarks>
		/// FormationSettings: 'FormationSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0xdf5d8ec1: null, ArchetypePriorities: null, SlotAssignmentForceUpdateFrequency: 7.0, FollowTransformMoveThresholdBackwards: 25.0, FormationActivationTime: 5.0, FollowTransformMoveThreshold: 1.0, _field_0xc8d4be48: 1.0, SlotDisabledTime: 2.0, FollowTransformMoveThresholdIdle: 5.0, LeaderIdleTimeThreshold: 1.0, _field_0x42ba259e: 0.5, FollowTransformIdleTimeThreshold: 1.5, _field_0x4cda643e: false, _field_0xc448b9b9: false, AllowLeaderPathCrossing: false, _field_0x9e3bb334: true } in Glacier.<br/>
		/// </remarks>
		IFormationSettings FormationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FormationConfig: 'FormationConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFormationConfigAsset? FormationConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FormationSlots: 'FormationSlotDef[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IFormationSlotDef> FormationSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Positions: 'Vec3[]' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IList<IVec3> Positions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Venice.<br/>
		/// Flags: LayoutImmutable in Venice.<br/>
		/// Default: "" in Venice.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
