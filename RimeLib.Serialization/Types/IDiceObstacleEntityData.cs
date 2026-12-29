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
	/// DiceObstacleEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceObstacleEntityData :
		IEntityData
	{
		/// <remarks>
		/// TeamData: 'DiceObstacleTeamDataAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceObstacleTeamDataAsset? TeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleData: 'DiceObstacleData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { ObstacleFlagsMask: 4294967295, ObstacleAreaId: 0, LayerMask: 4294967295 } in Glacier.<br/>
		/// </remarks>
		IDiceObstacleData ObstacleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnerTeam: 'TeamId' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		TeamId OwnerTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledAtStart: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool EnabledAtStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnforceOnDynamicNavmesh: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool EnforceOnDynamicNavmesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
